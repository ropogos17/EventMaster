import React, { FormEvent, SetStateAction, useRef } from "react";
import {
  fetchEvents,
  PendingEvent,
  SignedEvent,
} from "../../../store/events/slice.ts";
import styles from "./PendingClientEvent.module.css";
import Button from "../Button/Button.tsx";
import PendingEventServiceList from "../PendingEventServiceList/PendingEventServiceList.tsx";
import Modal from "../Modal/Modal.tsx";
import { axiosInstance } from "../../utils/axiosInstance.ts";
import { useAppDispatch, useAppSelector } from "../../../store/hooks.ts";
import { enqueueSnackbar } from "notistack";
import axios from "axios";
import { fetchDetailedUserData } from "../../../store/user/slice.ts";
import { Link } from "react-router-dom";

type PendingClientEventProps = {
  event: PendingEvent;
  modalRef: React.RefObject<HTMLDialogElement>;
  setChosenSignedEvent?: React.Dispatch<SetStateAction<SignedEvent | null>>;
  setChosenPendingEvent?: React.Dispatch<SetStateAction<PendingEvent | null>>;
};

const PendingClientEvent: React.FC<PendingClientEventProps> = ({
  event,
  modalRef,
  setChosenPendingEvent,
  setChosenSignedEvent,
}) => {
  const { accessToken } = useAppSelector((state) => state.user);
  const deleteModalRef = useRef<HTMLDialogElement | null>(null);
  const dispatch = useAppDispatch();

  const deleteEvent = async (e: FormEvent<HTMLFormElement>) => {
    e.preventDefault();
    try {
      const res = await axiosInstance.delete(`api/client/event/${event.id}`, {
        headers: {
          Authorization: `Bearer ${accessToken}`,
        },
      });
      if (res.status === 200) {
        enqueueSnackbar("Esemény törlése sikeres!", {
          variant: "success",
          autoHideDuration: 5000,
        });
        if (accessToken) {
          dispatch(fetchEvents({ accessToken, role: "Client" }));
          dispatch(fetchDetailedUserData({ accessToken, role: "Client" }));
        }
      }
    } catch (e) {
      if (axios.isAxiosError(e)) {
        if (e?.status === 401 || e?.status === 404) {
          enqueueSnackbar("Kérem jelentkezzen be!", {
            variant: "error",
            autoHideDuration: 5000,
          });
          return;
        } else if (e?.status === 400 || e?.status === 422) {
          enqueueSnackbar(e?.response?.data?.message, {
            variant: "error",
            autoHideDuration: 5000,
          });
          return;
        }
      } else {
        enqueueSnackbar("Hiba történt a törlés során!", {
          variant: "error",
          autoHideDuration: 5000,
        });
      }
    }
    deleteModalRef.current?.close();
    modalRef.current?.close();
  };

  return (
    <>
      <Modal
        modalRef={deleteModalRef}
        title={"Biztos benne?"}
        maxWidth={400}
        type={"bookedEvent"}
      >
        <form onSubmit={deleteEvent} className={styles["modal-container"]}>
          <h2 className={styles["account-delete-danger"]}>
            A művelet nem visszavonható!
          </h2>
          <div className={styles["modal-buttons"]}>
            <Button
              buttonEvent={() => {
                deleteModalRef?.current?.close();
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
      </Modal>

      <div className={styles["container"]}>
        <div className={styles["item"]}>
          <span>
            <b>Rendezvény típusa:</b> {event.eventType}
          </span>
        </div>
        <div className={styles["offer-button"]}>
          <Link to={`/offers/${event.id}`}>
            <Button
              buttonEvent={() => {}}
              styles={{
                backgroundColor: "var(--grey)",
                color: "var(--white)",
                padding: "0.5rem 0.8rem",
              }}
            >
              Árajánlatok megtekintése
            </Button>
          </Link>
        </div>
        <div className={styles["item"]}>
          <h2 className={styles["item-title"]}>Helyszín és időpont</h2>
          <span>
            <b>Esemény dátuma:</b>{" "}
            {new Date(event.placeAndDate.date).toLocaleDateString()}
          </span>
          <span>
            <b>Preferált település:</b> {event.placeAndDate?.preferredCity}
          </span>
          <span>
            <b>Férőhely:</b> {event.placeAndDate?.preferredCapacity} fő
          </span>
        </div>
        <div className={styles["item"]}>
          <PendingEventServiceList event={event} type={"Client"} />
        </div>
        <div className={`${styles["item"]} ${styles["buttons"]}`}>
          <Button
            buttonEvent={() => deleteModalRef.current?.showModal()}
            styles={{
              backgroundColor: "var(--red)",
              color: "var(--white)",
              padding: "0.5rem 1.2rem",
            }}
          >
            Törlés
          </Button>
          <Button
            buttonEvent={() => {
              modalRef?.current?.close();
              if (setChosenPendingEvent) setChosenPendingEvent(null);
              if (setChosenSignedEvent) setChosenSignedEvent(null);
            }}
            styles={{
              backgroundColor: "var(--dark-green)",
              color: "var(--white)",
              padding: "0.5rem 1.2rem",
            }}
          >
            Bezárás
          </Button>
        </div>
      </div>
    </>
  );
};

export default PendingClientEvent;
