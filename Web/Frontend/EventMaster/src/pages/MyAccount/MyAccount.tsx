import React, { FormEvent, useEffect, useRef, useState } from "react";
import styles from "./MyAccount.module.css";
import { useAppDispatch, useAppSelector } from "../../../store/hooks.ts";
import Title from "../../components/Title/Title.tsx";
import { axiosInstance } from "../../utils/axiosInstance.ts";
import { FontAwesomeIcon } from "@fortawesome/react-fontawesome";
import {
  faArrowRightArrowLeft,
  faPencil,
  faPlus,
  faUser,
} from "@fortawesome/free-solid-svg-icons";
import Button from "../../components/Button/Button.tsx";
import Input from "../../components/Input/Input.tsx";
import axios from "axios";
import Select from "../../components/Select/Select.tsx";
import { useNavigate } from "react-router-dom";
import {
  fetchDetailedUserData,
  fetchUserProfile,
  setIsLoading,
} from "../../../store/user/slice.ts";
import { enqueueSnackbar } from "notistack";
import Modal from "../../components/Modal/Modal.tsx";
import ServiceCard from "../../components/ServiceCard/ServiceCard.tsx";
import { fetchEventTypes } from "../../../store/events/slice.ts";
import Textarea from "../../components/Textarea/Textarea.tsx";
import toast, { Toaster } from "react-hot-toast";
import {
  faFacebook,
  faGoogle,
  faMicrosoft,
} from "@fortawesome/free-brands-svg-icons";

type BasicDataValidationType = {
  name?: string;
  email?: string;
  phone?: string;
  birthDate?: string;
  gender?: string;
  address?: string;
  description?: string;
  eventTypes?: string;
};

type BillingDataValidationType = {
  fullName?: string;
  country?: string;
  zip?: string;
  city?: string;
  address?: string;
};

type ChangePasswordValidationType = {
  oldPassword?: string;
  newPassword?: string;
  newPasswordRepeat?: string;
};

type LinkedAccount = {
  provider: string;
  email: string;
  providerKey: string;
  displayName: string;
  linkedDate: Date;
};

const MyAccount = () => {
  const navigate = useNavigate();
  const dispatch = useAppDispatch();
  const { user, detailedUserData } = useAppSelector((state) => state.user);
  const { eventTypes } = useAppSelector((state) => state.events);
  const role = user?.role || "";
  const avatarRef = useRef<HTMLInputElement>(null);
  const modalRef = useRef<HTMLDialogElement | null>(null);
  const twoFactorModalRef = useRef<HTMLDialogElement | null>(null);
  const [modalTitle, setModalTitle] = useState<string | null>(null);
  const [avatar, setAvatar] = useState<string | null>(null);
  const [newEventType, setNewEventType] = useState<string | null>(null);
  const [organizerEventTypes, setOrganizerEventTypes] = useState<
    string[] | null
  >([]);
  const [showEventTypesSelect, setShowEventTypesSelect] =
    useState<boolean>(true);
  const eventTypeInputRef = useRef<HTMLInputElement | null>(null);
  const eventTypeSelectRef = useRef<HTMLSelectElement | null>(null);
  const [basicDataErrors, setBasicDataErrors] =
    useState<BasicDataValidationType | null>();
  const [billingDataErrors, setBillingDataErrors] =
    useState<BillingDataValidationType | null>(null);
  const [changePasswordErrors, setChangePasswordErrors] =
    useState<ChangePasswordValidationType | null>(null);
  const [qrCodeBase64, setQrCodeBase64] = useState<string | null>(null);
  const [qrCodeKey, setQrCodeKey] = useState<string | null>(null);
  const [verifyTwoFaSetup, setVerifyTwoFaSetup] = useState<boolean>(false);
  const [linkedAccounts, setLinkedAccounts] = useState<LinkedAccount[]>([]);
  const otherInfos = detailedUserData?.otherInfos;

  const danger = (message: string) => {
    toast.error(message, {
      icon: <FontAwesomeIcon icon={faPlus} style={{ rotate: "45deg" }} />,
      style: {
        background: "var(--red)",
        color: "var(--white)",
      },
      duration: 5000,
    });
  };

  useEffect(() => {
    fetchLinkedAccounts();
  }, []);

  useEffect(() => {
    if (user?.hasAvatar) {
      fetchAvatar();
    }
  }, [user]);

  useEffect(() => {
    setOrganizerEventTypes(
      detailedUserData?.data?.eventTypes?.map((eventType) => eventType.name) ||
        [],
    );
  }, [detailedUserData]);

  const fetchLinkedAccounts = async () => {
    try {
      const res = await axiosInstance.get(
        "/api/external-login/linked-accounts",
      );
      setLinkedAccounts(res?.data?.linkedAccounts);
    } catch (e) {
      if (axios.isAxiosError(e)) {
        enqueueSnackbar(e?.response?.data?.message, {
          variant: "error",
          autoHideDuration: 5000,
        });
      }
    }
  };

  const fetchAvatar = async () => {
    dispatch(setIsLoading(true));
    const res = await axiosInstance.get("/api/user/avatar", {
      responseType: "blob",
    });
    const imageUrl = URL.createObjectURL(res.data);
    setAvatar(imageUrl);
    dispatch(setIsLoading(false));
  };

  const handleFileChange = async (e: React.ChangeEvent<HTMLInputElement>) => {
    const file = e.target.files?.[0];
    dispatch(setIsLoading(true));
    if (file) {
      const formData = new FormData();
      formData.append("avatar", file);

      try {
        await axiosInstance.put("/api/user/avatar", formData, {
          headers: {
            "Content-Type": "multipart/form-data",
          },
        });
        dispatch(fetchUserProfile());
        enqueueSnackbar("Sikeres mentés!", {
          variant: "success",
          autoHideDuration: 5000,
        });
      } catch (e) {
        if (axios.isAxiosError(e)) {
          switch (e.response?.data?.type) {
            case "NotFound":
            case "Unauthorized":
              navigate("/auth/login");
              dispatch({ type: "LOGOUT" });
              break;
            default:
              enqueueSnackbar(e.response?.data?.message, {
                variant: "error",
                autoHideDuration: 5000,
              });
          }
        }
      }
    }
    dispatch(setIsLoading(false));
  };

  const saveBasicData = async (e: FormEvent<HTMLFormElement>) => {
    e.preventDefault();
    setBasicDataErrors(null);
    const formData = new FormData(e.currentTarget);
    const { name, email, phone, birthDate, gender, description, address } =
      Object.fromEntries(formData.entries()) as Record<string, string>;

    const requiredFields =
      role === "Client"
        ? [name, email, phone, birthDate, gender]
        : role === "Organizer"
          ? [name, email, phone, description, address]
          : [name, email, phone];

    // Checking empty fields
    const emptyFields = requiredFields.filter((field) => !field);

    if (emptyFields.length > 0) {
      setBasicDataErrors((prevErrors) => ({
        ...prevErrors,
        ...Object.fromEntries(
          emptyFields.map((field) => [field, "Minden mező megadása kötelező!"]),
        ),
      }));
      return;
    }

    // Checking email
    const emailRegex = /^[a-zA-Z0-9._%+-]+@[a-zA-Z0-9.-]+\.[a-zA-Z]{2,}$/;
    if (!emailRegex.test(email)) {
      setBasicDataErrors((prevErrors) => ({
        ...prevErrors,
        email: "Kérem rendes email címet adjon meg!",
      }));
    }

    // Checking phone
    const phoneRegex = /^\+[1-9]\d{6,14}$/;
    if (!phoneRegex.test(phone)) {
      setBasicDataErrors((prevErrors) => ({
        ...prevErrors,
        phone: "Kérem a telefonszámot +36301234567 formátumban adja meg!",
      }));
    }

    // Client fields

    if (role === "Client") {
      if (
        new Date(birthDate) >=
        new Date(new Date().setFullYear(new Date().getFullYear() - 18))
      ) {
        setBasicDataErrors((prevErrors) => ({
          ...prevErrors,
          birthDate: "A minimum életkor 18 év!",
        }));
      }

      if (gender !== "male" && gender !== "female") {
        setBasicDataErrors((prevErrors) => ({
          ...prevErrors,
          gender: "Kérem adja meg a nemét!",
        }));
      }
    }

    if (role === "Organizer") {
      if (!!organizerEventTypes && organizerEventTypes?.length < 1) {
        setBasicDataErrors((prevErrors) => ({
          ...prevErrors,
          eventTypes: "Kérem legalább 1 típust adjon meg!",
        }));
      }
    }

    if (!!basicDataErrors === false) {
      dispatch(setIsLoading(true));
      try {
        if (role === "Client") {
          const numberGender = gender === "male" ? 0 : 1;
          const res = await axiosInstance.put(
            "/api/client/profile",
            {
              ...(name !== user?.userName ? { UserName: name } : {}),
              ...(email !== user?.email ? { Email: email } : {}),
              ...(phone !== user?.phoneNumber ? { PhoneNumber: phone } : {}),
              ...(birthDate !== user?.birthDate?.toString()
                ? { BirthDate: new Date(birthDate).toISOString() }
                : {}),
              ...(numberGender !== user?.gender
                ? { Gender: numberGender }
                : {}),
            },
            {
              headers: {
                "Content-Type": "application/json",
              },
            },
          );

          if (res.status === 200) {
            dispatch(fetchUserProfile());
            enqueueSnackbar("Sikeres mentés!", {
              variant: "success",
              autoHideDuration: 5000,
            });
          }
        } else {
          if (!!basicDataErrors === false) {
            const res = await axiosInstance.put(
              "/api/organizer/profile",
              {
                ...(name !== user?.userName ? { UserName: name } : {}),
                ...(email !== user?.email ? { Email: email } : {}),
                ...(phone !== user?.phoneNumber ? { PhoneNumber: phone } : {}),
                ...(description !== detailedUserData?.data?.description
                  ? { Description: description }
                  : {}),
                ...(address !== user?.address ? { Location: address } : {}),
                EventTypes: organizerEventTypes,
              },
              {
                headers: {
                  "Content-Type": "application/json",
                },
              },
            );

            if (res.status === 200) {
              dispatch(fetchUserProfile());
              dispatch(fetchDetailedUserData({ role }));
              dispatch(fetchEventTypes());
              enqueueSnackbar("Sikeres mentés!", {
                variant: "success",
                autoHideDuration: 5000,
              });
            }
          }
        }
      } catch (e) {
        console.error(e);
        if (axios.isAxiosError(e)) {
          if (e?.status === 401 || e?.status === 404) {
            navigate("/auth/login");
            dispatch({ type: "LOGOUT" });
          }
          switch (e?.response?.data?.type) {
            case "EmailError":
              setBasicDataErrors((prevErrors) => ({
                ...prevErrors,
                email: e?.response?.data?.message,
              }));
              break;
            case "UsernameError":
              setBasicDataErrors((prevErrors) => ({
                ...prevErrors,
                name: e?.response?.data?.message,
              }));
              break;
            case "BadRequest":
              setBasicDataErrors((prevErrors) => ({
                ...prevErrors,
                eventTypes: e?.response?.data?.message,
              }));
          }
        }
      }
    }
    dispatch(setIsLoading(false));
  };

  const saveBillingData = async (e: FormEvent<HTMLFormElement>) => {
    e.preventDefault();
    try {
      const formData = new FormData(e.currentTarget);
      const { fullName, country, zip, city, address } = Object.fromEntries(
        formData.entries(),
      ) as Record<string, string>;

      // Checking empty fields
      const emptyFields = Array.from(formData.entries())
        .filter(([_, value]) => !value)
        .map(([key]) => key);

      if (emptyFields.length > 0) {
        setBillingDataErrors((prevErrors) => ({
          ...prevErrors,
          ...Object.fromEntries(
            emptyFields.map((field) => [
              field,
              "Minden mező megadása kötelező!",
            ]),
          ),
        }));
        return;
      }
      dispatch(setIsLoading(true));
      const res = await axiosInstance.put("/api/user/billing", {
        Name: fullName,
        Country: country,
        City: city,
        Zip: zip,
        Address: address,
      });

      if (res.status === 200) {
        dispatch(fetchUserProfile());
        enqueueSnackbar("Sikeres mentés!", {
          variant: "success",
          autoHideDuration: 5000,
        });
      }
    } catch (e) {
      console.error(e);
      if (axios.isAxiosError(e)) {
        if (e?.status === 401 || e?.status === 404) {
          navigate("/auth/login");
          dispatch({ type: "LOGOUT" });
        }

        if (e?.status === 400) {
          enqueueSnackbar("Kérem töltse ki az összes mezőt!", {
            variant: "error",
            autoHideDuration: 5000,
          });
        }
      }
    }
    dispatch(setIsLoading(false));
  };

  const changePassword = async (e: FormEvent<HTMLFormElement>) => {
    e.preventDefault();
    setChangePasswordErrors(null);
    try {
      const formData = new FormData(e.currentTarget);
      const { oldPassword, newPassword, newPasswordRepeat } =
        Object.fromEntries(formData.entries()) as Record<string, string>;

      // Checking empty fields
      const emptyFields = Array.from(formData.entries())
        .filter(([_, value]) => !value)
        .map(([key]) => key);

      if (emptyFields.length > 0) {
        setChangePasswordErrors((prevErrors) => ({
          ...prevErrors,
          ...Object.fromEntries(
            emptyFields.map((field) => [
              field,
              "Minden mező megadása kötelező!",
            ]),
          ),
        }));
        return;
      }

      // Password validation
      const passwordRegex =
        /^(?=.*[a-z])(?=.*[A-Z])(?=.*\d)(?=.*[\W_])[A-Za-z\d\W_]{6,20}$/;
      if (!passwordRegex.test(newPassword)) {
        setChangePasswordErrors((prevErrors) => ({
          ...prevErrors,
          newPassword:
            "A jelszónak 6 és 20 karakter között kell lennie, és tartalmaznia kell legalább egy kisbetűt, egy nagybetűt, egy számot és egy speciális karaktert.",
        }));
      } else if (newPasswordRepeat !== newPassword) {
        setChangePasswordErrors((prevErrors) => ({
          ...prevErrors,
          newPassword: "Az új jelszók nem egyeznek!",
          newPasswordRepeat: "Az új jelszók nem egyeznek!",
        }));
      }

      if (!!changePasswordErrors === false) {
        dispatch(setIsLoading(true));
        const res = await axiosInstance.put("/api/user/change-password", {
          OldPassword: oldPassword,
          NewPassword: newPassword,
        });

        if (res.status === 200) {
          enqueueSnackbar("Sikeres jelszóváltoztatás!", {
            variant: "success",
            autoHideDuration: 5000,
          });
          dispatch(fetchUserProfile());
          (e.target as HTMLFormElement).reset();
          modalRef?.current?.close();
        }
      }
    } catch (e) {
      if (axios.isAxiosError(e)) {
        if (e?.status === 401 || e?.status === 404) {
          enqueueSnackbar("Kérem jelentkezzen be!", {
            variant: "error",
            autoHideDuration: 5000,
          });
        }

        switch (e?.response?.data?.type) {
          case "InvalidOldPassword":
            setChangePasswordErrors((prevErrors) => ({
              ...prevErrors,
              oldPassword: e?.response?.data?.message,
            }));
            break;
          case "SamePasswords":
          case "PasswordNullException":
            setChangePasswordErrors((prevErrors) => ({
              ...prevErrors,
              newPassword: e?.response?.data?.message,
              oldPassword: e?.response?.data?.message,
            }));
            break;
          case "PasswordUpdateFailed":
            enqueueSnackbar("Hiba a jelszó megváltoztatása során!", {
              variant: "error",
              autoHideDuration: 5000,
            });
        }
      }
    }
    dispatch(setIsLoading(false));
  };

  const deleteAccount = async (e: FormEvent<HTMLFormElement>) => {
    e.preventDefault();
    dispatch(setIsLoading(true));
    try {
      const res = await axiosInstance.delete("/api/user/profile");

      if (res.status === 200) {
        enqueueSnackbar("Sikeres fióktörlés!", {
          variant: "success",
          autoHideDuration: 5000,
        });
        dispatch({ type: "LOGOUT" });
        modalRef?.current?.close();
        navigate("/auth/login");
      }
    } catch (e) {
      if (axios.isAxiosError(e)) {
        if (e?.status === 401 || e?.status === 404) {
          enqueueSnackbar("Kérem jelentkezzen be!", {
            variant: "error",
            autoHideDuration: 5000,
          });
        } else if (e?.status === 400) {
          enqueueSnackbar(e?.response?.data?.message, {
            variant: "error",
            autoHideDuration: 5000,
          });
        }
      } else {
        enqueueSnackbar("Hiba történt a törlés során!", {
          variant: "error",
          autoHideDuration: 5000,
        });
      }
    }
    dispatch(setIsLoading(false));
  };

  const setupAuthenticator = async () => {
    try {
      dispatch(setIsLoading(true));
      const res = await axiosInstance.get("/api/2fa/setup");
      if (res.status === 200) {
        setQrCodeBase64(`data:image/png;base64,${res.data?.qrCodeBase64}`);
        setQrCodeKey(res.data?.formattedKey);
      }
    } catch (e) {
      if (axios.isAxiosError(e)) {
        if (e.status === 401) {
          navigate("/auth/login");
          dispatch({ type: "LOGOUT" });
        } else {
          danger(e?.response?.data?.message);
        }
      }
    }
    dispatch(setIsLoading(false));
  };

  const finishTwoFaSetup = async (e: FormEvent<HTMLFormElement>) => {
    e.preventDefault();
    try {
      const formData = new FormData(e.currentTarget);
      const { code } = Object.fromEntries(formData.entries()) as Record<
        string,
        string
      >;
      if (code.trim().length === 0) {
        enqueueSnackbar("A verifikációs kód megadása kötelező!", {
          variant: "error",
          autoHideDuration: 5000,
        });
        return;
      }
      dispatch(setIsLoading(true));
      const res = await axiosInstance.post("/api/2fa/verify-setup", {
        code,
      });
      if (res.status === 200) {
        enqueueSnackbar("Kétfaktoros hitelesítés beállítása sikeres!", {
          variant: "success",
          autoHideDuration: 5000,
        });
        dispatch(fetchUserProfile());
        setQrCodeBase64(null);
        setQrCodeKey(null);
        setVerifyTwoFaSetup(false);
        twoFactorModalRef?.current?.close();
      }
    } catch (e) {
      if (axios.isAxiosError(e)) {
        danger(e?.response?.data?.message);
      }
    }
    dispatch(setIsLoading(false));
  };

  const disableTwoFa = async (e: FormEvent<HTMLFormElement>) => {
    e.preventDefault();
    try {
      const formData = new FormData(e.currentTarget);
      const { twoFaPassword } = Object.fromEntries(
        formData.entries(),
      ) as Record<string, string>;
      if (twoFaPassword.trim().length === 0) {
        enqueueSnackbar("A verifikációs kód megadása kötelező!", {
          variant: "error",
          autoHideDuration: 5000,
        });
        return;
      }
      dispatch(setIsLoading(true));
      const res = await axiosInstance.post("/api/2fa/disable", {
        password: twoFaPassword,
      });
      if (res.status === 200) {
        dispatch(fetchUserProfile());
        enqueueSnackbar("Kétfaktoros azonosítás sikeresen kikapcsolva!", {
          variant: "success",
          autoHideDuration: 5000,
        });
        twoFactorModalRef?.current?.close();
      }
    } catch (e) {
      if (axios.isAxiosError(e)) {
        danger(e?.response?.data?.message);
      }
    }
    dispatch(setIsLoading(false));
  };

  const linkAccount = async (provider: "Google" | "Facebook" | "Microsoft") => {
    if (!linkedAccounts.find((acc) => acc.provider === provider)) {
      const popup = window.open(
        `https://localhost:7204/api/external-login/link-account/${provider}`,
        "_blank",
        "width=600,height=600",
      );

      const messageListener = async (event: MessageEvent) => {
        if (event.origin !== "https://localhost:7204") return;

        const { type, message } = event.data as {
          type?: string;
          message?: string;
        };

        if (type !== "Success") {
          enqueueSnackbar(message || "Hiba történt!", {
            variant: "error",
            autoHideDuration: 5000,
          });
        } else {
          enqueueSnackbar("Sikeres összekapcsolás!", {
            variant: "success",
            autoHideDuration: 5000,
          });
          fetchLinkedAccounts();
        }

        window.removeEventListener("message", messageListener);
        popup?.close();
        await fetchLinkedAccounts();
      };

      window.addEventListener("message", messageListener);
    } else {
      try {
        const res = await axiosInstance.delete(
          `/api/external-login/linked-accounts/${provider}`,
        );

        if (res.status === 200) {
          const { type, message } = res.data as {
            type: string;
            message: string;
          };

          if (type !== "Success") {
            enqueueSnackbar(message || "Hiba történt!", {
              variant: "error",
              autoHideDuration: 5000,
            });
          } else {
            enqueueSnackbar("Sikeres törlés!", {
              variant: "success",
              autoHideDuration: 5000,
            });
            await fetchLinkedAccounts();
          }
        }
      } catch (e) {
        if (axios.isAxiosError(e)) {
          enqueueSnackbar(e?.response?.data?.message || "Hiba történt!", {
            variant: "error",
            autoHideDuration: 5000,
          });
        }
      }
    }
  };

  return (
    <div className={styles["container"]}>
      <Modal
        maxWidth={400}
        modalRef={modalRef}
        type={"bookedEvent"}
        title={modalTitle || ""}
      >
        {modalTitle === "Jelszó megváltoztatása" ? (
          <>
            <form className={styles["form"]} onSubmit={changePassword}>
              <div className={styles["form-group"]}>
                <label htmlFor="oldPassword" className={styles["form-label"]}>
                  Régi jelszó
                </label>
                <Input
                  type="password"
                  name={"oldPassword"}
                  id="oldPassword"
                  styles={{
                    border: changePasswordErrors?.oldPassword
                      ? "3px solid var(--red)"
                      : "2px solid var(--dark-blue)",
                  }}
                  required={true}
                  onChange={() => {}}
                />
                {changePasswordErrors?.oldPassword && (
                  <span className={styles["danger-text"]}>
                    {changePasswordErrors?.oldPassword}
                  </span>
                )}
              </div>
              <div className={styles["form-group"]}>
                <label htmlFor="newPassword" className={styles["form-label"]}>
                  Új jelszó
                </label>
                <Input
                  type="password"
                  name={"newPassword"}
                  id="newPassword"
                  styles={{
                    border: changePasswordErrors?.newPassword
                      ? "3px solid var(--red)"
                      : "2px solid var(--dark-blue)",
                  }}
                  required={true}
                  onChange={() => {}}
                />
                {changePasswordErrors?.newPassword && (
                  <span className={styles["danger-text"]}>
                    {changePasswordErrors?.newPassword}
                  </span>
                )}
              </div>
              <div className={styles["form-group"]}>
                <label
                  htmlFor="newPasswordRepeat"
                  className={styles["form-label"]}
                >
                  Új jelszó ismétlése
                </label>
                <Input
                  type="password"
                  name={"newPasswordRepeat"}
                  id="newPasswordRepeat"
                  styles={{
                    border: changePasswordErrors?.newPasswordRepeat
                      ? "3px solid var(--red)"
                      : "2px solid var(--dark-blue)",
                  }}
                  required={true}
                  onChange={() => {}}
                />
                {changePasswordErrors?.newPasswordRepeat && (
                  <span className={styles["danger-text"]}>
                    {changePasswordErrors?.newPasswordRepeat}
                  </span>
                )}
              </div>
              <div className={styles["modal-buttons"]}>
                <Button
                  buttonEvent={() => {
                    modalRef?.current?.close();
                  }}
                  type={"button"}
                  styles={{
                    backgroundColor: "var(--red)",
                    color: "var(--white)",
                    padding: "0.5rem",
                  }}
                >
                  Mégsem
                </Button>
                <Button
                  buttonEvent={() => {}}
                  type={"submit"}
                  styles={{
                    backgroundColor: "var(--blue)",
                    color: "var(--white)",
                    padding: "0.5rem",
                  }}
                >
                  Mentés
                </Button>
              </div>
            </form>
          </>
        ) : (
          <>
            <form
              onSubmit={deleteAccount}
              className={styles["modal-container"]}
            >
              <h2 className={styles["account-delete-danger"]}>
                A művelet nem visszavonható!
              </h2>
              <div className={styles["modal-buttons"]}>
                <Button
                  buttonEvent={() => {
                    modalRef?.current?.close();
                  }}
                  type={"button"}
                  styles={{
                    backgroundColor: "var(--blue)",
                    color: "var(--white)",
                    padding: "0.5rem",
                  }}
                >
                  Mégsem
                </Button>
                <Button
                  buttonEvent={() => {}}
                  type={"submit"}
                  styles={{
                    backgroundColor: "var(--red)",
                    color: "var(--white)",
                    padding: "0.5rem",
                  }}
                >
                  Törlés
                </Button>
              </div>
            </form>
          </>
        )}
      </Modal>
      <Modal
        maxWidth={400}
        modalRef={twoFactorModalRef}
        type={"bookedEvent"}
        title={
          user?.twoFA?.authenticator
            ? "Kétlépcsős azonosítás kikapcsolása"
            : "Kétlépcsős azonosítás bekapcsolása"
        }
        onClose={() => {
          setVerifyTwoFaSetup(false);
        }}
      >
        <div className={styles["twofa-container"]}>
          <Toaster position={"bottom-center"} />
          {!user?.twoFA.authenticator ? (
            !verifyTwoFaSetup ? (
              <>
                <span className={styles["info"]}>
                  Az autentikátor alkalmazással szkennelje be a QR kódot, vagy
                  írja be az alábbi szöveges kódot a kezdéshez. Amennyiben
                  végzett, nyomjon a tovább gombra!
                </span>
                <span className={styles["code"]}>{qrCodeKey}</span>
                <img
                  className={styles["qr-code"]}
                  src={qrCodeBase64 || ""}
                  alt={"Qr kód"}
                />
                <Button
                  buttonEvent={() => setVerifyTwoFaSetup(true)}
                  styles={{
                    backgroundColor: "var(--blue)",
                    color: "var(--white)",
                    padding: "0.5rem 1rem",
                  }}
                >
                  Tovább
                </Button>
              </>
            ) : (
              <>
                <form className={styles["form"]} onSubmit={finishTwoFaSetup}>
                  <div className={styles["form-group"]}>
                    <label htmlFor={"code"} className={styles["form-label"]}>
                      Most írja be az applikáció által kijelzett 6 számjegyű
                      kódot.
                    </label>
                    <Input
                      type="number"
                      name={"code"}
                      id="code"
                      required={true}
                      onChange={() => {}}
                    />
                  </div>
                  <div className={styles["form-group"]}>
                    <Button
                      type={"submit"}
                      buttonEvent={() => {}}
                      styles={{
                        backgroundColor: "var(--blue)",
                        color: "var(--white)",
                        padding: "0.5rem 1rem",
                      }}
                    >
                      Véglegesítés
                    </Button>
                  </div>
                </form>
              </>
            )
          ) : (
            <>
              <form className={styles["form"]} onSubmit={disableTwoFa}>
                <div className={styles["form-group"]}>
                  <label
                    htmlFor={"twoFaPassword"}
                    className={styles["form-label"]}
                  >
                    A kétfaktoros azonosítás kikapcsolásához adja meg jelszavát!
                  </label>
                  <Input
                    type="password"
                    name={"twoFaPassword"}
                    id="twoFaPassword"
                    required={true}
                    onChange={() => {}}
                  />
                </div>
                <div className={styles["form-group"]}>
                  <Button
                    type={"submit"}
                    buttonEvent={() => {}}
                    styles={{
                      backgroundColor: "var(--blue)",
                      color: "var(--white)",
                      padding: "0.5rem 1rem",
                    }}
                  >
                    Megerősítés
                  </Button>
                </div>
              </form>
            </>
          )}
        </div>
      </Modal>

      <Title styles={{ fontSize: "1.8rem" }}>Fiókom</Title>
      <Title styles={{ fontSize: "1rem", fontWeight: "400", margin: "0" }}>
        Üdv, {user?.userName} (
        {role === "Client"
          ? "Ügyfél"
          : role === "Organizer"
            ? "Szervező"
            : role}
        )
      </Title>

      <div className={styles["avatar-container"]}>
        {user?.hasAvatar ? (
          <img
            src={avatar || ""}
            alt={"User profile"}
            className={styles["avatar-image"]}
          />
        ) : (
          <div className={styles["avatar-placeholder"]}>
            <FontAwesomeIcon icon={faUser} />
          </div>
        )}
        <Button
          buttonEvent={() => {
            avatarRef?.current?.click();
          }}
          styles={{
            backgroundColor: "var(--cyan)",
            color: "var(--white)",
            margin: "1rem 0 0 0",
            padding: "0.5rem",
          }}
        >
          <FontAwesomeIcon icon={faPencil} className={styles["pencil-icon"]} />{" "}
          Profilkép módosítása
        </Button>
        <div className="d-none">
          <Input
            type={"file"}
            id={"avatar"}
            name={"avatar"}
            ref={avatarRef}
            onChange={async (e) => {
              if (e) await handleFileChange(e);
            }}
          />
        </div>
      </div>

      <div className={styles["others"]}>
        <form className={styles["form"]} onSubmit={saveBasicData}>
          <div className={styles["form-group"]}>
            <label htmlFor="name" className={styles["form-label"]}>
              Név
            </label>
            <Input
              type="text"
              name={"name"}
              id="name"
              defaultValue={user?.userName}
              styles={{
                border: basicDataErrors?.name
                  ? "3px solid var(--red)"
                  : "2px solid var(--dark-blue)",
              }}
              required={true}
              onChange={() => {}}
            />
            {basicDataErrors?.name && (
              <span className={styles["danger-text"]}>
                {basicDataErrors?.name}
              </span>
            )}
          </div>

          <div className={styles["form-group"]}>
            <label htmlFor="email" className={styles["form-label"]}>
              E-mail cím
            </label>
            <Input
              type="email"
              name={"email"}
              id="email"
              defaultValue={user?.email}
              styles={{
                border: basicDataErrors?.email
                  ? "3px solid var(--red)"
                  : "2px solid var(--dark-blue)",
              }}
              required={true}
              onChange={() => {}}
            />
            {basicDataErrors?.email && (
              <span className={styles["danger-text"]}>
                {basicDataErrors?.email}
              </span>
            )}
          </div>
          <div className={styles["form-group"]}>
            <label htmlFor="phone" className={styles["form-label"]}>
              Telefonszám
            </label>
            <Input
              type="tel"
              name={"phone"}
              defaultValue={user?.phoneNumber}
              placeholder={"+36301234567"}
              id="phone"
              styles={{
                border: basicDataErrors?.phone
                  ? "3px solid var(--red)"
                  : "2px solid var(--dark-blue)",
              }}
              required={true}
              onChange={() => {}}
            />
            {basicDataErrors?.phone && (
              <span className={styles["danger-text"]}>
                {basicDataErrors?.phone}
              </span>
            )}
          </div>
          {user?.role === "Client" ? (
            <>
              <div className={styles["form-group"]}>
                <label htmlFor="birthDate" className={styles["form-label"]}>
                  Születési dátum
                </label>
                <Input
                  type="date"
                  name={"birthDate"}
                  id="birthDate"
                  defaultValue={
                    user?.birthDate ? new Date(user?.birthDate) : ""
                  }
                  styles={{
                    border: basicDataErrors?.birthDate
                      ? "3px solid var(--red)"
                      : "2px solid var(--dark-blue)",
                  }}
                  required={role === "Client"}
                  onChange={() => {}}
                />
                {basicDataErrors?.birthDate && (
                  <span className={styles["danger-text"]}>
                    {basicDataErrors?.birthDate}
                  </span>
                )}
              </div>
              <div className={styles["form-group"]}>
                <label htmlFor="gender" className={styles["form-label"]}>
                  Nem
                </label>
                <Select
                  id={"gender"}
                  name={"gender"}
                  onChange={() => {}}
                  required={role === "Client"}
                  defaultValue={user?.gender === 0 ? "male" : "female"}
                  styles={{
                    border: basicDataErrors?.gender
                      ? "3px solid var(--red)"
                      : "2px solid var(--dark-blue)",
                  }}
                  options={[
                    {
                      id: "male",
                      value: "Férfi",
                    },
                    {
                      id: "female",
                      value: "Nő",
                    },
                  ]}
                />
                {basicDataErrors?.birthDate && (
                  <span className={styles["danger-text"]}>
                    {basicDataErrors?.birthDate}
                  </span>
                )}
              </div>
            </>
          ) : user?.role === "Organizer" ? (
            <>
              <div className={styles["form-group"]}>
                <label htmlFor="description" className={styles["form-label"]}>
                  Leírás
                </label>
                <Textarea
                  name={"description"}
                  id={"description"}
                  defaultValue={detailedUserData?.data?.description}
                  onChange={() => {}}
                  required={true}
                  styles={{
                    border: basicDataErrors?.description
                      ? "3px solid var(--red)"
                      : "2px solid var(--dark-blue)",
                  }}
                  placeholder={"Leírás..."}
                />
                {basicDataErrors?.description && (
                  <span className={styles["danger-text"]}>
                    {basicDataErrors?.description}
                  </span>
                )}
              </div>
              <div className={styles["form-group"]}>
                <label htmlFor="address" className={styles["form-label"]}>
                  Székhely
                </label>
                <Input
                  type="text"
                  name={"address"}
                  id="address"
                  styles={{
                    border: basicDataErrors?.address
                      ? "3px solid var(--red)"
                      : "2px solid var(--dark-blue)",
                  }}
                  defaultValue={detailedUserData?.data?.location}
                  required={role === "Organizer"}
                  onChange={() => {}}
                />
                {basicDataErrors?.address && (
                  <span className={styles["danger-text"]}>
                    {basicDataErrors?.address}
                  </span>
                )}
              </div>
              <div className={styles["form-group"]}>
                <label htmlFor="eventTypes" className={styles["form-label"]}>
                  Rendezvény típusok
                </label>
                <div className={styles["event-type"]}>
                  <div className={styles["event-type-input"]}>
                    {eventTypes && showEventTypesSelect ? (
                      <Select
                        onChange={(e) => {
                          if (e) setNewEventType(e.target.value);
                        }}
                        placeholder={"Kérem válasszon..."}
                        styles={{
                          width: "100%",
                          border: basicDataErrors?.eventTypes
                            ? "3px solid var(--red)"
                            : "2px solid var(--dark-blue)",
                        }}
                        ref={eventTypeSelectRef}
                        options={
                          eventTypes
                            ? eventTypes.map((eventType) => ({
                                id: eventType,
                                value: eventType,
                              }))
                            : []
                        }
                        name={"eventTypeSelect"}
                      />
                    ) : (
                      <Input
                        type={"text"}
                        name={"eventTypeInput"}
                        ref={eventTypeInputRef}
                        placeholder={"Kérem írjon be egy rendezvénytípust..."}
                        styles={{
                          width: "100%",
                          border: basicDataErrors?.eventTypes
                            ? "3px solid var(--red)"
                            : "2px solid var(--dark-blue)",
                        }}
                        onChange={(e) => {
                          if (e) setNewEventType(e.target.value);
                        }}
                      />
                    )}
                  </div>
                  <FontAwesomeIcon
                    style={{
                      color: !eventTypes ? "rgba(0,0,0,.2)" : "inherit",
                    }}
                    onClick={() =>
                      setShowEventTypesSelect(!showEventTypesSelect)
                    }
                    icon={faArrowRightArrowLeft}
                  />
                  <Button
                    buttonEvent={() => {
                      setBasicDataErrors((prevErrors) => ({
                        ...prevErrors,
                        eventTypes: "",
                      }));
                      if (!!newEventType && newEventType?.length < 3) {
                        setBasicDataErrors((prevErrors) => ({
                          ...prevErrors,
                          eventTypes:
                            "A rendezvény típusa legalább 3 karakternek kell lennie!",
                        }));
                        return;
                      } else if (
                        !!newEventType &&
                        !isNaN(parseFloat(newEventType))
                      ) {
                        setBasicDataErrors((prevErrors) => ({
                          ...prevErrors,
                          eventTypes:
                            "A rendezvény típusa nem tartalmazhat csak számokat!",
                        }));
                        return;
                      }

                      if (
                        !!newEventType &&
                        !organizerEventTypes?.includes(newEventType)
                      ) {
                        setOrganizerEventTypes(
                          organizerEventTypes
                            ? [...organizerEventTypes, newEventType ?? ""]
                            : [newEventType ?? ""],
                        );

                        setNewEventType(null);

                        if (eventTypeSelectRef.current) {
                          eventTypeSelectRef.current.value = "";
                        }
                        if (eventTypeInputRef.current) {
                          eventTypeInputRef.current.value = "";
                        }
                      }
                    }}
                    styles={{
                      borderRadius: "50%",
                      backgroundColor: "var(--blue)",
                      color: "var(--white)",
                      width: "24px",
                      height: "24px",
                    }}
                    type={"button"}
                  >
                    <FontAwesomeIcon icon={faPlus} />
                  </Button>
                </div>

                {basicDataErrors?.eventTypes && (
                  <span className={styles["danger-text"]}>
                    {basicDataErrors?.eventTypes}
                  </span>
                )}

                <div className={styles["chosen-event-type"]}>
                  {organizerEventTypes &&
                    organizerEventTypes.map((eventType) => (
                      <div
                        className={styles["event-type-text"]}
                        key={eventType}
                      >
                        <span>{eventType}</span>
                        <Button
                          buttonEvent={() => {
                            setOrganizerEventTypes(
                              organizerEventTypes.filter(
                                (type) => type !== eventType,
                              ),
                            );

                            if (eventTypeSelectRef.current) {
                              eventTypeSelectRef.current.value = "";
                            }
                            if (eventTypeInputRef.current) {
                              eventTypeInputRef.current.value = "";
                            }
                          }}
                          type={"button"}
                          styles={{
                            borderRadius: "50%",
                            backgroundColor: "var(--red)",
                            color: "var(--white)",
                            width: "24px",
                            height: "24px",
                          }}
                        >
                          <FontAwesomeIcon
                            icon={faPlus}
                            className={styles["rotated"]}
                          />
                        </Button>
                      </div>
                    ))}
                </div>
              </div>
            </>
          ) : (
            <></>
          )}
          <Button
            buttonEvent={() => {}}
            type={"submit"}
            styles={{
              backgroundColor: "var(--dark-blue)",
              color: "var(--white)",
              width: "100%",
              fontSize: "16px",
            }}
          >
            Frissítés
          </Button>
        </form>

        <div className={styles["secure"]}>
          <div className={styles["section-title"]}>
            <h2 className={styles["section-title-text"]}>Biztonság</h2>
            <div className={styles["line"]}></div>
          </div>
          <div className={styles["secure-group"]}>
            <Button
              buttonEvent={() => {
                setModalTitle("Jelszó megváltoztatása");
                modalRef?.current?.showModal();
              }}
              styles={{
                backgroundColor: "var(--blue)",
                color: "var(--white)",
                padding: "0.5rem 1rem",
              }}
            >
              Jelszó megváltoztatása
            </Button>
            {user?.lastPasswordChange && (
              <span>
                Utolsó változtatás:{" "}
                {new Date(user?.lastPasswordChange).toLocaleDateString()}
              </span>
            )}
          </div>
          <div className={styles["secure-group"]}>
            <Button
              buttonEvent={async () => {
                if (!user?.twoFA?.authenticator) {
                  await setupAuthenticator();
                }
                twoFactorModalRef.current?.showModal();
              }}
              styles={{
                backgroundColor: user?.twoFA?.authenticator
                  ? "var(--red)"
                  : "var(--blue)",
                color: "var(--white)",
                padding: "0.5rem 1rem",
              }}
            >
              {user?.twoFA?.authenticator
                ? "Kétlépcsős azonosítás kikapcsolása"
                : "Kétlépcsős azonosítás bekapcsolása"}
            </Button>
            <span>Autentikátor</span>
          </div>
          <div className={styles["secure-group"]}>
            <Button
              buttonEvent={() => {
                setModalTitle("Tényleg törli fiókját?");
                modalRef?.current?.showModal();
              }}
              styles={{
                backgroundColor: "var(--red)",
                color: "var(--white)",
                padding: "0.5rem 1rem",
              }}
            >
              Fiók törlése
            </Button>
            <span>Nem visszavonható!</span>
          </div>
          <h3>Külső fiókhoz hozzárendelés</h3>
          <div className={styles["secure-group"]}>
            <Button
              buttonEvent={async () => linkAccount("Google")}
              styles={{
                backgroundColor: "var(--white)",
                color: !linkedAccounts.find((acc) => acc.provider === "Google")
                  ? "var(--dark-blue)"
                  : "var(--red)",
                padding: "0.5rem 1rem",
                border: !linkedAccounts.find((acc) => acc.provider === "Google")
                  ? "2px solid var(--blue)"
                  : "2px solid var(--red)",
              }}
            >
              <FontAwesomeIcon icon={faGoogle} style={{ marginRight: 10 }} />{" "}
              <p style={{ fontWeight: "bold" }}>
                Google fiók{" "}
                {!linkedAccounts.find((acc) => acc.provider === "Google")
                  ? "hozzáadása"
                  : "eltávolítása"}
              </p>
            </Button>
          </div>
          <div className={styles["secure-group"]}>
            <Button
              buttonEvent={async () => linkAccount("Facebook")}
              styles={{
                backgroundColor: "var(--white)",
                color: !linkedAccounts.find(
                  (acc) => acc.provider === "Facebook",
                )
                  ? "var(--dark-blue)"
                  : "var(--red)",
                padding: "0.5rem 1rem",
                border: !linkedAccounts.find(
                  (acc) => acc.provider === "Facebook",
                )
                  ? "2px solid var(--blue)"
                  : "2px solid var(--red)",
              }}
            >
              <FontAwesomeIcon icon={faFacebook} style={{ marginRight: 10 }} />{" "}
              <p style={{ fontWeight: "bold" }}>
                Facebook fiók{" "}
                {!linkedAccounts.find((acc) => acc.provider === "Facebook")
                  ? "hozzáadása"
                  : "eltávolítása"}
              </p>
            </Button>
          </div>
          <div className={styles["secure-group"]}>
            <Button
              buttonEvent={async () => linkAccount("Microsoft")}
              styles={{
                backgroundColor: "var(--white)",
                color: !linkedAccounts.find(
                  (acc) => acc.provider === "Microsoft",
                )
                  ? "var(--dark-blue)"
                  : "var(--red)",
                padding: "0.5rem 1rem",
                border: !linkedAccounts.find(
                  (acc) => acc.provider === "Microsoft",
                )
                  ? "2px solid var(--blue)"
                  : "2px solid var(--red)",
              }}
            >
              <FontAwesomeIcon icon={faMicrosoft} style={{ marginRight: 10 }} />{" "}
              <p style={{ fontWeight: "bold" }}>
                Microsoft fiók{" "}
                {!linkedAccounts.find((acc) => acc.provider === "Microsoft")
                  ? "hozzáadása"
                  : "eltávolítása"}
              </p>
            </Button>
          </div>
        </div>

        <form className={styles["form"]} onSubmit={saveBillingData}>
          <div className={styles["section-title"]}>
            <h2 className={styles["section-title-text"]}>Számlázási cím</h2>
            <div className={styles["line"]}></div>
          </div>
          <div className={styles["form-group"]}>
            <label htmlFor="fullName" className={styles["form-label"]}>
              Teljes név
            </label>
            <Input
              type="text"
              name={"fullName"}
              id="fullName"
              styles={{
                border: billingDataErrors?.fullName
                  ? "3px solid var(--red)"
                  : "2px solid var(--dark-blue)",
              }}
              defaultValue={user?.billing?.name}
              required={true}
              onChange={() => {}}
            />
            {billingDataErrors?.fullName && (
              <span className={styles["danger-text"]}>
                {billingDataErrors?.fullName}
              </span>
            )}
          </div>
          <div className={styles["form-group"]}>
            <label htmlFor="country" className={styles["form-label"]}>
              Ország
            </label>
            <Select
              id={"country"}
              name={"country"}
              onChange={() => {}}
              defaultValue={user?.billing?.country}
              styles={{
                border: billingDataErrors?.country
                  ? "3px solid var(--red)"
                  : "2px solid var(--dark-blue)",
              }}
              required={true}
              options={[
                { id: "Magyarország", value: "Magyarország" },
                { id: "Németország", value: "Németország" },
              ]}
            />
            {billingDataErrors?.country && (
              <span className={styles["danger-text"]}>
                {billingDataErrors?.country}
              </span>
            )}
          </div>
          <div className={styles["form-group-inline"]}>
            <div className={styles["group-inline"]}>
              <label htmlFor="zip" className={styles["form-label"]}>
                Irányítószám
              </label>
              <Input
                type="text"
                name={"zip"}
                id="zip"
                defaultValue={user?.billing?.zip}
                styles={{
                  border: billingDataErrors?.zip
                    ? "3px solid var(--red)"
                    : "2px solid var(--dark-blue)",
                }}
                required={true}
                onChange={() => {}}
              />
              {billingDataErrors?.zip && (
                <span className={styles["danger-text"]}>
                  {billingDataErrors?.zip}
                </span>
              )}
            </div>
            <div className={styles["group-inline"]}>
              <label htmlFor="city" className={styles["form-label"]}>
                Település
              </label>
              <Input
                type="text"
                name={"city"}
                id="city"
                defaultValue={user?.billing?.city}
                styles={{
                  border: billingDataErrors?.city
                    ? "3px solid var(--red)"
                    : "2px solid var(--dark-blue)",
                }}
                required={true}
                onChange={() => {}}
              />
              {billingDataErrors?.city && (
                <span className={styles["danger-text"]}>
                  {billingDataErrors?.city}
                </span>
              )}
            </div>
          </div>
          <div className={styles["form-group"]}>
            <label htmlFor="address" className={styles["form-label"]}>
              Utca, házszám
            </label>
            <Input
              type="text"
              name={"address"}
              id="address"
              defaultValue={user?.billing?.address}
              styles={{
                border: billingDataErrors?.address
                  ? "3px solid var(--red)"
                  : "2px solid var(--dark-blue)",
              }}
              required={true}
              onChange={() => {}}
            />
            {billingDataErrors?.address && (
              <span className={styles["danger-text"]}>
                {billingDataErrors?.address}
              </span>
            )}
          </div>
          <Button
            buttonEvent={() => {}}
            type={"submit"}
            styles={{
              backgroundColor: "var(--dark-blue)",
              color: "var(--white)",
              width: "100%",
              fontSize: "16px",
            }}
          >
            Mentés
          </Button>
        </form>

        {user?.role === "Client" && (
          <div className={styles["discounts"]}>
            <div className={styles["section-title"]}>
              <h2 className={styles["section-title-text"]}>Kedvezmények</h2>
              <div className={styles["line"]}></div>
            </div>
            {!detailedUserData?.coupons?.length ? (
              <span className={styles["no-coupon"]}>
                Jelenleg még nincs kedvezményed!
              </span>
            ) : (
              <div className={styles["coupon-list"]}>
                {detailedUserData?.coupons?.map((coupon) => (
                  <div className={styles["coupon-item"]} key={coupon.name}>
                    <ServiceCard
                      status={"New"}
                      title={coupon.name}
                      value={coupon.value ? `${coupon.value} Ft` : "kupon"}
                      serviceStyles={{ margin: "0px" }}
                    />
                  </div>
                ))}
              </div>
            )}
          </div>
        )}

        <div className={styles["other-informations"]}>
          <div className={styles["section-title"]}>
            <h2 className={styles["section-title-text"]}>Egyéb információk</h2>
            <div className={styles["line"]}></div>
          </div>
          <div className={styles["items"]}>
            <div className={styles["item"]}>
              <span className={styles["name"]}>Regisztrált: </span>
              <span className={styles["value"]}>
                {otherInfos?.registrated
                  ? new Date(otherInfos.registrated)?.toLocaleDateString()
                  : "-"}
              </span>
            </div>
            <div className={styles["item"]}>
              <span className={styles["name"]}>Összes költés: </span>
              <span className={styles["value"]}>
                {otherInfos?.allSpends ? otherInfos?.allSpends + " Ft" : "-"}
              </span>
            </div>
            <div className={styles["item"]}>
              <span className={styles["name"]}>Összes rendezvény: </span>
              <span className={styles["value"]}>
                {otherInfos?.allEvents ? otherInfos?.allEvents + " db" : "-"}
              </span>
            </div>
            <div className={styles["item"]}>
              <span className={styles["name"]}>Szervezett rendezvények: </span>
              <span className={styles["value"]}>
                {otherInfos?.eventTypes
                  ? otherInfos?.eventTypes.map((type) => type?.name).join(", ")
                  : "-"}
              </span>
            </div>
            <div className={styles["item"]}>
              <span className={styles["name"]}>Értékelések száma: </span>
              <span className={styles["value"]}>
                {otherInfos?.reviewsCount
                  ? otherInfos?.reviewsCount + " db"
                  : "-"}
              </span>
            </div>
            <div className={styles["item"]}>
              <span className={styles["name"]}>Váltott üzenetek száma: </span>
              <span className={styles["value"]}>
                {otherInfos?.chatsCount ? otherInfos?.chatsCount + " db" : "-"}
              </span>
            </div>
            <div className={styles["item"]}>
              <span className={styles["name"]}>
                {user?.role === "Client" ? (
                  <>Legkedveltebb szolgáltatás: </>
                ) : (
                  <>Legnépszerűbb szolgáltatás: </>
                )}
              </span>
              <span className={styles["value"]}>
                {otherInfos?.favouriteService
                  ? otherInfos?.favouriteService
                  : "-"}
              </span>
            </div>
            <div className={styles["item"]}>
              <span className={styles["name"]}>Legdrágább rendezvény: </span>
              <span className={styles["value"]}>
                {otherInfos?.mostExpensiveEvent?.eventServices
                  ? `${otherInfos.mostExpensiveEvent.name} (${otherInfos.mostExpensiveEvent.eventServices.reduce(
                      (sum, service) => sum + (service.price || 0),
                      0,
                    )} Ft)`
                  : "-"}
              </span>
            </div>
          </div>
        </div>
      </div>
    </div>
  );
};

export default MyAccount;
