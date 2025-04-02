import styles from "./ChatDashboard.module.css";
import ChatPreviewCard from "../../components/ChatPreviewCard/ChatPreviewCard.tsx";
import { useAppSelector } from "../../../store/hooks.ts";
import Title from "../../components/Title/Title.tsx";
import { Link } from "react-router-dom";

const ChatDashboard = () => {
  const { user, chats } = useAppSelector((state) => state.user);

  const formatTime = (timestamp: string) => {
    const date = new Date(timestamp);

    const options: Intl.DateTimeFormatOptions = {
      hour: "2-digit",
      minute: "2-digit",
      hour12: false,
      timeZone: "Europe/Budapest",
    };

    const today = new Date();
    if (date.toDateString() === today.toDateString()) {
      return date.toLocaleTimeString("hu-HU", options);
    }

    const dateOptions: Intl.DateTimeFormatOptions = {
      year: "numeric",
      month: "2-digit",
      day: "2-digit",
      timeZone: "Europe/Budapest",
    };

    return `${date.toLocaleDateString("hu-HU", dateOptions)} ${date.toLocaleTimeString("hu-HU", options)}`;
  };

  return (
    <div className={styles["container"]}>
      <Title styles={{ margin: "2rem 0 1.5rem" }}>Üzenetek</Title>
      {!!chats?.length ? (
        [...chats]
          .sort((a, b) => {
            return Number(b.isSupport) - Number(a.isSupport);
          })
          .map((chat) => (
            <Link
              to={"/chat/" + chat.id}
              className={styles["link"]}
              key={chat.id}
            >
              <ChatPreviewCard
                chatUser={chat?.partner}
                time={formatTime(
                  new Date(chat.lastMessage.createdAt).toString(),
                )}
                title={
                  chat.isSupport ? "Ügyfélszolgálat" : chat.partner.userName
                }
                hasSeen={!!chat.lastMessage.seenAt}
              >
                {chat.lastMessage.sender.id === user?.id ? "Te: " : ""}
                {chat.lastMessage.messageText}
              </ChatPreviewCard>
            </Link>
          ))
      ) : (
        <span className={styles["not-found"]}>
          Még nincs egy beszélgetésed sem!
        </span>
      )}
    </div>
  );
};

export default ChatDashboard;
