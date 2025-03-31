import styles from "./Chat.module.css";
import { useAppSelector } from "../../../store/hooks.ts";
import { FormEvent, useEffect, useState } from "react";
import { Link, useNavigate, useParams } from "react-router-dom";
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
import * as signalR from "@microsoft/signalr";

interface Chat {
  id: string;
  isSupport: boolean;
  client?: { firstName: string; lastName: string };
  organizer?: { name: string };
  messages?: Message[];
  lastMessageAt?: string;
  createdAt: string;
}

interface Message {
  chatId: string;
  senderId: string;
  message: string;
  messageId: string;
  timestamp: string;
}

const Chat = () => {
  const { id } = useParams();
  const navigate = useNavigate();
  const { user } = useAppSelector((state) => state.user);
  const [senderUser, setSenderUser] = useState<string | null>("PMMBT Kft.");

  const [connection, setConnection] = useState<signalR.HubConnection | null>(
    null,
  );
  const [chats, setChats] = useState<Chat[]>([]);
  const [selectedChat, setSelectedChat] = useState<string | null>(null);
  const [messages, setMessages] = useState<Message[]>([]);
  const [messageInput, setMessageInput] = useState<string>("");

  useEffect(() => {
    if (!id) {
      navigate(-1);
    }
  }, [id]);

  useEffect(() => {
    const newConnection = new signalR.HubConnectionBuilder()
      .withUrl("/chathub")
      .withAutomaticReconnect()
      .build();

    newConnection
      .start()
      .then(() => console.log("Connected to chat hub"))
      .catch((err) => console.error("Error connecting to chat hub:", err));

    newConnection.on(
      "ReceiveMessage",
      (
        chatId: string,
        senderId: string,
        message: string,
        messageId: string,
        timestamp: string,
      ) => {
        setMessages((prevMessages) => [
          ...prevMessages,
          { chatId, senderId, message, messageId, timestamp },
        ]);
      },
    );

    setConnection(newConnection);

    return () => {
      newConnection.stop();
    };
  }, []);

  useEffect(() => {
    async function fetchChats() {
      try {
        const response = await fetch("/api/chat");
        if (!response.ok) throw new Error("Failed to load chats");
        const data: Chat[] = await response.json();
        setChats(data);
      } catch (error) {
        console.error("Error loading chats:", error);
      }
    }
    fetchChats();
  }, []);

  const selectChat = async (chatId: string) => {
    setSelectedChat(chatId);
    try {
      const response = await fetch(`/api/chat/${chatId}/messages`);
      if (!response.ok) throw new Error("Failed to load messages");
      const data: Message[] = await response.json();
      setMessages(data);
    } catch (error) {
      console.error(`Error loading messages for chat ${chatId}:`, error);
    }
  };

  const sendMessage = async () => {
    if (!messageInput.trim() || !selectedChat || !connection) return;

    try {
      await connection.invoke("SendMessage", selectedChat, messageInput);
      setMessageInput("");
    } catch (error) {
      console.error(`Error sending message to chat ${selectedChat}:`, error);
    }
  };

  const sendMessageForm = async (e: FormEvent<HTMLFormElement>) => {
    e.preventDefault();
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
          {senderUser}
        </Title>
        <div className={styles["right"]}></div>
      </div>
      <div className={styles["chat-body"]}>
        <ChatMessage message={"Szervusz Béla!"} time={"11:51"} type={"Other"} />
        <ChatMessage
          message={"Szia Miklós! Hogy áll a rendezés?"}
          time={"12:00"}
          type={"Me"}
        />
        <ChatMessage
          message={"Szuperül! Már majdnem kész."}
          time={"12:10"}
          type={"Other"}
        />
        <ChatMessage
          message={"Mindenkinek jut egy sós meg egy édes."}
          time={"12:12"}
          type={"Other"}
        />
        <ChatMessage
          message={"Köszönöm, figyelmes tőled!"}
          time={"12:15"}
          type={"Me"}
        />
      </div>
      <form className={styles["input-container"]} onSubmit={sendMessageForm}>
        <Input
          type={"text"}
          name={"text"}
          id={"text"}
          required={true}
          onChange={() => {}}
          styles={{
            borderRadius: "0",
            border: "none",
            backgroundColor: "transparent",
            width: "90%",
          }}
          placeholder={"Ide írd üzeneted..."}
        />
        <Button
          type={"submit"}
          styles={{ backgroundColor: "transparent", padding: "0" }}
          buttonEvent={() => {}}
        >
          <FontAwesomeIcon icon={faPaperPlane} className={styles["icon"]} />
        </Button>
      </form>
    </div>
  );
};

export default Chat;
