import React from "react";
import styles from "./ChatMessage.module.css";

type ChatMessageProps = {
  time: string;
  message: string;
  type: "Me" | "Other";
};

const ChatMessage: React.FC<ChatMessageProps> = ({ time, message, type }) => {
  return (
    <div
      className={styles["chat-container"]}
      style={{ alignSelf: type === "Me" ? "flex-end" : "flex-start" }}
    >
      <div className={styles["time"]} style={{ order: type === "Me" ? 0 : 1 }}>
        {time}
      </div>
      <div
        className={styles["message"]}
        style={{
          order: type === "Me" ? 1 : 0,
          backgroundColor: type === "Me" ? "var(--blue)" : "var(--light-blue)",
          color: type === "Me" ? "var(--white)" : "var(--black)",
        }}
      >
        <p>{message}</p>
      </div>
    </div>
  );
};

export default ChatMessage;
