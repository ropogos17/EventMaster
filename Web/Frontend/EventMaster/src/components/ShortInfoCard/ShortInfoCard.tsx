import styles from "./ShortInfoCard.module.css";
import React, { SetStateAction, useEffect, useState } from "react";
import { Organizer } from "../../../store/organizers/slice.ts";
import { FontAwesomeIcon } from "@fortawesome/react-fontawesome";
import { faUser } from "@fortawesome/free-solid-svg-icons";
import { axiosInstance } from "../../utils/axiosInstance.ts";
import { useAppSelector } from "../../../store/hooks.ts";
import Button from "../Button/Button.tsx";

type ShortInfoCardProps = {
  title: string;
  type: "light" | "dark";
  organizer?: Organizer;
  // TODO: event?: Event
  children?: React.ReactNode;
  modalRef: React.RefObject<HTMLDialogElement>;
  setChosenOrganizer?: React.Dispatch<SetStateAction<Organizer | null>>;
  // TODO: setChosenEvent?: React.Dispatch<SetStateAction<Event | null>>
};

const ShortInfoCard: React.FC<ShortInfoCardProps> = ({
  title,
  type,
  organizer,
  children,
  modalRef,
  setChosenOrganizer,
}) => {
  const { accessToken } = useAppSelector((state) => state.user);
  const [avatar, setAvatar] = useState<string | null>(null);

  useEffect(() => {
    if (type === "dark" && organizer?.avatarUrl) {
      fetchAvatar();
    }
  }, [organizer]);

  const fetchAvatar = async () => {
    const res = await axiosInstance.get("/api/user/avatar", {
      headers: {
        Authorization: `Bearer ${accessToken}`,
      },
      responseType: "blob",
    });
    const imageUrl = URL.createObjectURL(res.data);
    setAvatar(imageUrl);
  };

  return (
    <div
      className={styles["short-info-card"]}
      style={{
        backgroundColor:
          type === "dark" ? "var(--dark-blue)" : "var(--light-green)",
        color: type === "dark" ? "var(--white)" : "var(--black)",
      }}
    >
      <div className={styles["card-data"]}>
        {type === "dark" && avatar ? (
          <img
            src={avatar || ""}
            alt={"User avatar"}
            className={styles["avatar-image"]}
          />
        ) : (
          <div className={styles["avatar-placeholder"]}>
            <FontAwesomeIcon icon={faUser} />
          </div>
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
          }
          /*TODO: else if(event && !!setChosenEvent){
            setChosenEvent(event)
          }*/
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
        Részletek
      </Button>
    </div>
  );
};

export default ShortInfoCard;
