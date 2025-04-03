import styles from "./NewEvent.module.css";
import { useAppDispatch, useAppSelector } from "../../../store/hooks.ts";
import { FormEvent, useEffect, useState } from "react";
import { useNavigate } from "react-router-dom";
import HamburgerIcon from "../../components/HamburgerIcon/HamburgerIcon.tsx";
import Title from "../../components/Title/Title.tsx";
import NewEventCard from "../../components/NewEventCard/NewEventCard.tsx";
import Select from "../../components/Select/Select.tsx";
import Input from "../../components/Input/Input.tsx";
import Textarea from "../../components/Textarea/Textarea.tsx";
import { FontAwesomeIcon } from "@fortawesome/react-fontawesome";
import { faCalendarDays, faClock } from "@fortawesome/free-solid-svg-icons";
import ServiceCard from "../../components/ServiceCard/ServiceCard.tsx";
import Button from "../../components/Button/Button.tsx";
import { enqueueSnackbar } from "notistack";
import { axiosInstance } from "../../utils/axiosInstance.ts";
import {
  fetchDetailedUserData,
  fetchUserProfile,
  setIsLoading,
} from "../../../store/user/slice.ts";
import axios from "axios";
import { l } from "../../utils/translate.ts";

export type NewEventTemplate = {
  type: string;
  description: string;
  services: string[];
};

type ValidationErrorType = {
  type?: string;
  name?: string;
  description?: string;
  date?: string;
  time?: string;
  preferredCity?: string;
  capacity?: string;
};

export type CouponType = {
  id: number;
  name: string;
  value?: number | null;
};

const NewEvent = () => {
  const navigate = useNavigate();
  const dispatch = useAppDispatch();
  const { user, detailedUserData, dictionary } = useAppSelector(
    (state) => state.user,
  );
  const { eventTypes } = useAppSelector((state) => state.events);
  const [chosenTemplate, setChosenTemplate] = useState<NewEventTemplate | null>(
    null,
  );
  const [usedCoupons, setUsedCoupons] = useState<CouponType[]>([]);
  const [errors, setErrors] = useState<ValidationErrorType | null>(null);
  const templates: NewEventTemplate[] = [
    {
      type: l(dictionary, "wedding"),
      description: l(dictionary, "wedding_description"),
      services: [
        l(dictionary, "cake"),
        l(dictionary, "dinner"),
        l(dictionary, "decoration"),
        l(dictionary, "photo_video"),
        l(dictionary, "dj"),
        l(dictionary, "master_of_ceremonies"),
      ],
    },
    {
      type: l(dictionary, "conference"),
      description: l(dictionary, "conference_description"),
      services: [
        l(dictionary, "security_service"),
        l(dictionary, "coffee_break"),
        l(dictionary, "live_streaming"),
        l(dictionary, "community_programs"),
      ],
    },
    {
      type: l(dictionary, "bachelor_party"),
      description: l(dictionary, "bachelor_party_description"),
      services: [
        l(dictionary, "drinks"),
        l(dictionary, "entertainment"),
        l(dictionary, "meal"),
        l(dictionary, "photographer"),
        l(dictionary, "surprises_games"),
      ],
    },
    {
      type: l(dictionary, "corporate_party"),
      description: l(dictionary, "corporate_party_description"),
      services: [
        l(dictionary, "decoration"),
        l(dictionary, "catering_drinks"),
        l(dictionary, "live_music"),
        l(dictionary, "show_program"),
        l(dictionary, "team_building"),
        l(dictionary, "photo_video"),
      ],
    },
    {
      type: l(dictionary, "custom_event"),
      description: l(dictionary, "custom_event_description"),
      services: [],
    },
  ];

  // useEffect hook to check the user's role and navigate back if the role is not "Client".
  // It triggers when the 'user' object changes, ensuring that the user is a "Client". If not, it redirects the user back to the previous page.
  useEffect(() => {
    if (user && user.role !== "Client") {
      navigate(-1);
    }
  }, [user]);

  // Handles the submission of a new event, validates the form data, checks for required fields, ensures the event date is not in the past, and sends the data to the server. On success, it notifies the user and updates the state.
  const submitNewEvent = async (e: FormEvent<HTMLFormElement>) => {
    e.preventDefault();
    setErrors(null);
    try {
      const formData = new FormData(e.currentTarget);
      const { type, name, description, date, time, preferredCity, capacity } =
        Object.fromEntries(formData.entries()) as Record<string, string>;
      const emptyFields = Array.from(formData.entries())
        .filter(([key, value]) => !value && key !== "serviceName")
        .map(([key]) => key);

      if (emptyFields.length > 0) {
        setErrors((prevErrors) => ({
          ...prevErrors,
          ...Object.fromEntries(
            emptyFields.map((field) => [
              field,
              l(dictionary, "all_fields_mandatory"),
            ]),
          ),
        }));
        return;
      }
      if (chosenTemplate?.services.length === 0) {
        enqueueSnackbar(l(dictionary, "no_service_error"), {
          variant: "error",
          autoHideDuration: 5000,
        });
        return;
      }

      const combinedDate = new Date(`${date}T${time}`);

      // Check date
      if (combinedDate < new Date()) {
        setErrors((prevErrors) => ({
          ...prevErrors,
          date: l(dictionary, "past_date_error"),
          time: l(dictionary, "past_date_error"),
        }));
        enqueueSnackbar(l(dictionary, "past_date_error"), {
          variant: "error",
          autoHideDuration: 5000,
        });
        return;
      }

      // Check capacity
      if (parseInt(capacity) < 0) {
        setErrors((prevErrors) => ({
          ...prevErrors,
          capacity: l(dictionary, "min_attendees"),
        }));
        return;
      }

      if (!!errors === false) {
        dispatch(setIsLoading(true));
        const res = await axiosInstance.post("/api/client/event/add", {
          EventType: type,
          Name: name,
          Description: description,
          Date: combinedDate,
          PreferedCity: preferredCity,
          PreferedCapacity: capacity,
          Services: chosenTemplate?.services,
          CouponIds: usedCoupons.map((item) => item.id),
        });

        if (res.status === 200) {
          navigate("/");
          enqueueSnackbar(l(dictionary, "event_finalization_success"), {
            variant: "success",
            autoHideDuration: 5000,
          });
          dispatch(
            fetchDetailedUserData({
              role: user?.role || "",
            }),
          );
          dispatch(fetchUserProfile());
        }
      }
    } catch (e) {
      if (axios.isAxiosError(e)) {
        if (e?.status === 401 || e?.status === 404) {
          enqueueSnackbar(l(dictionary, "please_login"), {
            variant: "error",
            autoHideDuration: 5000,
          });
          navigate("/auth/login");
        }
        enqueueSnackbar(l(dictionary, e?.response?.data?.type), {
          variant: "error",
          autoHideDuration: 5000,
        });
      } else {
        enqueueSnackbar(l(dictionary, "other_error"), {
          variant: "error",
          autoHideDuration: 5000,
        });
      }
    }
    dispatch(setIsLoading(false));
  };

  // Adds a new service to the chosen template if it doesn't already exist in the list and is not an empty string.
  const addService = (newService: string | null) => {
    if (
      newService &&
      !chosenTemplate?.services?.find(
        (s) => s.toLowerCase() === newService.toLowerCase(),
      ) &&
      newService?.trim().length !== 0
    ) {
      setChosenTemplate((prevState) => {
        if (!prevState) return null;
        return {
          ...prevState,
          services: [...prevState.services, newService.trim()],
        };
      });
    }
  };

  // Adds a new coupon to the usedCoupons array if it's not empty and fetches coupon details based on the coupon name.
  const addNewCoupon = (newCoupon: string | null) => {
    if (newCoupon && newCoupon.trim().length !== 0) {
      setUsedCoupons([
        ...usedCoupons,
        {
          id:
            detailedUserData?.coupons?.find((c) => c.name === newCoupon)?.id ||
            -1,
          name: newCoupon,
          value:
            detailedUserData?.coupons?.find((c) => c.name === newCoupon)
              ?.value || null,
        },
      ]);
    }
  };

  return (
    <div className={styles["container"]}>
      <div
        className={"layer"}
        style={{
          background: "linear-gradient(var(--dark-blue) 9%, #1788D8 100%)",
        }}
      ></div>
      <div className={styles["hamburger-icon"]}>
        <HamburgerIcon type={"not-header"} />
      </div>
      <div className={styles["title"]}>
        <Title styles={{ color: "var(--white)", fontSize: "1.8rem" }}>
          {!chosenTemplate
            ? l(dictionary, "select_template")
            : l(dictionary, "details_form")}
        </Title>
      </div>
      {!chosenTemplate && (
        <div className={styles["templates"]}>
          {templates.map((template, index) => (
            <NewEventCard
              key={index}
              type={template.services.length ? "NotEmpty" : "Empty"}
              template={template}
              name={template.type}
              description={template.description}
              setChosenTemplate={setChosenTemplate}
            />
          ))}
        </div>
      )}
      {chosenTemplate && (
        <form className={styles["new-event-form"]} onSubmit={submitNewEvent}>
          <div className={styles["form-group"]}>
            <label htmlFor="type" className={styles["form-label"]}>
              {l(dictionary, "event_type_form")}
            </label>
            <Select
              id={"type"}
              name={"type"}
              defaultValue={chosenTemplate?.type || ""}
              styles={{
                border: errors?.type ? "3px solid var(--red)" : "none",
              }}
              options={[
                {
                  id: "",
                  value: l(dictionary, "please_select_one"),
                },
                ...(eventTypes?.map((eventType) => ({
                  id: eventType,
                  value: eventType,
                })) || []),
              ]}
              required={true}
              onChange={() => {}}
            />
          </div>

          <div className={styles["form-group"]}>
            <label htmlFor="name" className={styles["form-label"]}>
              {l(dictionary, "event_name")}
            </label>
            <Input
              type="text"
              name={"name"}
              id="name"
              onChange={() => {}}
              required={true}
              styles={{
                border: errors?.name ? "3px solid var(--red)" : "none",
              }}
            />
            {errors?.name && (
              <span className={styles["danger-text"]}>{errors?.name}</span>
            )}
          </div>
          <div className={styles["form-group"]}>
            <label htmlFor="description" className={styles["form-label"]}>
              {l(dictionary, "description").replace(":", "")}
            </label>
            <Textarea
              name={"description"}
              id={"description"}
              onChange={() => {}}
              required={true}
              styles={{
                border: errors?.description ? "3px solid var(--red)" : "none",
              }}
            />
            {errors?.description && (
              <span className={styles["danger-text"]}>
                {errors?.description}
              </span>
            )}
          </div>
          <div className={styles["form-group"]}>
            <span className={styles["form-label-title"]}>
              {l(dictionary, "date")}
            </span>
            <div className={styles["appointment"]}>
              <label htmlFor={"date"}>
                <FontAwesomeIcon
                  icon={faCalendarDays}
                  className={styles["appointment-icon"]}
                />
              </label>
              <div className={styles["appointment-input-item"]}>
                <Input
                  type="date"
                  name={"date"}
                  id="date"
                  onChange={() => {}}
                  required={true}
                  styles={{
                    border: errors?.date ? "3px solid var(--red)" : "none",
                  }}
                />
              </div>
              <label htmlFor={"time"}>
                <FontAwesomeIcon
                  icon={faClock}
                  className={styles["appointment-icon"]}
                />
              </label>
              <div className={styles["appointment-input-item"]}>
                <Input
                  type="time"
                  name={"time"}
                  id="time"
                  onChange={() => {}}
                  required={true}
                  styles={{
                    border: errors?.time ? "3px solid var(--red)" : "none",
                  }}
                />
              </div>
            </div>
          </div>
          <div
            className={`${styles["form-group"]} ${styles["form-group-location"]}`}
          >
            <div className={styles["location-field"]}>
              <label htmlFor="preferredCity" className={styles["form-label"]}>
                {l(dictionary, "preferred_location_form")}
              </label>
              <div>
                <Input
                  type="text"
                  name={"preferredCity"}
                  id="preferredCity"
                  onChange={() => {}}
                  required={true}
                  styles={{
                    border: errors?.preferredCity
                      ? "3px solid var(--red)"
                      : "none",
                  }}
                />
                {errors?.name && (
                  <span className={styles["danger-text"]}>
                    {errors?.preferredCity}
                  </span>
                )}
              </div>
            </div>
            <div className={styles["location-field"]}>
              <label htmlFor="capacity" className={styles["form-label"]}>
                {l(dictionary, "attendees")}
              </label>
              <div>
                <Input
                  type="number"
                  name={"capacity"}
                  id="capacity"
                  onChange={() => {}}
                  min={1}
                  max={1000000}
                  required={true}
                  styles={{
                    border: errors?.capacity ? "3px solid var(--red)" : "none",
                    width: "50px",
                  }}
                />{" "}
                {errors?.capacity && (
                  <span className={styles["danger-text"]}>
                    {errors?.capacity}
                  </span>
                )}
              </div>
              <span className={styles["form-label"]}>
                {l(dictionary, "number_of_people")}
              </span>
            </div>
          </div>
          <div className={styles["form-group"]}>
            <span className={styles["form-label-title"]}>
              {l(dictionary, "services_form")}
            </span>
            {chosenTemplate.services.map((service) => (
              <ServiceCard
                key={service}
                title={service}
                status={"New"}
                serviceStyles={{ margin: "0.5rem 0" }}
                removeCard={() =>
                  setChosenTemplate({
                    ...chosenTemplate,
                    services: chosenTemplate?.services?.filter(
                      (s) => s !== service,
                    ),
                  })
                }
              />
            ))}
            <ServiceCard
              addCard={addService}
              status={"New"}
              serviceStyles={{ margin: "0.5rem 0" }}
            />
          </div>
          <div className={styles["form-group"]}>
            <span className={styles["form-label-title"]}>
              {l(dictionary, "redeem_coupon")}
            </span>
            {detailedUserData?.coupons?.length ? (
              <>
                {!!usedCoupons?.length &&
                  usedCoupons?.map((coupon) => (
                    <ServiceCard
                      key={coupon.name}
                      title={`${coupon.name} ${coupon.value ? `(${coupon?.value + " Ft"})` : ""}`}
                      status={"New"}
                      serviceStyles={{ margin: "0.5rem 0" }}
                      removeCard={() =>
                        setUsedCoupons(usedCoupons.filter((c) => c !== coupon))
                      }
                    />
                  ))}
                {!!detailedUserData?.coupons
                  .filter(
                    (coupon) =>
                      coupon &&
                      !usedCoupons?.some((c) => c.name === coupon.name),
                  )
                  .map((coupon) => coupon.name ?? "").length && (
                  <ServiceCard
                    addCard={addNewCoupon}
                    status={"New"}
                    giftList={detailedUserData?.coupons
                      .filter(
                        (coupon) =>
                          coupon &&
                          !usedCoupons?.some((c) => c.name === coupon.name),
                      )
                      .map((coupon) => coupon.name ?? "")}
                    serviceStyles={{ margin: "0.5rem 0" }}
                  />
                )}
              </>
            ) : (
              <span style={{ color: "var(--white)" }}>
                {l(dictionary, "no_coupons")}
              </span>
            )}
          </div>
          <div className={`${styles["form-group"]} ${styles["form-buttons"]}`}>
            <Button
              buttonEvent={() => {
                setUsedCoupons([]);
                setChosenTemplate(null);
              }}
              type={"button"}
              styles={{
                backgroundColor: "transparent",
                border: "2px solid var(--white)",
                color: "var(--white)",
                padding: "0.5rem 1rem",
              }}
            >
              {l(dictionary, "cancel")}
            </Button>
            <Button
              buttonEvent={() => {}}
              type={"submit"}
              styles={{
                backgroundColor: "var(--bright-green)",
                color: "var(--white)",
                padding: "0.5rem 1rem",
              }}
            >
              {l(dictionary, "finalization")}
            </Button>
          </div>
        </form>
      )}
    </div>
  );
};

export default NewEvent;
