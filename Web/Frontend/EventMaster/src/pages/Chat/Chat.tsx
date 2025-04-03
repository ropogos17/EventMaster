import styles from "./Chat.module.css";
import { useAppDispatch, useAppSelector } from "../../../store/hooks.ts";
import { FormEvent, useEffect, useState, useRef } from "react";
import { Link, useLocation, useNavigate, useParams } from "react-router-dom";
import { FontAwesomeIcon } from "@fortawesome/react-fontawesome";
import {
  faChevronLeft,
  faPaperPlane,
  faUser,
} from "@fortawesome/free-solid-svg-icons";
import Title from "../../components/Title/Title.tsx";
import ChatMessage from "../../components/ChatMessage/ChatMessage.tsx";
import Input from "../../components/Input/Input.tsx";
import Button from "../../components/Button/Button.tsx";
import { axiosInstance } from "../../utils/axiosInstance.ts";
import { setIsLoading, User } from "../../../store/user/slice.ts";
import axios from "axios";
import { enqueueSnackbar } from "notistack";
import { l } from "../../utils/translate.ts";

type Message = {
  id: number;
  createdAt: Date;
  messageText: string;
  seenAt?: Date;
  sender: User;
  senderId: string;
};

const Chat = () => {
  const dispatch = useAppDispatch();
  const location = useLocation();
  const { id } = useParams();
  const navigate = useNavigate();
  const { user, chats, dictionary } = useAppSelector((state) => state.user);
  const [messages, setMessages] = useState<Message[] | null>(null);
  const chat = id ? chats?.find((c) => c.id === parseInt(id)) : null;
  const messageRef = useRef<HTMLInputElement | null>(null);
  const newPartnerId = location.state?.newPartnerId;
  const newPartnerUsername = location.state?.newPartnerUsername;

  // useEffect to navigate the user back to the previous page if the `id` is not provided or is falsy.
  // It runs once when the component is mounted.
  useEffect(() => {
    if (!id) {
      navigate(-1);
    }
  }, []);

  // This useEffect hook calls the fetchMessages function whenever the 'chat' object is updated.
  useEffect(() => {
    if (chat) {
      fetchMessages();
    }
  }, [chat]);

  // The fetchMessages function retrieves messages from the API for the specific chat and updates the state with the fetched messages.
  const fetchMessages = async () => {
    dispatch(setIsLoading(true));
    const res = await axiosInstance.get(`/api/chat/${chat?.id}/messages`);
    setMessages(res.data.messages);
    dispatch(setIsLoading(false));
  };

  // The sendMessageForm function handles sending a message in an existing chat or creating a new chat if one does not exist. It updates the chat with the new message and fetches the latest messages.
  const sendMessageForm = async (e: FormEvent<HTMLFormElement>) => {
    e.preventDefault();
    try {
      const formData = new FormData(e.currentTarget);
      const { message } = Object.fromEntries(formData.entries()) as Record<
        string,
        string
      >;
      if (message.trim().length === 0) return;

      if (chat) {
        const res = await axiosInstance.post(
          `/api/chat/${chat?.id}/send-message`,
          {
            messageText: message,
          },
        );
        if (res.status === 200) {
          e.currentTarget?.reset();
          if (messageRef?.current) {
            messageRef.current.value = "";
          }
          await fetchMessages();
        }
      } else {
        const res = await axiosInstance.post(`/api/chat/create`, {
          partnerId: newPartnerId,
          message: message,
        });
        if (res.status === 200) {
          navigate(`/chat/${res?.data?.chat?.id}`);
        }
      }
    } catch (e) {
      if (axios.isAxiosError(e)) {
        enqueueSnackbar(
          l(dictionary, e?.response?.data?.type) || l(dictionary, "errror"),
          {
            variant: "error",
            autoHideDuration: 5000,
          },
        );
      }
    }
  };

  // The formatTime function formats a given timestamp into a human-readable time format. If the date is today, it returns only the time in 24-hour format. Otherwise, it includes both the date and time.
  const formatTime = (timestamp: string) => {
    const date = new Date(timestamp);

    const options: Intl.DateTimeFormatOptions = {
      hour: "2-digit",
      minute: "2-digit",
      hour12: false, // 24 órás formátum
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
      <div className={styles["chat-header"]}>
        <div className={styles["left"]}>
          <Link to="/chat" className={styles["link"]}>
            <FontAwesomeIcon
              icon={faChevronLeft}
              className={styles["back-icon"]}
            />
          </Link>
        </div>
        <Title styles={{ margin: "0" }}>
          <FontAwesomeIcon icon={faUser} style={{ marginRight: "1rem" }} />
          {!chat?.isSupport
            ? chat?.partner.userName || newPartnerUsername
            : l(dictionary, "customer_service")}
        </Title>
        <div className={styles["right"]}></div>
      </div>
      <div className={styles["chat-body"]}>
        {!!messages && messages?.length > 0 ? (
          messages?.map((msg, index) => (
            <ChatMessage
              key={msg.id || index}
              message={msg.messageText}
              time={formatTime(new Date(msg.createdAt).toString())}
              type={msg.senderId === user?.id ? "Me" : "Other"}
            />
          ))
        ) : (
          <></>
        )}
      </div>
      <form className={styles["input-container"]} onSubmit={sendMessageForm}>
        <Input
          type={"text"}
          name={"message"}
          id={"message"}
          ref={messageRef}
          required={true}
          onChange={() => {}}
          styles={{
            borderRadius: "0",
            border: "none",
            backgroundColor: "var(--light-purple)",
            width: "90%",
          }}
          placeholder={l(dictionary, "message_placeholder")}
        />
        <Button
          type={"submit"}
          styles={{ backgroundColor: "var(--light-purple)", padding: "0" }}
          buttonEvent={() => {}}
        >
          <FontAwesomeIcon icon={faPaperPlane} className={styles["icon"]} />
        </Button>
      </form>
    </div>
  );
};

export default Chat;
