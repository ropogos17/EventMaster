import React, { SetStateAction } from "react";
import styles from "./SignedEventServiceList.module.css";
import { fetchEvents, SignedEvent } from "../../../store/events/slice.ts";
import ServiceCard from "../ServiceCard/ServiceCard.tsx";
import axios from "axios";
import { axiosInstance } from "../../utils/axiosInstance.ts";
import { useAppDispatch, useAppSelector } from "../../../store/hooks.ts";
import toast, { Toaster } from "react-hot-toast";
import { FontAwesomeIcon } from "@fortawesome/react-fontawesome";
import {
  faCheck,
  faCircleInfo,
  faPlus,
} from "@fortawesome/free-solid-svg-icons";
import { useNavigate } from "react-router-dom";
import { setIsLoading } from "../../../store/user/slice.ts";
import { l } from "../../utils/translate.ts";

type SignedEventServiceListProps = {
  currentEvent?: SignedEvent | null;
  type: "Edit" | "NoEdit";
  setCurrentEvent?: React.Dispatch<SetStateAction<SignedEvent | null>>;
};

const SignedEventServiceList: React.FC<SignedEventServiceListProps> = ({
  currentEvent,
  type,
  setCurrentEvent,
}) => {
  const navigate = useNavigate();
  const { user, dictionary } = useAppSelector((state) => state.user);
  const { events } = useAppSelector((state) => state.events);
  const eventServices = currentEvent?.eventServices || currentEvent?.services;
  const dispatch = useAppDispatch();

  // Displays an error toast with a custom icon and message.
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

  // Displays a success toast with a custom icon and message.
  const success = (message: string) => {
    toast.error(message, {
      icon: <FontAwesomeIcon icon={faCheck} />,
      style: {
        background: "var(--bright-green)",
        color: "var(--white)",
      },
      duration: 3000,
    });
  };

  // Toggles the status of an event service and updates the event data if successful.
  const toggleStatus = async (eventId: number, eventServiceId: number) => {
    if (type === "NoEdit") {
      return;
    }

    dispatch(setIsLoading(true));

    try {
      const res = await axiosInstance.put(
        `/api/organizer/events/${eventId}/change-event-status/${eventServiceId}`,
        {},
      );
      if (res.status === 200) {
        if (events) {
          dispatch(fetchEvents({ role: user?.role || "" }));
        }
        if (setCurrentEvent)
          setCurrentEvent({
            ...res?.data?.event,
            location: currentEvent?.location,
          });
        success(l(dictionary, "update_success"));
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

  return (
    <>
      <Toaster position={"bottom-center"} />
      <h2 className={styles["title"]}>
        {l(dictionary, "services_form")}{" "}
        <div className={styles["popover"]}>
          <FontAwesomeIcon icon={faCircleInfo} />
          <div className={styles["popover-content"]}>
            <div>
              <span className={styles["dot"] + " " + styles["red"]}></span>{" "}
              {l(dictionary, "status_deleted")}
            </div>
            <div>
              <span className={styles["dot"] + " " + styles["yellow"]}></span>{" "}
              {l(dictionary, "status_in_progress")}
            </div>
            <div>
              <span className={styles["dot"] + " " + styles["green"]}></span>{" "}
              {l(dictionary, "status_organized")}
            </div>
            <div className={styles["popover-arrow"]}></div>
          </div>
        </div>
      </h2>
      <div className={styles["services"]}>
        {eventServices &&
          eventServices?.map((service) => (
            <ServiceCard
              key={service.name}
              id={service.id}
              eventId={currentEvent?.id}
              title={l(dictionary, service.name)}
              value={
                service.isCoupon
                  ? l(dictionary, "coupon")
                  : service.isGift
                    ? l(dictionary, "gift")
                    : `${service.price} Ft`
              }
              status={
                (service.eventState?.name === 1 &&
                  new Date(
                    currentEvent?.topData?.date || currentEvent?.date || "",
                  ) < new Date()) ||
                service?.eventState?.name === 0
                  ? "Failed"
                  : service.eventState?.name === 2
                    ? "Success"
                    : "Pending"
              }
              serviceStyles={{
                margin: "0.7rem 0",
              }}
              toggleStatus={
                type === "Edit"
                  ? (eventId: number, eventServiceId: number) =>
                      toggleStatus(eventId, eventServiceId)
                  : undefined
              }
            />
          ))}
      </div>
    </>
  );
};

export default SignedEventServiceList;
