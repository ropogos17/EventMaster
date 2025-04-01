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
  const { user, chats } = useAppSelector((state) => state.user);
  const dispatch = useAppDispatch();
  const navigate = useNavigate();
  const isEventInProgress =
    new Date(event?.topData?.date || event?.date || "") > new Date();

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

  const getPdf = async () => {
    try {
      if (!user?.billing?.address) {
        danger("Számlázási cím nélkül nem tekinthető meg a számla!");
        return;
      }
      dispatch(setIsLoading(true));
      const res = await axiosInstance.get(
        `/api/client/events/${event?.id}/generate-pdf`,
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
          <span className={styles["label"]}>Rendezvény típusa: </span>{" "}
          {event?.eventType || event?.topData?.name || ""}
        </div>
        <div className={styles["item"]}>
          <span className={styles["label"]}>Esemény dátuma: </span>
          {new Date(
            event?.topData?.date || event?.date || "",
          ).toLocaleDateString()}{" "}
          {`(${Math.ceil((new Date(event?.date || event?.topData?.date || "").getTime() - new Date().getTime()) / (1000 * 3600 * 24))} nap)`}
        </div>
        <div className={styles["item"]}>
          <span className={styles["label"]}>Szervező: </span>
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
          <span className={styles["label"]}>Megbeszélt ár: </span>
          {event?.topData?.allPrice || event?.allPrice || 0} Ft
        </div>
        <div className={styles["item"]}>
          <span className={styles["label"]}>Fizetve: </span>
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
          <span className={styles["label"]}>Leírás: </span>
          {event?.description || ""}
        </div>
      </div>
      <div className={styles["section"]}>
        <h2 className={styles["title"]}>Helyszín</h2>
        <div className={styles["item"]}>
          <span className={styles["label"]}>Név: </span>
          {event?.location.name || ""}
        </div>
        <div className={styles["item"]}>
          <span className={styles["label"]}>Cím: </span>
          {event?.location.address || ""}
        </div>
        <div className={styles["item"]}>
          <span className={styles["label"]}>Férőhely: </span>
          {event?.location.capacity || 0} fő
        </div>
      </div>
      <div className={styles["section"]}>
        <SignedEventServiceList currentEvent={event} type={"NoEdit"} />
      </div>
      {user?.role === "Client" && event?.topData?.isPaid && (
        <div className={styles["section"]}>
          <h2 className={styles["title"]}>Számla</h2>
          <Button
            buttonEvent={async () => await getPdf()}
            styles={{
              backgroundColor: "var(--blue)",
              color: "var(--white)",
              padding: "0.5rem 1.5rem",
              margin: "0.3rem 0 0 0",
            }}
          >
            Letöltés
          </Button>
        </div>
      )}
      <div className={styles["section"]}>
        <h2 className={styles["title"]}>Egyéb információk</h2>
        <div className={styles["item"]}>
          <span className={styles["label"]}>Megrendelés dátuma: </span>
          {new Date(
            event?.otherInformation?.createdAt || "",
          ).toLocaleDateString()}
        </div>
        <div className={styles["item"]}>
          <span className={styles["label"]}>Fizetés dátuma: </span>
          {event?.otherInformation?.payDate
            ? new Date(event.otherInformation.payDate).toLocaleDateString()
            : "-"}
        </div>
        <div className={styles["item"]}>
          <span className={styles["label"]}>Fizetés módja: </span>
          átutalás
        </div>
        <div className={styles["item"]}>
          <span className={styles["label"]}>Szervező telefonszáma: </span>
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
          Bezárás
        </Button>
      </div>
    </div>
  );
};

export default SignedEventInfo;
