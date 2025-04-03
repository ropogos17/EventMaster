import styles from "./Dashboard.module.css";
import { useAppDispatch, useAppSelector } from "../../../store/hooks.ts";
import { useEffect, useRef, useState } from "react";
import {
  fetchEvents,
  fetchLocations,
  PendingEvent,
  SignedEvent,
} from "../../../store/events/slice.ts";
import Title from "../Title/Title.tsx";
import { FontAwesomeIcon } from "@fortawesome/react-fontawesome";
import {
  faChevronDown,
  faChevronUp,
  faCircle,
  faPlus,
} from "@fortawesome/free-solid-svg-icons";
import ShortInfoCard from "../ShortInfoCard/ShortInfoCard.tsx";
import EventInfoCard from "../EventInfoCard/EventInfoCard.tsx";
import Modal from "../Modal/Modal.tsx";
import PendingClientEvent from "../PendingClientEvent/PendingClientEvent.tsx";
import SendOfferForm from "../SendOfferForm/SendOfferForm.tsx";
import Button from "../Button/Button.tsx";
import { useNavigate } from "react-router-dom";
import SignedEventInfo from "../SignedEventInfo/SignedEventInfo.tsx";
import SignedEventEdit from "../SignedEventEdit/SignedEventEdit.tsx";
import { l } from "../../utils/translate.ts";

const Dashboard = () => {
  const dispatch = useAppDispatch();
  const navigate = useNavigate();
  const { user, dictionary } = useAppSelector((state) => state.user);
  const { events } = useAppSelector((state) => state.events);
  const [showPendingEvents, setShowPendingEvents] = useState<boolean>(false);
  const [showSignedEvents, setShowSignedEvents] = useState<boolean>(false);
  const [chosenPendingEvent, setChosenPendingEvent] =
    useState<PendingEvent | null>(null);
  const [chosenSignedEvent, setChosenSignedEvent] =
    useState<SignedEvent | null>(null);
  const [isSignedEventEdit, setIsSignedEventEdit] = useState<boolean>(false);
  const modalRef = useRef<HTMLDialogElement | null>(null);

  // Fetches events and locations when the component mounts.
  useEffect(() => {
    dispatch(fetchEvents({ role: user?.role || "" }));
    dispatch(fetchLocations());
  }, []);

  const sortedEvents = [...(events?.signedEvents || [])].sort((a, b) => {
    const currentTimestamp = Date.now();
    const threeDaysAgoTimestamp = currentTimestamp - 3 * 24 * 60 * 60 * 1000;

    const dateA = new Date(a.topData?.date || a.date || "").getTime();
    const dateB = new Date(b.topData?.date || b.date || "").getTime();

    if (!a.hasReviewed && b.hasReviewed) return -1;
    if (a.hasReviewed && !b.hasReviewed) return 1;

    const isARecentPastEvent =
      dateA < currentTimestamp && dateA >= threeDaysAgoTimestamp;
    const isBRecentPastEvent =
      dateB < currentTimestamp && dateB >= threeDaysAgoTimestamp;

    if (isARecentPastEvent && !isBRecentPastEvent) return -1;
    if (!isARecentPastEvent && isBRecentPastEvent) return 1;

    return dateA - dateB;
  });

  return (
    <div className={styles["container"]}>
      <div className={styles["title"]}>
        <Title styles={{ fontSize: "1.8rem" }}>{l(dictionary, "events")}</Title>

        {user?.role === "Client" && (
          <Button
            buttonEvent={() => navigate("/newEvent")}
            styles={{
              backgroundColor: "var(--blue)",
              borderRadius: "50%",
              color: "var(--white)",
              width: "2rem",
              height: "2rem",
            }}
          >
            <FontAwesomeIcon style={{ fontSize: "1.5rem" }} icon={faPlus} />
          </Button>
        )}
      </div>

      <Modal
        modalRef={modalRef}
        title={chosenPendingEvent?.name || chosenSignedEvent?.name || ""}
        type={chosenPendingEvent ? "pendingEvent" : "bookedEvent"}
        onClose={() => {
          setChosenPendingEvent(null);
          setChosenSignedEvent(null);
        }}
      >
        {user?.role === "Client" && !!chosenPendingEvent ? (
          <PendingClientEvent
            event={chosenPendingEvent}
            modalRef={modalRef}
            setChosenPendingEvent={setChosenPendingEvent}
            setChosenSignedEvent={setChosenSignedEvent}
          />
        ) : user?.role === "Organizer" && !!chosenPendingEvent ? (
          <SendOfferForm event={chosenPendingEvent} modalRef={modalRef} />
        ) : chosenSignedEvent && !isSignedEventEdit ? (
          <SignedEventInfo
            event={chosenSignedEvent}
            modalRef={modalRef}
            setChosenPendingEvent={setChosenPendingEvent}
            setChosenSignedEvent={setChosenSignedEvent}
          />
        ) : chosenSignedEvent && isSignedEventEdit ? (
          <SignedEventEdit
            event={chosenSignedEvent}
            modalRef={modalRef}
            setChosenSignedEvent={setChosenSignedEvent}
          />
        ) : (
          <></>
        )}
      </Modal>

      <div className={styles["events-container"]}>
        <div className={styles["events-container-item"]}>
          <div
            className={styles["section-title"]}
            onClick={() => setShowPendingEvents(!showPendingEvents)}
          >
            <h2 className={styles["section-title-text"]}>
              {user?.role === "Client"
                ? l(dictionary, "pending_events")
                : l(dictionary, "received_events")}
            </h2>
            <div className={styles["line"]}></div>
            <FontAwesomeIcon
              className={styles["section-title-icon"]}
              icon={showPendingEvents ? faChevronUp : faChevronDown}
            />
          </div>
          {showPendingEvents && (
            <div className={styles["pending-events"]}>
              {events?.pendingEvents?.length ? (
                <>
                  {events?.pendingEvents?.map((event) => (
                    <ShortInfoCard
                      key={event.id}
                      event={event}
                      setChosenEvent={setChosenPendingEvent}
                      type={"light"}
                      title={event.name}
                      modalRef={modalRef}
                    >
                      <>
                        {event.topData?.name || event?.eventType}{" "}
                        <FontAwesomeIcon
                          icon={faCircle}
                          className={styles["circle-icon"]}
                        />{" "}
                        {event.placeAndDate?.date
                          ? new Date(
                              event.placeAndDate?.date,
                            ).toLocaleDateString()
                          : event?.date
                            ? new Date(event.date).toLocaleDateString()
                            : ""}
                      </>
                    </ShortInfoCard>
                  ))}
                </>
              ) : (
                <span className={styles["no-event"]}>
                  {l(dictionary, "no_events")}
                </span>
              )}
            </div>
          )}
        </div>

        <div className={styles["events-container-item"]}>
          <div
            className={styles["section-title"]}
            onClick={() => setShowSignedEvents(!showSignedEvents)}
          >
            <h2 className={styles["section-title-text"]}>
              {l(dictionary, "events")}
            </h2>
            <div className={styles["line"]}></div>
            <FontAwesomeIcon
              className={styles["section-title-icon"]}
              icon={showSignedEvents ? faChevronUp : faChevronDown}
            />
          </div>

          {showSignedEvents && (
            <div className={styles["signed-events"]}>
              {sortedEvents?.length ? (
                <>
                  {sortedEvents?.map((event) => (
                    <EventInfoCard
                      key={event.id}
                      event={event}
                      infoModalRef={modalRef}
                      setIsSignedEventEdit={setIsSignedEventEdit}
                      setChosenSignedEvent={setChosenSignedEvent}
                    />
                  ))}
                </>
              ) : (
                <span className={styles["no-event"]}>
                  {l(dictionary, "no_events")}
                </span>
              )}
            </div>
          )}
        </div>
      </div>
    </div>
  );
};

export default Dashboard;
