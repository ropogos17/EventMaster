import React, { FormEvent, useState } from "react";
import { PendingEvent } from "../../../store/events/slice.ts";
import styles from "./SendOfferForm.module.css";
import PendingEventServiceList from "../PendingEventServiceList/PendingEventServiceList.tsx";
import ServiceCard from "../ServiceCard/ServiceCard.tsx";
import LocationAndAppointment from "../LocationAndAppointment/LocationAndAppointment.tsx";
import Button from "../Button/Button.tsx";
import { enqueueSnackbar } from "notistack";
import axios from "axios";
import { Link, useNavigate } from "react-router-dom";
import { axiosInstance } from "../../utils/axiosInstance.ts";
import { useAppDispatch, useAppSelector } from "../../../store/hooks.ts";
import toast, { Toaster } from "react-hot-toast";
import { FontAwesomeIcon } from "@fortawesome/react-fontawesome";
import { faPlus } from "@fortawesome/free-solid-svg-icons";
import { setIsLoading } from "../../../store/user/slice.ts";

type SendOfferFormProps = {
  event: PendingEvent;
  modalRef: React.RefObject<HTMLDialogElement>;
};

const SendOfferForm: React.FC<SendOfferFormProps> = ({ event, modalRef }) => {
  const dispatch = useAppDispatch();
  const { user, chats } = useAppSelector((state) => state.user);
  const navigate = useNavigate();
  const [gifts, setGifts] = useState<string[] | null>(null);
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

  const addGift = (newGift: string | null) => {
    if (
      newGift &&
      !gifts?.find((g) => g.toLowerCase() === newGift.toLowerCase()) &&
      newGift?.trim().length !== 0
    ) {
      setGifts([...(gifts || []), newGift]);
    }
  };

  const sendOffer = async (e: FormEvent<HTMLFormElement>) => {
    e.preventDefault();
    const form = e.currentTarget;
    try {
      const formData = new FormData(e.currentTarget);
      const { location, date, time } = Object.fromEntries(
        formData.entries(),
      ) as Record<string, string>;

      const priceFields = Array.from(formData.entries())
        .filter(([key, _]) => key.includes("price"))
        .map(([key, value]) => ({
          EventServiceId: key.split("-")[1],
          Price: value,
        }));

      // Checking empty fields
      const emptyFields = Array.from(formData.entries())
        .filter(([key, value]) => !value && key !== "serviceName")
        .map(([key]) => key);

      if (emptyFields.length > 0) {
        danger("Minden mező kitöltése kötelező!");
        return;
      }

      const combinedDate = new Date(`${date}T${time}`);

      // Check date
      if (combinedDate < new Date()) {
        danger("Az esemény dátuma nem lehet a múltban!");
        return;
      }

      dispatch(setIsLoading(true));

      const res = await axiosInstance.post(
        `/api/organizer/events/${event.id}/add-offer`,
        {
          Date: combinedDate,
          LocationId: location,
          OfferEventServices: priceFields,
          OfferGifts: gifts || [],
        },
      );

      if (res.status === 200) {
        enqueueSnackbar("Sikeres árajánlatleadás!", {
          variant: "success",
          autoHideDuration: 5000,
        });
        setGifts(null);
        form.reset();
        modalRef.current?.close();
      }
    } catch (e) {
      if (axios.isAxiosError(e)) {
        if (e.status === 401) {
          danger("Kérem jelentkezzen be!");
          navigate("/auth/login");
        } else {
          danger(e?.response?.data?.message || "Egyéb hiba történt!");
        }
      }
    }
    dispatch(setIsLoading(false));
  };

  return (
    <div className={styles["container"]}>
      <Toaster position={"bottom-center"} />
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
      <form onSubmit={sendOffer} className={styles["form"]}>
        <div>
          <PendingEventServiceList event={event} type={"Organizer"} />
        </div>
        <div className={styles["item"]}>
          <h2 className={styles["item-title"]}>Ajándékok</h2>
          <div className={styles["gifts"]}>
            {gifts?.map((gift) => (
              <ServiceCard
                key={gift}
                title={gift}
                status={"Default"}
                serviceStyles={{ margin: "0.5rem 0" }}
                removeCard={() =>
                  setGifts(gifts?.filter((g) => g !== gift) || null)
                }
              />
            ))}
            <ServiceCard
              addCard={addGift}
              status={"Default"}
              serviceStyles={{ margin: "0.5rem 0" }}
            />
          </div>
        </div>
        <LocationAndAppointment type={"Pending"} />
        <div className={styles["buttons"]}>
          <div className={`${styles["item"]} ${styles["buttons"]}`}>
            <Button
              buttonEvent={() => {
                const found = chats
                  ?.filter((chat) => !!chat.partner)
                  ?.find((chat) => chat.partner.userName === event?.clientName);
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
              type={"submit"}
              buttonEvent={() => {}}
              styles={{
                backgroundColor: "var(--blue)",
                color: "var(--white)",
                padding: "0.5rem 2rem",
              }}
            >
              Küldés
            </Button>
          </div>
        </div>
      </form>
    </div>
  );
};

export default SendOfferForm;
