import { useEffect, useRef, useState } from "react";
import { useNavigate, useParams } from "react-router-dom";
import styles from "./Offers.module.css";
import Title from "../../components/Title/Title.tsx";
import { useAppDispatch, useAppSelector } from "../../../store/hooks.ts";
import { axiosInstance } from "../../utils/axiosInstance.ts";
import { fetchEvents, Location } from "../../../store/events/slice.ts";
import { useQuery, useQueryClient } from "@tanstack/react-query";
import ShortInfoCard from "../../components/ShortInfoCard/ShortInfoCard.tsx";
import Modal from "../../components/Modal/Modal.tsx";
import Button from "../../components/Button/Button.tsx";
import PendingEventServiceList from "../../components/PendingEventServiceList/PendingEventServiceList.tsx";
import { enqueueSnackbar } from "notistack";
import axios from "axios";

export type OfferType = {
  id: number;
  eventDate: Date;
  location: Location;
  gifts: {
    id: number;
    name: string;
  }[];
  organizer: {
    id: number;
    userName: string;
    avatar: string;
  };
  allCost: number;
  services: {
    id: number;
    price: number;
    eventService: {
      id: number;
      name: string;
      isCoupon: boolean;
      isGift: boolean;
    };
  }[];
};

const fetchOffers = async (
  eventId: string | undefined,
  token: string | null,
  role: string | undefined,
) => {
  if (!eventId || !token) return [];

  const endpoint =
    role === "Client"
      ? `/api/client/event/${eventId}/offers`
      : role === "Organizer"
        ? `/api/organizer/event/${eventId}/offers`
        : null;

  if (!endpoint) return [];

  const res = await axiosInstance.get(endpoint, {
    headers: { Authorization: `Bearer ${token}` },
  });

  return res.data.offers;
};

const Offers = () => {
  const dispatch = useAppDispatch();
  const { user, accessToken } = useAppSelector((state) => state.user);
  const { events } = useAppSelector((state) => state.events);
  const { id } = useParams();
  const navigate = useNavigate();
  const [chosenOffer, setChosenOffer] = useState<OfferType | null>(null);
  const modalRef = useRef<HTMLDialogElement | null>(null);
  const role = user?.role;
  const event = events?.pendingEvents.find(
    (ev) => ev?.id === parseInt(id ?? ""),
  );
  const queryClient = useQueryClient();

  const { data: offers, isLoading } = useQuery<OfferType[]>({
    queryKey: ["offers", id, role],
    queryFn: () => fetchOffers(id, accessToken, role),
    enabled: !!id && (role === "Client" || role === "Organizer"),
  });

  useEffect(() => {
    if (!id) {
      navigate(-1);
    }
  }, [id, navigate]);

  const acceptOffer = async () => {
    try {
      const res = await axiosInstance.post(
        `/api/client/event/${id}/accept-offer/${chosenOffer?.id}`,
        {},
        {
          headers: {
            Authorization: `Bearer ${accessToken}`,
          },
        },
      );
      if (res.status === 200) {
        if (accessToken) dispatch(fetchEvents({ role: "Client", accessToken }));
        navigate("/");
        enqueueSnackbar("Ajánlat sikeresen elfogadva!", {
          variant: "success",
          autoHideDuration: 5000,
        });
      }
    } catch (e) {
      if (axios.isAxiosError(e)) {
        if (e.status === 401) {
          navigate("/auth/login");
          dispatch({ type: "LOGOUT" });
        }
      }
    }
  };

  const deleteOffer = async () => {
    try {
      const res = await axiosInstance.delete(
        `/api/organizer/offers/${chosenOffer?.id}`,
        {
          headers: {
            Authorization: `Bearer ${accessToken}`,
          },
        },
      );

      if (res.status === 200) {
        enqueueSnackbar("Ajánlat törlése sikeres!", {
          variant: "success",
          autoHideDuration: 5000,
        });
        await queryClient.invalidateQueries({ queryKey: ["offers", id, role] });
        modalRef?.current?.close();
      }
    } catch (e) {
      if (axios.isAxiosError(e)) {
        if (e.status === 401) {
          navigate("/auth/login");
          dispatch({ type: "LOGOUT" });
        }
      }
    }
  };

  return (
    <div className={styles["container"]}>
      {chosenOffer && (
        <Modal
          modalRef={modalRef}
          type={"pendingEvent"}
          title={event?.name || ""}
        >
          <div className={styles["modal-container"]}>
            <div className={styles["item"]}>
              <span className={styles["subtitle"]}>Rendezvény típusa:</span>{" "}
              {event?.eventType}
            </div>
            <div className={styles["item"]}>
              <h2 className={styles["title"]}>Szervező:</h2>
              <Button
                buttonEvent={() => navigate("/organizers")}
                styles={{
                  backgroundColor: "var(--dark-blue)",
                  color: "var(--white)",
                  padding: "0.2rem 0.2rem",
                }}
              >
                {chosenOffer.organizer.userName}
              </Button>
            </div>
            <div className={`${styles["item"]} ${styles["place-title"]}`}>
              <h2 className={styles["title"]}>Helyszín és időpont</h2>
            </div>
            <div className={styles["sub-item"]}>
              <span className={styles["subtitle"]}>Esemény dátuma:</span>{" "}
              <span>
                {new Date(chosenOffer?.eventDate || "").toLocaleDateString()}{" "}
                {chosenOffer?.eventDate &&
                  `(${Math.ceil((new Date(chosenOffer.eventDate).getTime() - new Date().getTime()) / (1000 * 3600 * 24))} nap)`}
              </span>
            </div>

            <div className={styles["sub-item"]}>
              <span className={styles["subtitle"]}>Név:</span>{" "}
              {chosenOffer.location.name}
            </div>
            <div className={styles["sub-item"]}>
              <span className={styles["subtitle"]}>Cím:</span>{" "}
              {chosenOffer.location.address}
            </div>
            <div className={styles["sub-item"]}>
              <span className={styles["subtitle"]}>Férőhely:</span>{" "}
              {chosenOffer.location.capacity} fő
            </div>
            <div className={styles["services"]}>
              <PendingEventServiceList
                renderType={"EventService"}
                type={"Client"}
                offerEventServices={chosenOffer.services}
              />
            </div>
            <div className={styles["services"]}>
              <PendingEventServiceList
                renderType={"Gift"}
                type={"Client"}
                gifts={chosenOffer?.gifts}
              />
            </div>
            <div className={`${styles["item"]} ${styles["buttons"]}`}>
              <Button
                buttonEvent={() => {}}
                styles={{
                  backgroundColor: "var(--bright-green)",
                  color: "var(--white)",
                  padding: "0.5rem 1.2rem",
                }}
              >
                Chat
              </Button>
              {role === "Client" && (
                <Button
                  buttonEvent={async () => await acceptOffer()}
                  styles={{
                    backgroundColor: "var(--orange)",
                    color: "var(--white)",
                    padding: "0.5rem 1.2rem",
                  }}
                >
                  Ajánlat elfogadása
                </Button>
              )}
              {role === "Organizer" && (
                <Button
                  buttonEvent={async () => await deleteOffer()}
                  styles={{
                    backgroundColor: "var(--red)",
                    color: "var(--white)",
                    padding: "0.5rem 1.2rem",
                  }}
                >
                  Törlés
                </Button>
              )}
            </div>
          </div>
        </Modal>
      )}

      <Title styles={{ fontSize: "1.8rem" }}>Árajánlatok</Title>
      <p className={styles["event-name"]}>
        <span className={styles["title"]}>Esemény neve:</span>{" "}
        {event?.name || "-"}
      </p>
      {offers?.length === 0 && !isLoading && (
        <div className={styles["no-offer-container"]}>
          <p className={styles["no-offer"]}>Nincsenek elérhető ajánlatok!</p>
        </div>
      )}

      {offers && (
        <div className={styles["offers"]}>
          {offers.map((offer) => (
            <div className={styles["short-info-item"]}>
              <ShortInfoCard
                type={"dark"}
                modalRef={modalRef}
                key={offer.id}
                offer={offer}
                setChosenOffer={setChosenOffer}
                title={offer.organizer.userName}
              >
                {offer.allCost} Ft
              </ShortInfoCard>
            </div>
          ))}
        </div>
      )}
    </div>
  );
};

export default Offers;
