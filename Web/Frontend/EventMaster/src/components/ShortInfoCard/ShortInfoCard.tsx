import styles from "./ShortInfoCard.module.css";
import React, { SetStateAction, useEffect, useState } from "react";
import { Organizer } from "../../../store/organizers/slice.ts";
import { FontAwesomeIcon } from "@fortawesome/react-fontawesome";
import { faUser } from "@fortawesome/free-solid-svg-icons";
import { axiosInstance } from "../../utils/axiosInstance.ts";
import Button from "../Button/Button.tsx";
import { PendingEvent } from "../../../store/events/slice.ts";
import { OfferType } from "../../pages/Offers/Offers.tsx";
import { setIsLoading } from "../../../store/user/slice.ts";
import { useAppDispatch, useAppSelector } from "../../../store/hooks.ts";
import { l } from "../../utils/translate.ts";

type ShortInfoCardProps = {
  title: string;
  type: "light" | "dark";
  offer?: OfferType;
  organizer?: Organizer;
  event?: PendingEvent;
  children?: React.ReactNode;
  modalRef: React.RefObject<HTMLDialogElement>;
  setChosenOffer?: React.Dispatch<SetStateAction<OfferType | null>>;
  setChosenOrganizer?: React.Dispatch<SetStateAction<Organizer | null>>;
  setChosenEvent?: React.Dispatch<SetStateAction<PendingEvent | null>>;
};

const ShortInfoCard: React.FC<ShortInfoCardProps> = ({
  title,
  type,
  organizer,
  event,
  offer,
  children,
  modalRef,
  setChosenOrganizer,
  setChosenOffer,
  setChosenEvent,
}) => {
  const dispatch = useAppDispatch();
  const [avatar, setAvatar] = useState<string | null>(null);
  const { dictionary } = useAppSelector((state) => state.user);

  // Fetches the organizer's avatar if the selected theme is dark and the organizer has an avatar URL.
  useEffect(() => {
    if (type === "dark" && organizer?.avatarUrl) {
      fetchAvatar();
    }
  }, [organizer]);

  // Fetches the user's avatar from the server and updates the state with the image URL.
  const fetchAvatar = async () => {
    dispatch(setIsLoading(true));
    const res = await axiosInstance.get("/api/user/avatar", {
      responseType: "blob",
    });
    const imageUrl = URL.createObjectURL(res.data);
    setAvatar(imageUrl);
    dispatch(setIsLoading(false));
  };

  return (
    <div
      className={`${styles["short-info-card"]} ${type === "light" ? styles["light"] : styles["dark"]}`}
      style={{
        backgroundColor:
          type === "dark" ? "var(--dark-blue)" : "var(--light-green)",
        color: type === "dark" ? "var(--white)" : "var(--black)",
      }}
    >
      <div className={styles["card-data"]}>
        {type === "dark" ? (
          !!avatar || !!offer?.organizer?.avatar ? (
            <img
              src={avatar || offer?.organizer?.avatar || ""}
              alt={""}
              className={styles["avatar-image"]}
            />
          ) : (
            <div className={styles["avatar-placeholder"]}>
              <FontAwesomeIcon icon={faUser} />
            </div>
          )
        ) : (
          <></>
        )}
        <div className={styles["children-data"]}>
          <span className={styles["title"]}>{title}</span>
          <span className={styles["children"]}>{children}</span>
        </div>
      </div>
      <Button
        buttonEvent={() => {
          modalRef?.current?.showModal();
          if (organizer && !!setChosenOrganizer) {
            setChosenOrganizer(organizer);
          } else if (event && !!setChosenEvent) {
            setChosenEvent(event);
          } else if (offer && !!setChosenOffer) {
            setChosenOffer(offer);
          }
        }}
        hasRightArrow={true}
        styles={{
          backgroundColor:
            type === "dark" ? "var(--cyan)" : "var(--dark-green)",
          color: "var(--white)",
          margin: "0.5rem 0",
          fontSize: "0.9rem",
          padding: "0.4rem 0.5rem",
        }}
      >
        {l(dictionary, "details")}
      </Button>
    </div>
  );
};

export default ShortInfoCard;
