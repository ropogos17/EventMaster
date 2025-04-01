import React, { useEffect, useState } from "react";
import { useAppSelector } from "../../../store/hooks.ts";
import { axiosInstance } from "../../utils/axiosInstance.ts";
import styles from "./ChatPreviewCard.module.css";
import { FontAwesomeIcon } from "@fortawesome/react-fontawesome";
import { faUser } from "@fortawesome/free-solid-svg-icons";
import { User } from "../../../store/user/slice.ts";

type ChatPreviewCardProps = {
  title: string;
  time?: string;
  chatUser?: User | null;
  children?: React.ReactNode;
  hasSeen: boolean;
};

const ChatPreviewCard: React.FC<ChatPreviewCardProps> = ({
  title,
  chatUser,
  children,
  time,
  hasSeen,
}) => {
  const { accessToken } = useAppSelector((state) => state.user);
  const [avatar, setAvatar] = useState<string | null>(null);

  useEffect(() => {
    if (chatUser?.hasAvatar) {
      fetchAvatar();
    }
  }, [chatUser]);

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
    <div className={`${styles["short-info-card"]}`}>
      <div className={styles["card-data"]}>
        {avatar ? (
          <img src={avatar || ""} alt={""} className={styles["avatar-image"]} />
        ) : (
          <div className={styles["avatar-placeholder"]}>
            <FontAwesomeIcon icon={faUser} />
          </div>
        )}
        <div className={styles["children-data"]}>
          <span className={styles["title"]}>{title}</span>
          <span
            className={styles["children"]}
            style={{ fontWeight: hasSeen ? "bold" : "normal" }}
          >
            {children}
          </span>
        </div>
      </div>
      <span>{time}</span>
    </div>
  );
};

export default ChatPreviewCard;
