import React, { useEffect, useState } from "react";
import { axiosInstance } from "../../utils/axiosInstance.ts";
import styles from "./ChatPreviewCard.module.css";
import { FontAwesomeIcon } from "@fortawesome/react-fontawesome";
import { faUser } from "@fortawesome/free-solid-svg-icons";
import { setIsLoading, User } from "../../../store/user/slice.ts";
import { useAppDispatch, useAppSelector } from "../../../store/hooks.ts";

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
  const { user } = useAppSelector((state) => state.user);
  const dispatch = useAppDispatch();
  const [avatar, setAvatar] = useState<string | null>(null);

  // useEffect hook that checks if the chat user has an avatar and triggers the fetchAvatar function accordingly.
  useEffect(() => {
    if (chatUser?.hasAvatar) {
      fetchAvatar();
    }
  }, [chatUser]);

  // Asynchronously fetches the user's avatar from the API, converts it into a URL, and updates the state while managing the loading state.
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
            style={{
              fontWeight:
                hasSeen === false && chatUser?.id !== user?.id
                  ? "bold"
                  : "normal",
            }}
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
