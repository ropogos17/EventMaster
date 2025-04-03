import React, { SetStateAction } from "react";
import { PendingEvent, SignedEvent } from "../../../store/events/slice.ts";
import styles from "./SignedEventInfo.module.css";
import Button from "../Button/Button.tsx";
import { useNavigate } from "react-router-dom";
import { useAppDispatch, useAppSelector } from "../../../store/hooks.ts";
import { FontAwesomeIcon } from "@fortawesome/react-fontawesome";
import {
  faPlus,
  faSquareCheck,
  faSquareXmark,
} from "@fortawesome/free-solid-svg-icons";
import SignedEventServiceList from "../SignedEventServiceList/SignedEventServiceList.tsx";
import ProgressBar from "../ProgessBar/ProgressBar.tsx";
import axios from "axios";
import { axiosInstance } from "../../utils/axiosInstance.ts";
import toast, { Toaster } from "react-hot-toast";
import { setIsLoading } from "../../../store/user/slice.ts";
import { l } from "../../utils/translate.ts";

type SignedEventInfoProps = {
  event?: SignedEvent | null;
  modalRef: React.RefObject<HTMLDialogElement>;
  setChosenSignedEvent?: React.Dispatch<SetStateAction<SignedEvent | null>>;
  setChosenPendingEvent?: React.Dispatch<SetStateAction<PendingEvent | null>>;
};

const SignedEventInfo: React.FC<SignedEventInfoProps> = ({
  event,
  modalRef,
  setChosenSignedEvent,
  setChosenPendingEvent,
}) => {
  const { user, chats, dictionary, lang } = useAppSelector(
    (state) => state.user,
  );
  const dispatch = useAppDispatch();
  const navigate = useNavigate();
  const isEventInProgress =
    new Date(event?.topData?.date || event?.date || "") > new Date();

  // Displays an error toast message with a custom icon, background color, and duration.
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

  // Generates and opens a PDF for the event if the user has a billing address; shows an error if the billing address is missing.
  const getPdf = async () => {
    try {
      if (!user?.billing?.address) {
        danger(l(dictionary, "billing_address_required"));
        return;
      }
      dispatch(setIsLoading(true));
      const res = await axiosInstance.get(
        `/api/client/events/${event?.id}/generate-pdf/${lang}`,
        {
          responseType: "blob",
        },
      );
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
    <div className={styles["container"]}>
      <Toaster position={"bottom-center"} />
      <div className={styles["section"]}>
        <div className={styles["item"]}>
          <span className={styles["label"]}>
            {l(dictionary, "event_type_colon")}{" "}
          </span>{" "}
          {event?.eventType || event?.topData?.name || ""}
        </div>
        <div className={styles["item"]}>
          <span className={styles["label"]}>
            {l(dictionary, "event_date_colon")}{" "}
          </span>
          {new Date(
            event?.topData?.date || event?.date || "",
          ).toLocaleDateString()}{" "}
          {`(${Math.ceil((new Date(event?.date || event?.topData?.date || "").getTime() - new Date().getTime()) / (1000 * 3600 * 24))} ${l(dictionary, "day")})`}
        </div>
        <div className={styles["item"]}>
          <span className={styles["label"]}>
            {l(dictionary, "organizer_colon")}{" "}
          </span>
          <Button
            buttonEvent={() => navigate("/organizers")}
            styles={{
              backgroundColor: "var(--dark-blue)",
              color: "var(--white)",
              padding: "0.2rem 0.2rem",
            }}
          >
            {event?.topData?.organizer?.userName || user?.userName || ""}
          </Button>
        </div>
        <div className={styles["item"]}>
          <span className={styles["label"]}>
            {l(dictionary, "agreed_price")}{" "}
          </span>
          {event?.topData?.allPrice || event?.allPrice || 0} Ft
        </div>
        <div className={styles["item"]}>
          <span className={styles["label"]}>
            {l(dictionary, "paid_amount")}{" "}
          </span>
          <FontAwesomeIcon
            icon={
              event?.topData?.isPaid || event?.isPaid
                ? faSquareCheck
                : faSquareXmark
            }
            className={styles["icon"]}
            style={{
              color:
                event?.topData?.isPaid || event?.isPaid
                  ? "var(--bright-green)"
                  : "var(--red)",
            }}
          />
        </div>
      </div>
      <div className={styles["section"]}>
        <div className={styles["item"]}>
          <span className={styles["label"]}>
            {l(dictionary, "description")}{" "}
          </span>
          {event?.description || ""}
        </div>
      </div>
      <div className={styles["section"]}>
        <h2 className={styles["title"]}>{l(dictionary, "venue")}</h2>
        <div className={styles["item"]}>
          <span className={styles["label"]}>
            {l(dictionary, "name_colon")}{" "}
          </span>
          {event?.location.name || ""}
        </div>
        <div className={styles["item"]}>
          <span className={styles["label"]}>{l(dictionary, "address")} </span>
          {event?.location.address || ""}
        </div>
        <div className={styles["item"]}>
          <span className={styles["label"]}>{l(dictionary, "capacity")} </span>
          {event?.location.capacity || 0} {l(dictionary, "number_of_people")}
        </div>
      </div>
      <div className={styles["section"]}>
        <SignedEventServiceList currentEvent={event} type={"NoEdit"} />
      </div>
      {user?.role === "Client" && event?.topData?.isPaid && (
        <div className={styles["section"]}>
          <h2 className={styles["title"]}>{l(dictionary, "invoice")}</h2>
          <Button
            buttonEvent={async () => await getPdf()}
            styles={{
              backgroundColor: "var(--blue)",
              color: "var(--white)",
              padding: "0.5rem 1.5rem",
              margin: "0.3rem 0 0 0",
            }}
          >
            {l(dictionary, "download")}
          </Button>
        </div>
      )}
      <div className={styles["section"]}>
        <h2 className={styles["title"]}>{l(dictionary, "other_info")}</h2>
        <div className={styles["item"]}>
          <span className={styles["label"]}>
            {l(dictionary, "order_date")}{" "}
          </span>
          {new Date(
            event?.otherInformation?.createdAt || "",
          ).toLocaleDateString()}
        </div>
        <div className={styles["item"]}>
          <span className={styles["label"]}>
            {l(dictionary, "payment_date")}{" "}
          </span>
          {event?.otherInformation?.payDate
            ? new Date(event.otherInformation.payDate).toLocaleDateString()
            : "-"}
        </div>
        <div className={styles["item"]}>
          <span className={styles["label"]}>
            {l(dictionary, "payment_method")}{" "}
          </span>
          {l(dictionary, "bank_transfer")}
        </div>
        <div className={styles["item"]}>
          <span className={styles["label"]}>
            {l(dictionary, "organizer_phone")}{" "}
          </span>
          {event?.otherInformation?.organizerPhoneNumber ||
            user?.phoneNumber ||
            "-"}
        </div>
      </div>
      <div className={`${styles["section"]} ${styles["progress-bar"]}`}>
        <ProgressBar
          isEventInProgress={isEventInProgress}
          value={Math.round(
            ((event?.eventServices ?? [])
              .filter((s) => s?.eventState?.name === 2)
              .reduce((sum, s) => sum + (s.price || 0), 0) /
              ((event?.eventServices ?? []).reduce(
                (sum, s) => sum + (s.price || 0),
                0,
              ) || 1)) *
              100,
          )}
        />
      </div>
      <div className={`${styles["item"]} ${styles["buttons"]}`}>
        <Button
          buttonEvent={() => {
            let found = null;
            if (user?.role === "Organizer") {
              found = chats
                ?.filter((chat) => !!chat.partner)
                ?.find(
                  (chat) => chat.partner.userName === event?.client.userName,
                );
            } else if (user?.role === "Client") {
              found = chats
                ?.filter((chat) => !!chat.partner)
                ?.find(
                  (chat) =>
                    chat.partner.organizerId === event?.topData?.organizer?.id,
                );
            }
            navigate(`/chat/${found ? found?.id : -1}`, {
              state: {
                newPartnerId: !found
                  ? event?.client?.id ||
                    event?.topData?.organizer?.id.toString()
                  : null,
                newPartnerUsername:
                  found?.partner?.userName ||
                  event?.client?.userName ||
                  event?.topData?.organizer?.userName,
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
          buttonEvent={() => {
            if (setChosenSignedEvent) setChosenSignedEvent(null);
            if (setChosenPendingEvent) setChosenPendingEvent(null);
            modalRef?.current?.close();
          }}
          styles={{
            backgroundColor: "var(--blue)",
            color: "var(--white)",
            padding: "0.5rem 2rem",
          }}
        >
          {l(dictionary, "close")}
        </Button>
      </div>
    </div>
  );
};

export default SignedEventInfo;
