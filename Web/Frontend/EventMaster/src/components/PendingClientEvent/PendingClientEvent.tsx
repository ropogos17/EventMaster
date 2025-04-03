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
import {
  fetchDetailedUserData,
  setIsLoading,
} from "../../../store/user/slice.ts";
import { Link } from "react-router-dom";
import { l } from "../../utils/translate.ts";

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
  const { dictionary } = useAppSelector((state) => state.user);
  const deleteModalRef = useRef<HTMLDialogElement | null>(null);
  const dispatch = useAppDispatch();

  // Handles event deletion, showing success or error messages and updating necessary data upon completion.
  const deleteEvent = async (e: FormEvent<HTMLFormElement>) => {
    e.preventDefault();
    dispatch(setIsLoading(true));
    try {
      const res = await axiosInstance.delete(`api/client/event/${event.id}`);
      if (res.status === 200) {
        enqueueSnackbar(l(dictionary, "event_delete_success"), {
          variant: "success",
          autoHideDuration: 5000,
        });
        dispatch(fetchEvents({ role: "Client" }));
        dispatch(fetchDetailedUserData({ role: "Client" }));
        dispatch(setIsLoading(false));
      }
    } catch (e) {
      if (axios.isAxiosError(e)) {
        if (e?.status === 401 || e?.status === 404) {
          enqueueSnackbar(l(dictionary, "please_login"), {
            variant: "error",
            autoHideDuration: 5000,
          });
        } else if (e?.status === 400 || e?.status === 422) {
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
      dispatch(setIsLoading(false));
    }
    deleteModalRef.current?.close();
    modalRef.current?.close();
  };

  return (
    <>
      <Modal
        modalRef={deleteModalRef}
        onClose={() => {
          deleteModalRef?.current?.close();
          modalRef?.current?.close();
        }}
        title={l(dictionary, "please_login")}
        maxWidth={400}
        type={"bookedEvent"}
      >
        <form onSubmit={deleteEvent} className={styles["modal-container"]}>
          <h2 className={styles["account-delete-danger"]}>
            {l(dictionary, "action_irreversible")}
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
      </Modal>

      <div className={styles["container"]}>
        <div className={styles["item"]}>
          <span>
            <b>{l(dictionary, "event_type_form")}</b> {event.eventType}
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
              {l(dictionary, "view_quotes")}
            </Button>
          </Link>
        </div>
        <div className={styles["item"]}>
          <h2 className={styles["item-title"]}>
            {l(dictionary, "venue_and_time")}
          </h2>
          <span>
            <b>{l(dictionary, "event_date_colon")}</b>{" "}
            {new Date(event.placeAndDate.date).toLocaleDateString()}
          </span>
          <span>
            <b>{l(dictionary, "preferred_location")}</b>{" "}
            {event.placeAndDate?.preferredCity}
          </span>
          <span>
            <b>{l(dictionary, "capacity")}</b>{" "}
            {event.placeAndDate?.preferredCapacity}{" "}
            {l(dictionary, "number_of_people")}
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
            {l(dictionary, "delete")}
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
            {l(dictionary, "close")}
          </Button>
        </div>
      </div>
    </>
  );
};

export default PendingClientEvent;
