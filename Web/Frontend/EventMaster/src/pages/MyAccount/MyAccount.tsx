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
import { l } from "../../utils/translate.ts";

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
  const { user, detailedUserData, dictionary } = useAppSelector(
    (state) => state.user,
  );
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

  // The danger function displays an error toast message with a custom icon and style, used to notify the user of an error or problem.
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

  // The useEffect hook runs the fetchLinkedAccounts function once, right after the component mounts, to retrieve linked accounts.
  useEffect(() => {
    fetchLinkedAccounts();
    dispatch(fetchDetailedUserData({role: user?.role || ""}))
  }, []);

  // The useEffect hook triggers the fetchAvatar function whenever the user object changes and the user has an avatar.
  useEffect(() => {
    if (user?.hasAvatar) {
      fetchAvatar();
    }
  }, [user]);

  // The useEffect hook updates the organizerEventTypes state by mapping over the eventTypes of detailedUserData whenever detailedUserData changes.
  useEffect(() => {
    setOrganizerEventTypes(
      detailedUserData?.data?.eventTypes?.map((eventType) => eventType.name) ||
        [],
    );
  }, [detailedUserData]);

  // fetchLinkedAccounts is an async function that makes an API request to retrieve linked external accounts and updates the state with the result. If there's an error, it shows an error message via enqueueSnackbar.
  const fetchLinkedAccounts = async () => {
    try {
      const res = await axiosInstance.get(
        "/api/external-login/linked-accounts",
      );
      setLinkedAccounts(res?.data?.linkedAccounts);
    } catch (e) {
      if (axios.isAxiosError(e)) {
        enqueueSnackbar(l(dictionary, e?.response?.data?.type), {
          variant: "error",
          autoHideDuration: 5000,
        });
      }
    }
  };

  // fetchAvatar is an async function that retrieves the user's avatar from the server as a blob, creates an object URL from the blob, and updates the avatar state. It also manages the loading state during the process.
  const fetchAvatar = async () => {
    dispatch(setIsLoading(true));
    const res = await axiosInstance.get("/api/user/avatar", {
      responseType: "blob",
    });
    const imageUrl = URL.createObjectURL(res.data);
    setAvatar(imageUrl);
    dispatch(setIsLoading(false));
  };

  // handleFileChange is an async function triggered when the user selects a file for their avatar. It sends the file as part of a FormData object to the server, and updates the user's profile upon success. It also handles error scenarios, including navigation to login if the user is logged out or not found.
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
        enqueueSnackbar(l(dictionary, "save_success"), {
          variant: "success",
          autoHideDuration: 5000,
        });
      } catch (e) {
        if (axios.isAxiosError(e)) {
          switch (e.response?.data?.type) {
            case "user_not_found":
            case "account_logged_out":
              navigate("/auth/login");
              dispatch({ type: "LOGOUT" });
              break;
            default:
              enqueueSnackbar(l(dictionary, e.response?.data?.type), {
                variant: "error",
                autoHideDuration: 5000,
              });
          }
        }
      }
    }
    dispatch(setIsLoading(false));
  };

  // saveBasicData is an async function triggered upon submitting a form to save basic user data. It validates fields based on the user role (Client or Organizer), checks for correct email and phone formats, ensures required fields are filled, and handles role-specific validations. Upon success, it updates the user's profile and shows a success message, or handles errors appropriately by displaying error messages or navigating the user to the login page if needed.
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
          emptyFields.map((field) => [
            field,
            l(dictionary, "all_fields_mandatory"),
          ]),
        ),
      }));
      return;
    }

    // Checking email
    const emailRegex = /^[a-zA-Z0-9._%+-]+@[a-zA-Z0-9.-]+\.[a-zA-Z]{2,}$/;
    if (!emailRegex.test(email)) {
      setBasicDataErrors((prevErrors) => ({
        ...prevErrors,
        email: l(dictionary, "enter_valid_email"),
      }));
    }

    // Checking phone
    const phoneRegex = /^\+[1-9]\d{6,14}$/;
    if (!phoneRegex.test(phone)) {
      setBasicDataErrors((prevErrors) => ({
        ...prevErrors,
        phone: l(dictionary, "phone_format"),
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
          birthDate: l(dictionary, "min_age"),
        }));
      }

      if (gender !== "male" && gender !== "female") {
        setBasicDataErrors((prevErrors) => ({
          ...prevErrors,
          gender: l(dictionary, "enter_gender"),
        }));
      }
    }

    if (role === "Organizer") {
      if (!!organizerEventTypes && organizerEventTypes?.length < 1) {
        setBasicDataErrors((prevErrors) => ({
          ...prevErrors,
          eventTypes: l(dictionary, "min_type"),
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
            enqueueSnackbar(l(dictionary, "save_success"), {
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
              enqueueSnackbar(l(dictionary, "save_success"), {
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
          enqueueSnackbar(l(dictionary, e?.response?.data?.type), {
            variant: "error",
            autoHideDuration: 5000,
          });
        }
      }
    }
    dispatch(setIsLoading(false));
  };

  // saveBillingData is an async function triggered upon submitting a form to save billing information. It checks for empty fields and displays error messages if any required field is missing. Upon successful submission, it updates the user's billing data, fetches the updated profile, and shows a success message. If an error occurs, appropriate error messages are shown or the user is redirected to the login page if needed.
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
              l(dictionary, "all_fields_mandatory"),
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
        enqueueSnackbar(l(dictionary, "save_success"), {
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
          enqueueSnackbar(l(dictionary, "fill_all_fields"), {
            variant: "error",
            autoHideDuration: 5000,
          });
        }
      }
    }
    dispatch(setIsLoading(false));
  };

  // changePassword is an async function triggered upon submitting a form to change the user's password. It performs checks for empty fields, validates the new password, and compares it with the confirmation password. Upon successful password change, it updates the user profile, shows a success message, and closes the modal. If errors occur, appropriate error messages are displayed, and if the old password is incorrect or other issues arise, the user is notified.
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
              l(dictionary, "all_fields_mandatory"),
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
          newPassword: l(dictionary, "password_requirements"),
        }));
      } else if (newPasswordRepeat !== newPassword) {
        setChangePasswordErrors((prevErrors) => ({
          ...prevErrors,
          newPassword: l(dictionary, "new_passwords_mismatch"),
          newPasswordRepeat: l(dictionary, "new_passwords_mismatch"),
        }));
      }

      if (!!changePasswordErrors === false) {
        dispatch(setIsLoading(true));
        const res = await axiosInstance.put("/api/user/change-password", {
          OldPassword: oldPassword,
          NewPassword: newPassword,
        });

        if (res.status === 200) {
          enqueueSnackbar(l(dictionary, "password_change_success"), {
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
          enqueueSnackbar(l(dictionary, "please_login"), {
            variant: "error",
            autoHideDuration: 5000,
          });
        }

        switch (e?.response?.data?.type) {
          case "invalid_old_password":
            setChangePasswordErrors((prevErrors) => ({
              ...prevErrors,
              oldPassword: l(dictionary, e?.response?.data?.type),
            }));
            break;
          case "passwords_cannot_match":
          case "password_length":
            setChangePasswordErrors((prevErrors) => ({
              ...prevErrors,
              newPassword: l(dictionary, e?.response?.data?.type),
              oldPassword: l(dictionary, e?.response?.data?.type),
            }));
            break;
          case "password_update_failed":
            enqueueSnackbar(l(dictionary, "password_change_error"), {
              variant: "error",
              autoHideDuration: 5000,
            });
        }
      }
    }
    dispatch(setIsLoading(false));
  };

  // deleteAccount is an async function that handles the account deletion process. It sends a request to delete the user's profile. Upon success, it logs the user out, closes the modal, navigates to the login page, and displays a success message. If there is an error (e.g., user not logged in or bad request), it shows an appropriate error message.
  const deleteAccount = async (e: FormEvent<HTMLFormElement>) => {
    e.preventDefault();
    dispatch(setIsLoading(true));
    try {
      const res = await axiosInstance.delete("/api/user/profile");

      if (res.status === 200) {
        enqueueSnackbar(l(dictionary, "account_delete_success"), {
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
          enqueueSnackbar(l(dictionary, "please_login"), {
            variant: "error",
            autoHideDuration: 5000,
          });
        } else if (e?.status === 400) {
          enqueueSnackbar(l(dictionary, e?.response?.data?.type), {
            variant: "error",
            autoHideDuration: 5000,
          });
        }
      } else {
        enqueueSnackbar(l(dictionary, "delete_error"), {
          variant: "error",
          autoHideDuration: 5000,
        });
      }
    }
    dispatch(setIsLoading(false));
  };

  // setupAuthenticator is an async function that sets up two-factor authentication (2FA) for the user. It sends a request to retrieve a QR code and a formatted key for the user to scan. If successful, it stores the QR code and key for display. In case of errors, it handles unauthorized access by redirecting the user to the login page and displays other error messages accordingly.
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
          danger(l(dictionary, e?.response?.data?.type));
        }
      }
    }
    dispatch(setIsLoading(false));
  };

  // finishTwoFaSetup handles the submission of the 2FA verification code entered by the user. It sends the code to verify the 2FA setup. If the code is valid, it displays a success message, resets the QR code and key, and closes the 2FA setup modal. If there's an error, it shows an error message based on the response.
  const finishTwoFaSetup = async (e: FormEvent<HTMLFormElement>) => {
    e.preventDefault();
    try {
      const formData = new FormData(e.currentTarget);
      const { code } = Object.fromEntries(formData.entries()) as Record<
        string,
        string
      >;
      if (code.trim().length === 0) {
        enqueueSnackbar(l(dictionary, "verification_code_required"), {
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
        enqueueSnackbar(l(dictionary, "2fa_setup_success"), {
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
        danger(l(dictionary, e?.response?.data?.type));
      }
    }
    dispatch(setIsLoading(false));
  };

  // disableTwoFa handles the submission of the password to disable 2FA. It verifies that the password is entered, sends a request to disable 2FA, and if successful, it updates the user profile and shows a success message. If there’s an error, it displays an error message.
  const disableTwoFa = async (e: FormEvent<HTMLFormElement>) => {
    e.preventDefault();
    try {
      const formData = new FormData(e.currentTarget);
      const { twoFaPassword } = Object.fromEntries(
        formData.entries(),
      ) as Record<string, string>;
      if (twoFaPassword.trim().length === 0) {
        enqueueSnackbar(l(dictionary, "verification_code_required"), {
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
        enqueueSnackbar(l(dictionary, "2fa_disabled_success"), {
          variant: "success",
          autoHideDuration: 5000,
        });
        twoFactorModalRef?.current?.close();
      }
    } catch (e) {
      if (axios.isAxiosError(e)) {
        danger(l(dictionary, e?.response?.data?.type));
      }
    }
    dispatch(setIsLoading(false));
  };

  // linkAccount is used to either link or unlink a user's external account (Google, Facebook, Microsoft).
  // If the account is not linked, it opens a popup for the user to link it and listens for a message to confirm success.
  // If the account is already linked, it sends a delete request to unlink the account, then fetches the updated linked accounts list.
  const linkAccount = async (provider: "Google" | "Facebook" | "Microsoft") => {
    if (!linkedAccounts.find((acc) => acc.provider === provider)) {
      const popup = window.open(
        `https://localhost:7204/api/external-login/link-account/${provider}`,
        "_blank",
        "width=600,height=600",
      );

      const messageListener = async (event: MessageEvent) => {
        if (event.origin !== "https://localhost:7204") return;

        const { type } = event.data as {
          type?: string;
        };

        if (type !== "external_linked_success") {
          enqueueSnackbar(
            l(dictionary, `${provider}_linked`) || l(dictionary, "error"),
            {
              variant: "error",
              autoHideDuration: 5000,
            },
          );
        } else {
          enqueueSnackbar(l(dictionary, "connection_success"), {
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
          const { type } = res.data as {
            type: string;
          };

          if (type !== "external_remove_success") {
            enqueueSnackbar(
              l(dictionary, `${provider}_remove_error`) || "Hiba történt!",
              {
                variant: "error",
                autoHideDuration: 5000,
              },
            );
          } else {
            enqueueSnackbar(l(dictionary, "successful_deletion"), {
              variant: "success",
              autoHideDuration: 5000,
            });
            await fetchLinkedAccounts();
          }
        }
      } catch (e) {
        if (axios.isAxiosError(e)) {
          enqueueSnackbar(
            l(dictionary, e?.response?.data?.type) || l(dictionary, "error"),
            {
              variant: "error",
              autoHideDuration: 5000,
            },
          );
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
        {modalTitle === l(dictionary, "change_password") ? (
          <>
            <form className={styles["form"]} style={{width: "90%", margin: "2rem auto"}} onSubmit={changePassword}>
              <div className={styles["form-group"]}>
                <label htmlFor="oldPassword" className={styles["form-label"]}>
                  {l(dictionary, "old_password")}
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
                  {l(dictionary, "new_password")}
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
                  {l(dictionary, "new_password_repeat")}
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
                  {l(dictionary, "cancel")}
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
                  {l(dictionary, "save")}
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
                {l(dictionary, "action_irreversible")}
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
                  {l(dictionary, "cancel")}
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
                  {l(dictionary, "delete")}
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
            ? l(dictionary, "disable_2fa")
            : l(dictionary, "enable_2fa")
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
                  {l(dictionary, "2fa_setup_instruction")}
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
                  {l(dictionary, "next")}
                </Button>
              </>
            ) : (
              <>
                <form className={styles["form"]} onSubmit={finishTwoFaSetup}>
                  <div className={styles["form-group"]}>
                    <label htmlFor={"code"} className={styles["form-label"]}>
                      {l(dictionary, "enter_app_code")}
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
                      {l(dictionary, "finalize")}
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
                    {l(dictionary, "2fa_disable_password")}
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
                    {l(dictionary, "confirm")}
                  </Button>
                </div>
              </form>
            </>
          )}
        </div>
      </Modal>

      <Title styles={{ fontSize: "1.8rem" }}>
        {l(dictionary, "my_account")}
      </Title>
      <Title styles={{ fontSize: "1rem", fontWeight: "400", margin: "0" }}>
        {l(dictionary, "greeting")} {user?.userName} (
        {role === "Client"
          ? l(dictionary, "customer")
          : role === "Organizer"
            ? l(dictionary, "organizer")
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
          {l(dictionary, "change_profile_picture")}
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
              {l(dictionary, "name")}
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
              {l(dictionary, "email")}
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
              {l(dictionary, "phone")}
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
                  {l(dictionary, "birth_date")}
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
                  {l(dictionary, "gender")}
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
                      value: l(dictionary, "male"),
                    },
                    {
                      id: "female",
                      value: l(dictionary, "female"),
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
              {console.log(detailedUserData)}
              <div className={styles["form-group"]}>
                <label htmlFor="description" className={styles["form-label"]}>
                  {l(dictionary, "description").replace(":", "")}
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
                  {l(dictionary, "headquarters")}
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
                  {l(dictionary, "event_types")}
                </label>
                <div className={styles["event-type"]}>
                  <div className={styles["event-type-input"]}>
                    {eventTypes && showEventTypesSelect ? (
                      <Select
                        onChange={(e) => {
                          if (e) setNewEventType(e.target.value);
                        }}
                        placeholder={l(dictionary, "please_select")}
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
                        placeholder={l(dictionary, "enter_event_type")}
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
                          eventTypes: l(dictionary, "event_type_min_length"),
                        }));
                        return;
                      } else if (
                        !!newEventType &&
                        !isNaN(parseFloat(newEventType))
                      ) {
                        setBasicDataErrors((prevErrors) => ({
                          ...prevErrors,
                          eventTypes: l(dictionary, "event_type_not_numbers"),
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
            {l(dictionary, "update")}
          </Button>
        </form>

        <div className={styles["secure"]}>
          <div className={styles["section-title"]}>
            <h2 className={styles["section-title-text"]}>
              {l(dictionary, "security")}
            </h2>
            <div className={styles["line"]}></div>
          </div>
          <div className={styles["secure-group"]}>
            <Button
              buttonEvent={() => {
                setModalTitle(l(dictionary, "change_password"));
                modalRef?.current?.showModal();
              }}
              styles={{
                backgroundColor: "var(--blue)",
                color: "var(--white)",
                padding: "0.5rem 1rem",
              }}
            >
              {l(dictionary, "change_password")}
            </Button>
            {user?.lastPasswordChange && (
              <span>
                {l(dictionary, "last_update")}{" "}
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
                ? l(dictionary, "disable_2fa")
                : l(dictionary, "enable_2fa")}
            </Button>
            <span>{l(dictionary, "authenticator")}</span>
          </div>
          <div className={styles["secure-group"]}>
            <Button
              buttonEvent={() => {
                setModalTitle(l(dictionary, "delete_account_confirm"));
                modalRef?.current?.showModal();
              }}
              styles={{
                backgroundColor: "var(--red)",
                color: "var(--white)",
                padding: "0.5rem 1rem",
              }}
            >
              {l(dictionary, "account_deletion")}
            </Button>
            <span>{l(dictionary, "irreversible")}</span>
          </div>
          <h3>{l(dictionary, "external_accounts")}</h3>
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
                {!linkedAccounts.find((acc) => acc.provider === "Google")
                  ? l(dictionary, "add_google")
                  : l(dictionary, "remove_google")}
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
                {!linkedAccounts.find((acc) => acc.provider === "Facebook")
                  ? l(dictionary, "add_facebook")
                  : l(dictionary, "remove_facebook")}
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
                {!linkedAccounts.find((acc) => acc.provider === "Microsoft")
                  ? l(dictionary, "add_microsoft")
                  : l(dictionary, "remove_microsoft")}
              </p>
            </Button>
          </div>
        </div>

        <form className={styles["form"]} onSubmit={saveBillingData}>
          <div className={styles["section-title"]}>
            <h2 className={styles["section-title-text"]}>
              {l(dictionary, "billing_address")}
            </h2>
            <div className={styles["line"]}></div>
          </div>
          <div className={styles["form-group"]}>
            <label htmlFor="fullName" className={styles["form-label"]}>
              {l(dictionary, "full_name")}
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
              {l(dictionary, "country")}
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
                { id: "Magyarország", value: l(dictionary, "hungary") },
                { id: "Németország", value: l(dictionary, "germany") },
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
                {l(dictionary, "zip")}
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
                {l(dictionary, "city")}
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
              {l(dictionary, "street_number")}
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
            {l(dictionary, "save")}
          </Button>
        </form>

        {user?.role === "Client" && (
          <div className={styles["discounts"]}>
            <div className={styles["section-title"]}>
              <h2 className={styles["section-title-text"]}>
                {l(dictionary, "discounts")}
              </h2>
              <div className={styles["line"]}></div>
            </div>
            {!detailedUserData?.coupons?.length ? (
              <span className={styles["no-coupon"]}>
                {l(dictionary, "no_discounts")}
              </span>
            ) : (
              <div className={styles["coupon-list"]}>
                {detailedUserData?.coupons?.map((coupon) => (
                  <div className={styles["coupon-item"]} key={coupon.name}>
                    <ServiceCard
                      status={"New"}
                      title={coupon.name}
                      value={
                        coupon.value
                          ? `${coupon.value} Ft`
                          : l(dictionary, "coupon")
                      }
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
            <h2 className={styles["section-title-text"]}>
              {l(dictionary, "other_info_section")}
            </h2>
            <div className={styles["line"]}></div>
          </div>
          <div className={styles["items"]}>
            <div className={styles["item"]}>
              <span className={styles["name"]}>
                {l(dictionary, "registered_since")}{" "}
              </span>
              <span className={styles["value"]}>
                {otherInfos?.registrated
                  ? new Date(otherInfos.registrated)?.toLocaleDateString()
                  : "-"}
              </span>
            </div>
            <div className={styles["item"]}>
              <span className={styles["name"]}>
                {l(dictionary, "total_spending")}{" "}
              </span>
              <span className={styles["value"]}>
                {otherInfos?.allSpends ? otherInfos?.allSpends + " Ft" : "-"}
              </span>
            </div>
            <div className={styles["item"]}>
              <span className={styles["name"]}>
                {l(dictionary, "total_events")}{" "}
              </span>
              <span className={styles["value"]}>
                {otherInfos?.allEvents
                  ? otherInfos?.allEvents + " " + l(dictionary, "count")
                  : "-"}
              </span>
            </div>
            <div className={styles["item"]}>
              <span className={styles["name"]}>
                {l(dictionary, "organized_events")}{" "}
              </span>
              <span className={styles["value"]}>
                {otherInfos?.eventTypes
                  ? otherInfos?.eventTypes.map((type) => type?.name).join(", ")
                  : "-"}
              </span>
            </div>
            <div className={styles["item"]}>
              <span className={styles["name"]}>
                {l(dictionary, "number_of_ratings")}{" "}
              </span>
              <span className={styles["value"]}>
                {otherInfos?.reviewsCount
                  ? otherInfos?.reviewsCount + " " + l(dictionary, "count")
                  : "-"}
              </span>
            </div>
            <div className={styles["item"]}>
              <span className={styles["name"]}>
                {l(dictionary, "message_count")}{" "}
              </span>
              <span className={styles["value"]}>
                {otherInfos?.chatsCount
                  ? otherInfos?.chatsCount + " " + l(dictionary, "count")
                  : "-"}
              </span>
            </div>
            <div className={styles["item"]}>
              <span className={styles["name"]}>
                {user?.role === "Client" ? (
                  <>{l(dictionary, "favorite_service")} </>
                ) : (
                  <>{l(dictionary, "most_popular_service")} </>
                )}
              </span>
              <span className={styles["value"]}>
                {otherInfos?.favouriteService
                  ? otherInfos?.favouriteService
                  : "-"}
              </span>
            </div>
            <div className={styles["item"]}>
              <span className={styles["name"]}>
                {l(dictionary, "most_expensive_event")}{" "}
              </span>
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
