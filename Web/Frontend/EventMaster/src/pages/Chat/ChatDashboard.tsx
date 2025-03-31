import styles from "./ChatDashboard.module.css";
import ChatPreviewCard from "../../components/ChatPreviewCard/ChatPreviewCard.tsx";
import { useAppSelector } from "../../../store/hooks.ts";
import Title from "../../components/Title/Title.tsx";

const ChatDashboard = () => {
  const { user } = useAppSelector((state) => state.user);
  return (
    <div className={styles["container"]}>
      <Title styles={{ margin: "2rem 0 1.5rem" }}>Üzenetek</Title>
      <ChatPreviewCard chatUser={user} time={"12:50"} title={"Teszt"}>
        asdfasd
      </ChatPreviewCard>
      <ChatPreviewCard chatUser={user} time={"12:50"} title={"Teszt"}>
        asdfasd
      </ChatPreviewCard>
      <ChatPreviewCard chatUser={user} time={"12:50"} title={"Teszt"}>
        asdfasd
      </ChatPreviewCard>
    </div>
  );
};

export default ChatDashboard;
