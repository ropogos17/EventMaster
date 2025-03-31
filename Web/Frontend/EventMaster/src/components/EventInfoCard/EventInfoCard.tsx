import React, { SetStateAction, useRef } from "react";
import { fetchEvents, SignedEvent } from "../../../store/events/slice.ts";
import styles from "./EventInfoCard.module.css";
import Title from "../Title/Title.tsx";
import ProgressBar from "../ProgessBar/ProgressBar.tsx";
import { useAppDispatch, useAppSelector } from "../../../store/hooks.ts";
import Button from "../Button/Button.tsx";
import { axiosInstance } from "../../utils/axiosInstance.ts";
import axios from "axios";
import { useNavigate } from "react-router-dom";
import { enqueueSnackbar } from "notistack";
import Modal from "../Modal/Modal.tsx";

type EventInfoCardProps = {
  event: SignedEvent;
  setChosenSignedEvent?: React.Dispatch<SetStateAction<SignedEvent | null>>;
  infoModalRef: React.RefObject<HTMLDialogElement>;
  setIsSignedEventEdit?: React.Dispatch<SetStateAction<boolean>>;
};

const EventInfoCard: React.FC<EventInfoCardProps> = ({
  event,
  setChosenSignedEvent,
  infoModalRef,
  setIsSignedEventEdit,
}) => {
  const dispatch = useAppDispatch();
  const navigate = useNavigate();
  const { user, accessToken } = useAppSelector((state) => state.user);
  const modalRef = useRef<HTMLDialogElement | null>(null);

  const isEventInProgress =
    new Date(event?.topData?.date || event?.date || "") > new Date();

  const cancelEvent = async () => {
    try {
      const res = await axiosInstance.put(
        `/api/client/event/${event.id}/cancel`,
        {},
        {
          headers: {
            Authorization: `Bearer ${accessToken}`,
          },
        },
      );
      if (res.status === 200) {
        enqueueSnackbar(
          "Lemondási kérelem elküldve! Kérem várja meg a szervező válaszát!",
          {
            variant: "info",
            autoHideDuration: 5000,
          },
        );
        if (accessToken)
          dispatch(fetchEvents({ accessToken, role: user?.role || "" }));
        modalRef?.current?.close();
      }
    } catch (e) {
      if (axios.isAxiosError(e)) {
        if (e.status === 401) {
          navigate("/auth/login");
          dispatch({ type: "LOGOUT" });
        } else {
          enqueueSnackbar(e?.response?.data?.message, {
            variant: "error",
            autoHideDuration: 5000,
          });
        }
      }
    }
  };

  const cancelDecision = async (decision: "Accept" | "Decline") => {
    try {
      let res;
      if (decision === "Decline") {
        res = await axiosInstance.put(
          `/api/organizer/events/${event.id}/cancel-decline`,
          {},
          {
            headers: {
              Authorization: `Bearer ${accessToken}`,
            },
          },
        );
      } else {
        res = await axiosInstance.put(
          `/api/organizer/events/${event.id}/cancel-accept`,
          {},
          {
            headers: {
              Authorization: `Bearer ${accessToken}`,
            },
          },
        );
      }
      if (res.status === 200) {
        enqueueSnackbar(
          `${decision === "Accept" ? "Lemondási kérelem sikeresen elfogadva!" : "Lemondási kérelem sikeresen elutasítva"}`,
          {
            variant: "success",
            autoHideDuration: 5000,
          },
        );
        if (accessToken)
          dispatch(fetchEvents({ accessToken, role: user?.role || "" }));
        modalRef?.current?.close();
      }
    } catch (e) {
      if (axios.isAxiosError(e)) {
        if (e.status === 401) {
          navigate("/auth/login");
          dispatch({ type: "LOGOUT" });
        } else {
          enqueueSnackbar(e?.response?.data?.message, {
            variant: "error",
            autoHideDuration: 5000,
          });
        }
      }
    }
  };

  return (
    <>
      <Modal
        modalRef={modalRef}
        title={"Elfogadja a lemondást?"}
        type={"bookedEvent"}
        maxWidth={400}
      >
        <div className={styles["modal-container"]}>
          <div className={styles["modal-buttons"]}>
            <Button
              buttonEvent={async () => {
                await cancelDecision("Decline");
              }}
              type={"button"}
              styles={{
                backgroundColor: "var(--red)",
                color: "var(--white)",
                padding: "0.5rem",
              }}
            >
              Elutasít
            </Button>
            <Button
              buttonEvent={async () => {
                await cancelDecision("Accept");
              }}
              styles={{
                backgroundColor: "var(--bright-green)",
                color: "var(--white)",
                padding: "0.5rem",
              }}
            >
              Elfogad
            </Button>
          </div>
        </div>
      </Modal>
      <div
        className={`${styles["event-info-card"]} ${styles[`${isEventInProgress && !event?.requestedCancel ? "in-progress" : isEventInProgress && event?.requestedCancel ? "pending-canceled" : "done"}`]}`}
      >
        <div className={styles["container"]}>
          <Title styles={{ fontWeight: "normal" }}>{event.name}</Title>
          <div className={styles["infos"]}>
            {user?.role === "Organizer" && (
              <p>
                <span className={styles["label"]}>Rendezvény típusa: </span>
                {event?.eventType}
              </p>
            )}
            <p>
              <span className={styles["label"]}>Esemény dátuma: </span>
              {new Date(
                event?.topData?.date || event?.date || "",
              ).toLocaleDateString()}
            </p>
            {user?.role === "Client" && (
              <>
                <p>
                  <span className={styles["label"]}>Szervező: </span>
                  {event?.topData?.organizer?.userName}
                </p>
                {event?.requestedCancel && (
                  <p className={styles["label-danger"]}>
                    Az esemény lemondásához a szervező jóváhagyása is szükséges!
                  </p>
                )}
              </>
            )}
          </div>
          <div className={styles["progress-bar"]}>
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
          <div className={styles["buttons"]}>
            {user?.role === "Client" ? (
              <>
                {!event?.requestedCancel && !event?.hasReviewed && (
                  <Button
                    buttonEvent={async () => {
                      if (isEventInProgress) {
                        await cancelEvent();
                      } else {
                        navigate(`/review/${event?.id}`);
                      }
                    }}
                    styles={{
                      backgroundColor: `var(${isEventInProgress ? "--red" : "--orange"})`,
                      color: "var(--white)",
                      padding: "0.3rem 0.8rem",
                    }}
                  >
                    {isEventInProgress ? "Lemondás" : "Értékelés"}
                  </Button>
                )}
                <Button
                  buttonEvent={() => {
                    if (setChosenSignedEvent) setChosenSignedEvent(event);
                    if (setIsSignedEventEdit) setIsSignedEventEdit(false);
                    infoModalRef?.current?.showModal();
                  }}
                  styles={{
                    backgroundColor: `var(${isEventInProgress ? "--blue" : "--dark-green"})`,
                    color: "var(--white)",
                    padding: "0.3rem 0.8rem",
                  }}
                >
                  Részletek
                </Button>
              </>
            ) : (
              <>
                <Button
                  buttonEvent={() => {
                    if (setIsSignedEventEdit) setIsSignedEventEdit(false);
                    if (setChosenSignedEvent) setChosenSignedEvent(event);
                    infoModalRef?.current?.showModal();
                  }}
                  styles={{
                    backgroundColor: `var(${isEventInProgress ? "--blue" : "--dark-green"})`,
                    color: "var(--white)",
                    padding: "0.3rem 0.8rem",
                  }}
                >
                  Részletek
                </Button>
                {isEventInProgress && (
                  <Button
                    buttonEvent={() => {
                      if (event.requestedCancel) {
                        modalRef?.current?.showModal();
                      } else {
                        infoModalRef?.current?.showModal();
                        if (event && setChosenSignedEvent)
                          setChosenSignedEvent(event);
                        if (setIsSignedEventEdit) setIsSignedEventEdit(true);
                      }
                    }}
                    styles={{
                      backgroundColor: `var(${event.requestedCancel ? "--red" : "--bright-green"})`,
                      color: "var(--white)",
                      padding: "0.3rem 0.8rem",
                    }}
                  >
                    {event.requestedCancel ? "Lemondás kezelése" : "Frissítés"}
                  </Button>
                )}
              </>
            )}
          </div>
        </div>
      </div>
    </>
  );
};

export default EventInfoCard;
