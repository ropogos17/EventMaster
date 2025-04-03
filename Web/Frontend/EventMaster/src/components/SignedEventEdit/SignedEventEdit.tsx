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
import { setIsLoading } from "../../../store/user/slice.ts";
import { l } from "../../utils/translate.ts";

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
  const { user, chats, dictionary } = useAppSelector((state) => state.user);
  const dispatch = useAppDispatch();
  const invoiceRef = useRef<HTMLInputElement>(null);
  const navigate = useNavigate();
  const payModalRef = useRef<HTMLDialogElement | null>(null);
  const [currentEvent, setCurrentEvent] = useState<SignedEvent | null>(null);
  const isEventInProgress =
    new Date(currentEvent?.topData?.date || currentEvent?.date || "") >
    new Date();

  // Sets the current event in the state whenever the event prop changes.
  useEffect(() => {
    if (event) {
      setCurrentEvent(event);
    }
  }, [event]);

  // Displays a success message in the form of a toast notification with a checkmark icon.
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

  // Displays an error message in the form of a toast notification with a rotated plus icon.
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

  // Handles saving the new location and appointment date for an event, ensuring the date is not in the past before making the request.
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
        danger(l(dictionary, "past_date_error"));
        return;
      }

      dispatch(setIsLoading(true));

      const res = await axiosInstance.put(
        `/api/organizer/events/${currentEvent?.id}/date-and-location`,
        {
          newLocationId: location,
          newDate: combinedDate,
        },
      );

      if (res.status === 200) {
        dispatch(fetchEvents({ role: user?.role || "" }));
        enqueueSnackbar(l(dictionary, "save_success"), {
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
          danger(l(dictionary, e?.response?.data?.type));
        }
      }
    }
    dispatch(setIsLoading(false));
  };

  // Handles the payment for an event, updating the event status and closing the relevant modals, with error handling for authentication and other issues.
  const payEvent = async () => {
    dispatch(setIsLoading(true));
    try {
      const res = await axiosInstance.put(
        `/api/organizer/events/${currentEvent?.id}/pay`,
        {},
      );
      if (res.status === 200) {
        success(l(dictionary, "event_paid_success"));
        dispatch(fetchEvents({ role: user?.role || "" }));
        if (setChosenSignedEvent) setChosenSignedEvent(res?.data?.event);
        payModalRef?.current?.close();
        modalRef?.current?.close();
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

  // Handles file upload for an invoice PDF, with error handling for authentication issues and successful invoice upload notification.
  const handleFileChange = async (e: React.ChangeEvent<HTMLInputElement>) => {
    dispatch(setIsLoading(true));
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
            },
          },
        );
        dispatch(fetchEvents({ role: user?.role || "" }));
        enqueueSnackbar(l(dictionary, "invoice_success"), {
          variant: "success",
          autoHideDuration: 5000,
        });
        modalRef?.current?.close();
      } catch (e) {
        if (axios.isAxiosError(e)) {
          if (e.status === 401) {
            navigate("/auth/login");
            dispatch({ type: "LOGOUT" });
          } else {
            danger(l(dictionary, e?.response?.data?.type));
          }
        } else {
          danger(l(dictionary, "other_error"));
        }
      }
    }
    dispatch(setIsLoading(false));
  };

  // Fetches and opens a PDF invoice in a new browser tab, with error handling for authentication issues.
  const getInvoicePdf = async (pdfApi: string) => {
    dispatch(setIsLoading(true));
    try {
      const res = await axiosInstance.get(pdfApi, {
        responseType: "blob",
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
    dispatch(setIsLoading(false));
  };

  return (
    <form onSubmit={saveLocationAndAppointment} className={styles["container"]}>
      <Modal
        modalRef={payModalRef}
        title={l(dictionary, "are_you_sure")}
        maxWidth={400}
        type={"bookedEvent"}
      >
        <div className={styles["modal-container"]}>
          <h2 className={styles["account-delete-danger"]}>
            {l(dictionary, "action_irreversible")}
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
              {l(dictionary, "cancel")}
            </Button>
            <Button
              buttonEvent={async () => await payEvent()}
              styles={{
                backgroundColor: "var(--bright-green)",
                color: "var(--white)",
                padding: "0.5rem",
              }}
            >
              {l(dictionary, "confirm_payment")}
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
          {currentEvent?.hadUploadedInvoiceUrlAction?.includes("download")
            ? l(dictionary, "view_invoice")
            : l(dictionary, "submit_invoice")}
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
                newPartnerId: !found ? event?.client?.id : null,
                newPartnerUsername:
                  found?.partner?.userName || event?.client?.userName,
              },
            });
          }}
          styles={{
            backgroundColor: "var(--bright-green)",
            color: "var(--white)",
            padding: "0.5rem 2rem",
          }}
        >
          {l(dictionary, "chat")}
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
          {l(dictionary, "save")}
        </Button>
      </div>
    </form>
  );
};

export default SignedEventEdit;
