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
  const { user, accessToken } = useAppSelector((state) => state.user);
  const { events } = useAppSelector((state) => state.events);
  const eventServices = currentEvent?.eventServices || currentEvent?.services;
  const dispatch = useAppDispatch();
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

  const toggleStatus = async (eventId: number, eventServiceId: number) => {
    if (type === "NoEdit") {
      return;
    }

    try {
      const res = await axiosInstance.put(
        `/api/organizer/events/${eventId}/change-event-status/${eventServiceId}`,
        {},
        {
          headers: {
            Authorization: `Bearer ${accessToken}`,
          },
        },
      );
      if (res.status === 200) {
        if (accessToken) {
          if (events) {
            dispatch(fetchEvents({ accessToken, role: user?.role || "" }));
          }
          if (setCurrentEvent)
            setCurrentEvent({
              ...res?.data?.event,
              location: currentEvent?.location,
            });
        }
        success("Sikeres módosítás!");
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

  return (
    <>
      <Toaster position={"bottom-center"} />
      <h2 className={styles["title"]}>
        Szolgáltatások{" "}
        <div className={styles["popover"]}>
          <FontAwesomeIcon icon={faCircleInfo} />
          <div className={styles["popover-content"]}>
            <div>
              <span className={styles["dot"] + " " + styles["red"]}></span>{" "}
              törölve
            </div>
            <div>
              <span className={styles["dot"] + " " + styles["yellow"]}></span>{" "}
              folyamatban
            </div>
            <div>
              <span className={styles["dot"] + " " + styles["green"]}></span>{" "}
              leszervezve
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
              title={service.name}
              value={
                service.isCoupon
                  ? "kupon"
                  : service.isGift
                    ? "ajándék"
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
