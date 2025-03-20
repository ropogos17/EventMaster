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
} from "../../../store/user/slice.ts";
import axios from "axios";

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
  const { user, accessToken, detailedUserData } = useAppSelector(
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
      type: "Esküvő",
      description:
        "Az esküvő egy olyan ünnepi esemény, amelyet két ember, akik szerelmesek egymásba, hivatalosan is összekötnek életre...",
      services: [
        "Torta",
        "Vacsora",
        "Dekoráció",
        "Fotós és videós",
        "Zenepult",
        "Vőfély",
      ],
    },
    {
      type: "Konferencia",
      description:
        "A konferencia egy olyan rendezvény, amelyen szakemberek, kutatók, üzletemberek vagy érdeklődők gyűlnek össze, hogy...",
      services: [
        "Biztonsági szolgálat",
        "Kávészünet és Catering",
        "Online közvetítés",
        "Közösségi programok",
      ],
    },
    {
      type: "Legény/leánybúcsú",
      description:
        "A legény- és leánybúcsú olyan  rendezvények, amelyeket a házasság előtt tartanak, hogy a leendő feleség és férj barátaikkal és családjukkal...",
      services: [
        "Italok",
        "Szórakoztatás",
        "Étkezés",
        "Fotós",
        "Meglepetések és játékok",
      ],
    },
    {
      type: "Céges party",
      description:
        "A céges party egy olyan rendezvény, amelyet egy vállalat szervez a munkavállalók számára, hogy szórakoztató módon ünnepeljék...",
      services: [
        "Dekoráció",
        "Catering és italcsomagok",
        "Élőzene",
        "Showműsor",
        "Csapatépítő programok",
        "Fotós és videós",
      ],
    },
    {
      type: "Egyedi rendezvény",
      description:
        "A személyre szabott helyszín, programok és díszítés mind hozzájárulnak ahhoz, hogy a rendezvény kiemelkedjen a többi...",
      services: [],
    },
  ];

  useEffect(() => {
    if (user && user.role !== "Client") {
      navigate(-1);
    }
  }, [user]);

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
              "Minden mező megadása kötelező!",
            ]),
          ),
        }));
        return;
      }
      if (chosenTemplate?.services.length === 0) {
        enqueueSnackbar(
          "Szolgáltatás nélkül nem lehet új eseményt létrehozni!",
          {
            variant: "error",
            autoHideDuration: 5000,
          },
        );
        return;
      }

      const combinedDate = new Date(`${date}T${time}`);

      // Check date
      if (combinedDate < new Date()) {
        setErrors((prevErrors) => ({
          ...prevErrors,
          date: "Az esemény dátuma nem lehet a múltban!",
          time: "Az esemény dátuma nem lehet a múltban!",
        }));
        enqueueSnackbar("Az esemény dátuma nem lehet a múltban!", {
          variant: "error",
          autoHideDuration: 5000,
        });
        return;
      }

      // Check capacity
      if (parseInt(capacity) < 0) {
        setErrors((prevErrors) => ({
          ...prevErrors,
          capacity: "A rendezvényen legalább 1 ember részt kell vegyen!",
        }));
        return;
      }

      if (!!errors === false) {
        const res = await axiosInstance.post(
          "/api/client/event/add",
          {
            EventType: type,
            Name: name,
            Description: description,
            Date: combinedDate,
            PreferedCity: preferredCity,
            PreferedCapacity: capacity,
            Services: chosenTemplate?.services,
            CouponIds: usedCoupons.map((item) => item.id),
          },
          {
            headers: {
              Authorization: `Bearer ${accessToken}`,
            },
          },
        );

        if (res.status === 200) {
          navigate("/");
          enqueueSnackbar("Esemény véglegesítése sikeres!", {
            variant: "success",
            autoHideDuration: 5000,
          });
          if (accessToken) {
            dispatch(
              fetchDetailedUserData({
                role: user?.role || "",
                accessToken: accessToken,
              }),
            );
            dispatch(fetchUserProfile(accessToken));
          }
        }
      }
    } catch (e) {
      if (axios.isAxiosError(e)) {
        if (e?.status === 401 || e?.status === 404) {
          enqueueSnackbar("Kérem jelentkezzen be!", {
            variant: "error",
            autoHideDuration: 5000,
          });
          navigate("/auth/login");
        }
        switch (e?.response?.data?.type) {
          case "InvalidDate":
          case "InvalidData":
          case "InvalidService":
          case "InvalidCoupon":
            enqueueSnackbar(e?.response?.data?.message, {
              variant: "error",
              autoHideDuration: 5000,
            });
            break;
        }
      } else {
        enqueueSnackbar("Egyéb hiba történt!", {
          variant: "error",
          autoHideDuration: 5000,
        });
      }
    }
  };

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
          {!chosenTemplate ? "Sablon kiválasztása" : "Részletek"}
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
              Rendezvény típusa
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
                  value: "Kérem válasszon egyet!",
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
              Rendezvény neve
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
              Leírás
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
            <span className={styles["form-label-title"]}>Időpont</span>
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
                Preferált település:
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
                Létszám:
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
              <span className={styles["form-label"]}>fő</span>
            </div>
          </div>
          <div className={styles["form-group"]}>
            <span className={styles["form-label-title"]}>Szolgáltatások</span>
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
            <span className={styles["form-label-title"]}>Kupon beváltása</span>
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
                Jelenleg nincs beváltható kuponod!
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
              Mégse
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
              Véglegesítés
            </Button>
          </div>
        </form>
      )}
    </div>
  );
};

export default NewEvent;
