import React, {
  FormEvent,
  SetStateAction,
  useEffect,
  useRef,
  useState,
} from "react";
import { fetchEvents, SignedEvent } from "../../../store/events/slice.ts";
import styles from "./SignedEventEdit.module.css";
import ServiceCard from "../ServiceCard/ServiceCard.tsx";
import Button from "../Button/Button.tsx";
import SignedEventServiceList from "../SignedEventServiceList/SignedEventServiceList.tsx";
import LocationAndAppointment from "../LocationAndAppointment/LocationAndAppointment.tsx";
import { useAppDispatch, useAppSelector } from "../../../store/hooks.ts";
import ProgressBar from "../ProgessBar/ProgressBar.tsx";
import toast, { Toaster } from "react-hot-toast";
import { FontAwesomeIcon } from "@fortawesome/react-fontawesome";
import { faCheck, faPlus } from "@fortawesome/free-solid-svg-icons";
import { axiosInstance } from "../../utils/axiosInstance.ts";
import axios from "axios";
import { useNavigate } from "react-router-dom";
import { enqueueSnackbar } from "notistack";
import Modal from "../Modal/Modal.tsx";
import Input from "../Input/Input.tsx";

type SignedEventEditProps = {
  event?: SignedEvent | null;
  modalRef: React.RefObject<HTMLDialogElement>;
  setChosenSignedEvent?: React.Dispatch<SetStateAction<SignedEvent | null>>;
};

const SignedEventEdit: React.FC<SignedEventEditProps> = ({
  event,
  modalRef,
  setChosenSignedEvent,
}) => {
  const { locations } = useAppSelector((state) => state.events);
  const { user, accessToken, chats } = useAppSelector((state) => state.user);
  const dispatch = useAppDispatch();
  const invoiceRef = useRef<HTMLInputElement>(null);
  const navigate = useNavigate();
  const payModalRef = useRef<HTMLDialogElement | null>(null);
  const [currentEvent, setCurrentEvent] = useState<SignedEvent | null>(null);
  const isEventInProgress =
    new Date(currentEvent?.topData?.date || currentEvent?.date || "") >
    new Date();

  useEffect(() => {
    if (event) {
      setCurrentEvent(event);
    }
  }, [event]);

  const success = (message: string) => {
    toast.error(message, {
      icon: <FontAwesomeIcon icon={faCheck} />,
      style: {
        background: "var(--bright-green)",
        color: "var(--white)",
      },
      duration: 5000,
    });
  };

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

  const saveLocationAndAppointment = async (e: FormEvent<HTMLFormElement>) => {
    e.preventDefault();
    try {
      const formData = new FormData(e.currentTarget);
      const { location, date, time } = Object.fromEntries(
        formData.entries(),
      ) as Record<string, string>;

      const combinedDate = new Date(`${date}T${time}`);
      // Check date
      if (combinedDate < new Date()) {
        danger("Az esemény dátuma nem lehet a múltban!");
        return;
      }

      const res = await axiosInstance.put(
        `/api/organizer/events/${currentEvent?.id}/date-and-location`,
        {
          newLocationId: location,
          newDate: combinedDate,
        },
        {
          headers: {
            Authorization: `Bearer ${accessToken}`,
          },
        },
      );

      if (res.status === 200) {
        if (accessToken)
          dispatch(fetchEvents({ accessToken, role: user?.role || "" }));
        enqueueSnackbar("Sikeres mentés!", {
          variant: "success",
          autoHideDuration: 5000,
        });
        modalRef?.current?.close();
      }
    } catch (e) {
      if (axios.isAxiosError(e)) {
        if (e.status === 401) {
          navigate("/auth/login");
        } else {
          danger(e?.response?.data?.message);
        }
      }
    }
  };

  const payEvent = async () => {
    try {
      const res = await axiosInstance.put(
        `/api/organizer/events/${currentEvent?.id}/pay`,
        {},
        {
          headers: {
            Authorization: `Bearer ${accessToken}`,
          },
        },
      );
      if (res.status === 200) {
        success("Esemény sikeresen kifizetve!");
        if (accessToken)
          dispatch(fetchEvents({ accessToken, role: user?.role || "" }));
        if (setChosenSignedEvent) setChosenSignedEvent(res?.data?.event);
        payModalRef?.current?.close();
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
  };

  const handleFileChange = async (e: React.ChangeEvent<HTMLInputElement>) => {
    const file = e.target.files?.[0];
    if (file) {
      const formData = new FormData();
      formData.append("file", file);

      try {
        await axiosInstance.post(
          `/api/organizer/events/${currentEvent?.id}/upload-invoice-pdf`,
          formData,
          {
            headers: {
              "Content-Type": "multipart/form-data",
              Authorization: `Bearer ${accessToken}`,
            },
          },
        );
        if (accessToken)
          dispatch(fetchEvents({ accessToken, role: user?.role || "" }));
        success("Sikeres számlabeküldés!");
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
    }
  };

  const getInvoicePdf = async (pdfApi: string) => {
    try {
      const res = await axiosInstance.get(pdfApi, {
        responseType: "blob",
        headers: {
          Authorization: `Bearer ${accessToken}`,
        },
      });
      if (res.status === 200) {
        const url = window.URL.createObjectURL(
          new Blob([res.data], { type: "application/pdf" }),
        );
        window.open(url, "_blank");
      }
    } catch (e) {
      if (axios.isAxiosError(e)) {
        if (e.status === 401) {
          navigate("/auth/login");
          dispatch({ type: "LOGOUT" });
        }
      }
    }
  };

  return (
    <form onSubmit={saveLocationAndAppointment} className={styles["container"]}>
      <Modal
        modalRef={payModalRef}
        title={"Biztos benne?"}
        maxWidth={400}
        type={"bookedEvent"}
      >
        <div className={styles["modal-container"]}>
          <h2 className={styles["account-delete-danger"]}>
            A művelet nem visszavonható!
          </h2>
          <div className={styles["modal-buttons"]}>
            <Button
              buttonEvent={() => {
                payModalRef?.current?.close();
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
              buttonEvent={async () => await payEvent()}
              styles={{
                backgroundColor: "var(--bright-green)",
                color: "var(--white)",
                padding: "0.5rem",
              }}
            >
              Fizetés megerősítése
            </Button>
          </div>
        </div>
      </Modal>
      <Toaster position={"bottom-center"} />
      <div className={styles["section"]}>
        <ServiceCard
          serviceStyles={{
            margin: "0",
            cursor: currentEvent?.isPaid ? "auto" : "pointer",
          }}
          status={currentEvent?.isPaid ? "Success" : "Failed"}
          paidEvent={() => {
            if (!currentEvent?.isPaid) {
              payModalRef.current?.showModal();
            }
          }}
        />
      </div>
      <div className={styles["section"]}>
        <div className="d-none">
          <Input
            type={"file"}
            id={"invoice"}
            name={"invoice"}
            ref={invoiceRef}
            onChange={async (e) => {
              if (e) await handleFileChange(e);
            }}
          />
        </div>
        <Button
          type={"button"}
          buttonEvent={async () => {
            if (
              currentEvent?.hadUploadedInvoiceUrlAction?.includes("download")
            ) {
              await getInvoicePdf(currentEvent?.hadUploadedInvoiceUrlAction);
            } else {
              invoiceRef?.current?.click();
            }
          }}
          styles={{
            backgroundColor: "var(--blue)",
            color: "var(--white)",
            padding: "0.5rem 1.5rem",
            margin: "0.3rem 0 0 0",
          }}
        >
          Számla{" "}
          {currentEvent?.hadUploadedInvoiceUrlAction?.includes("download")
            ? "megtekintése"
            : "beküldése"}
        </Button>
      </div>
      <div className={styles["section"]}>
        <SignedEventServiceList
          currentEvent={currentEvent}
          type={"Edit"}
          setCurrentEvent={setCurrentEvent}
        />
      </div>
      <div className={styles["section"]}>
        {!!locations
          ?.find((location) => location.name === currentEvent?.location?.name)
          ?.id.toString() && (
          <LocationAndAppointment
            type={"Signed"}
            defaultValues={{
              locationId:
                locations
                  ?.find(
                    (location) =>
                      location.name === currentEvent?.location?.name,
                  )
                  ?.id.toString() || "",
              date: new Date(currentEvent?.date || ""),
              time: currentEvent?.date
                ? new Date(currentEvent?.date || "")
                    .toTimeString()
                    .split(" ")[0]
                    .slice(0, 5)
                : "",
            }}
          />
        )}
      </div>
      <div className={`${styles["section"]} ${styles["progress-bar"]}`}>
        <ProgressBar
          isEventInProgress={isEventInProgress}
          value={Math.round(
            ((currentEvent?.eventServices ?? currentEvent?.services ?? [])
              .filter((s) => s?.eventState?.name === 2)
              .reduce((sum, s) => sum + (s.price || 0), 0) /
              ((
                currentEvent?.eventServices ??
                currentEvent?.services ??
                []
              ).reduce((sum, s) => sum + (s.price || 0), 0) || 1)) *
              100,
          )}
        />
      </div>
      <div className={`${styles["section"]} ${styles["buttons"]}`}>
        <Button
          type={"button"}
          buttonEvent={() => {
            const found = chats
              ?.filter((chat) => !!chat.partner)
              ?.find(
                (chat) => chat.partner.userName === event?.client.userName,
              );
            navigate(`/chat/${found ? found?.id : -1}`, {
              state: {
                newPartnerId: !found ? user?.id?.toString() : null,
                newPartnerUsername: found?.partner?.userName,
              },
            });
          }}
          styles={{
            backgroundColor: "var(--bright-green)",
            color: "var(--white)",
            padding: "0.5rem 2rem",
          }}
        >
          Chat
        </Button>
        <Button
          type={"submit"}
          buttonEvent={() => {}}
          styles={{
            backgroundColor: "var(--blue)",
            color: "var(--white)",
            padding: "0.5rem 2rem",
          }}
        >
          Mentés
        </Button>
      </div>
    </form>
  );
};

export default SignedEventEdit;
