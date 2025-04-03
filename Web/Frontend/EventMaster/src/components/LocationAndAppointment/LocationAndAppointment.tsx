import React, { useRef, useState } from "react";
import { useAppDispatch, useAppSelector } from "../../../store/hooks.ts";
import styles from "./LocationAndAppointment.module.css";
import Select from "../Select/Select.tsx";
import { FontAwesomeIcon } from "@fortawesome/react-fontawesome";
import {
  faCalendarDays,
  faCheck,
  faClock,
  faPlus,
} from "@fortawesome/free-solid-svg-icons";
import Button from "../Button/Button.tsx";
import Input from "../Input/Input.tsx";
import { axiosInstance } from "../../utils/axiosInstance.ts";
import { fetchLocations } from "../../../store/events/slice.ts";
import axios from "axios";
import toast from "react-hot-toast";
import { setIsLoading } from "../../../store/user/slice.ts";
import { l } from "../../utils/translate.ts";

type LocationAndAppointmentType = {
  type: "Signed" | "Pending";
  defaultValues?: {
    locationId: string;
    date: Date;
    time: string;
  };
};

type LocationValidationType = {
  name?: boolean;
  location?: boolean;
  capacity?: boolean;
};

const LocationAndAppointment: React.FC<LocationAndAppointmentType> = ({
  type,
  defaultValues,
}) => {
  const dispatch = useAppDispatch();
  const { dictionary } = useAppSelector((state) => state.user);
  const { locations } = useAppSelector((state) => state.events);
  const [showNewLocation, setShowNewLocation] = useState<boolean>(false);
  const newLocationNameRef = useRef<HTMLInputElement | null>(null);
  const newLocationRef = useRef<HTMLInputElement | null>(null);
  const newCapacityRef = useRef<HTMLInputElement | null>(null);
  const [errors, setErrors] = useState<LocationValidationType | null>(null);

  // Displays an error toast with a custom icon and style for a specified message.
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

  // Displays a success toast with a custom check icon and style for a specified message.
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

  // Handles the logic for adding a new event location, including form validation, checking for duplicate locations, and sending the data to the server.
  const addEvent = async () => {
    try {
      const name = newLocationNameRef.current?.value.trim();
      const address = newLocationRef.current?.value.trim();
      const capacity = newCapacityRef.current?.value.trim();

      setErrors(null);
      const fields = [
        { ref: newLocationNameRef, key: "name" },
        { ref: newLocationRef, key: "location" },
        { ref: newCapacityRef, key: "capacity" },
      ];

      for (const { ref, key } of fields) {
        if (!ref?.current?.value.length) {
          setErrors((prevErrors) => ({
            ...prevErrors,
            [key]: true,
          }));
          danger(l(dictionary, "all_fields_required"));
          return;
        }
      }

      if (
        !!locations &&
        locations.find(
          (location) =>
            location.name.toLowerCase() === name?.toLowerCase() &&
            location.address.toLowerCase() === address?.toLowerCase(),
        )
      ) {
        setErrors((prevErrors) => ({
          ...prevErrors,
          name: true,
          location: true,
        }));
        danger(l(dictionary, "venue_exists"));
        return;
      }

      if (!!capacity && parseInt(capacity) < 0) {
        setErrors((prevErrors) => ({
          ...prevErrors,
          capacity: true,
        }));
        danger(l(dictionary, "min_capacity"));
        return;
      }

      if (!!errors === false) {
        dispatch(setIsLoading(true));
        const res = await axiosInstance.post("/api/organizer/add-location", {
          Name: name,
          Address: address,
          Capacity: capacity,
        });

        if (res.status === 200) {
          if (newLocationRef.current) newLocationRef.current.value = "";
          if (newLocationNameRef.current) newLocationNameRef.current.value = "";
          if (newCapacityRef.current) newCapacityRef.current.value = "";
          success(l(dictionary, "save_success"));
          setShowNewLocation(false);
          dispatch(fetchLocations());
        }
      }
    } catch (e) {
      if (axios.isAxiosError(e)) {
        danger(e?.response?.data?.type);
      }
    }
    dispatch(setIsLoading(false));
  };

  return (
    <div className={styles["location-container"]}>
      <h2 className={styles["title"]}>{l(dictionary, "venue_and_time")}</h2>
      <div className={styles["location-appointment-container"]}>
        <div className={styles["location"]}>
          <div className={styles["row"]}>
            {!showNewLocation ? (
              <Select
                required={true}
                defaultValue={defaultValues?.locationId.toString()}
                placeholder={l(dictionary, "choose_venue")}
                options={
                  locations?.map((location) => ({
                    id: location.id.toString(),
                    value: location.name,
                  })) || []
                }
                name={"location"}
                styles={{ width: "85%" }}
                onChange={() => {}}
              />
            ) : (
              <Input
                type={"text"}
                ref={newLocationNameRef}
                placeholder={l(dictionary, "new_venue_name")}
                onChange={() => {}}
                name={"newEventName"}
                styles={{
                  width: "85%",
                  border: errors?.name
                    ? "3px solid var(--red)"
                    : "2px solid var(--dark-blue)",
                }}
              />
            )}
            <Button
              buttonEvent={() => {
                setShowNewLocation(!showNewLocation);
                setErrors(null);
              }}
              styles={{
                backgroundColor:
                  !showNewLocation && type === "Signed"
                    ? "var(--blue)"
                    : !showNewLocation && type === "Pending"
                      ? "var(--dark-green)"
                      : "var(--red)",
                borderRadius: "50%",
                color: "var(--white)",
                width: "1.8rem",
                height: "1.8rem",
              }}
            >
              <FontAwesomeIcon
                icon={faPlus}
                style={{
                  rotate: !showNewLocation ? "0deg" : "45deg",
                  fontSize: "1.3rem",
                }}
              />
            </Button>
          </div>
          {showNewLocation && (
            <>
              <div className={styles["row"]}>
                <Input
                  type={"text"}
                  ref={newLocationRef}
                  placeholder={l(dictionary, "venue_address")}
                  onChange={() => {}}
                  name={"newLocation"}
                  styles={{
                    width: "100%",
                    border: errors?.location
                      ? "3px solid var(--red)"
                      : "2px solid var(--dark-blue)",
                  }}
                />
              </div>
              <div className={styles["row"]}>
                <div className={styles["capacity"]}>
                  <label className={styles["form-label"]} htmlFor={"capacity"}>
                    {l(dictionary, "capacity")}
                  </label>
                  <Input
                    type={"number"}
                    min={1}
                    ref={newCapacityRef}
                    onChange={() => {}}
                    name={"capacity"}
                    id={"capacity"}
                    styles={{
                      width: "3.5rem",
                      border: errors?.capacity
                        ? "3px solid var(--red)"
                        : "2px solid var(--dark-blue)",
                    }}
                  />
                </div>
                <Button
                  buttonEvent={async () => await addEvent()}
                  styles={{
                    padding: "0.5rem 0.8rem",
                    backgroundColor: "var(--bright-green)",
                    color: "var(--white)",
                  }}
                >
                  {l(dictionary, "add")}
                </Button>
              </div>
            </>
          )}
        </div>
        <div className={styles["appointment"]}>
          <label htmlFor={"date"}>
            <FontAwesomeIcon
              icon={faCalendarDays}
              className={styles["appointment-icon"]}
              style={{
                color:
                  type === "Signed"
                    ? "var(--blue)"
                    : type === "Pending"
                      ? "var(--dark-green)"
                      : "",
              }}
            />
          </label>
          <div className={styles["appointment-input-item"]}>
            <Input
              type="date"
              name={"date"}
              defaultValue={defaultValues?.date}
              id="date"
              onChange={() => {}}
              required={true}
              styles={
                {
                  //border: errors?.date ? "3px solid var(--red)" : "none",
                }
              }
            />
          </div>
          <label htmlFor={"time"}>
            <FontAwesomeIcon
              icon={faClock}
              className={styles["appointment-icon"]}
              style={{
                color:
                  type === "Signed"
                    ? "var(--blue)"
                    : type === "Pending"
                      ? "var(--dark-green)"
                      : "",
              }}
            />
          </label>
          <div className={styles["appointment-input-item"]}>
            <Input
              type="time"
              name={"time"}
              defaultValue={defaultValues?.time}
              id="time"
              onChange={() => {}}
              required={true}
              styles={
                {
                  //border: errors?.time ? "3px solid var(--red)" : "none",
                }
              }
            />
          </div>
        </div>
      </div>
    </div>
  );
};

export default LocationAndAppointment;
