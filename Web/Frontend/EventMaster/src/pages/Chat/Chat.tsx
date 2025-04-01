import styles from "./Chat.module.css";
import { useAppSelector } from "../../../store/hooks.ts";
import { FormEvent, useEffect, useState, useRef } from "react";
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
  const { user, accessToken } = useAppSelector((state) => state.user);
  const [senderUser, setSenderUser] = useState<string | null>("PMMBT Kft.");

  const [connection, setConnection] = useState<signalR.HubConnection | null>(
    null
  );
  const [chats, setChats] = useState<Chat[]>([]);
  const [selectedChat, setSelectedChat] = useState<string | null>(null);
  const [messages, setMessages] = useState<Message[]>([]);
  const [messageInput, setMessageInput] = useState<string>("");
  const messagesEndRef = useRef<HTMLDivElement>(null);


  useEffect(() => {
    if (!id) {
      navigate(-1);
    } else {
      setSelectedChat(id);
    }
  }, [id, navigate]);

  // Set up SignalR connection with bearer token
  useEffect(() => {
    if (!accessToken) return;

    const newConnection = new signalR.HubConnectionBuilder()
      .withUrl("https://localhost:7204/chathub", {
        accessTokenFactory: () => accessToken, // Add the bearer token
      })
      .withAutomaticReconnect()
      .build();

    newConnection
      .start()
      .then(() => {
        console.log("Connected to chat hub");
        // Join the chat room if we have a selectedChat
        if (selectedChat) {
          newConnection.invoke("JoinChat", selectedChat)
            .catch(err => console.error("Error joining chat:", err));
        }
      })
      .catch((err) => console.error("Error connecting to chat hub:", err));

    newConnection.on(
      "ReceiveMessage",
      (
        chatId: string,
        senderId: string,
        message: string,
        messageId: string,
        timestamp: string
      ) => {
        setMessages((prevMessages) => [
          ...prevMessages,
          { chatId, senderId, message, messageId, timestamp },
        ]);
      }
    );

    setConnection(newConnection);

    return () => {
      newConnection.stop();
    };
  }, [accessToken, selectedChat]);

  // Scroll to bottom when messages change
  useEffect(() => {
    messagesEndRef.current?.scrollIntoView({ behavior: "smooth" });
  }, [messages]);

  // Load chats with authentication
  useEffect(() => {
    if (!accessToken) return;

    async function fetchChats() {
      try {
        const response = await fetch("/api/chat", {
          headers: {
            "Authorization": `Bearer ${accessToken}` // Add bearer token
          }
        });
        if (!response.ok) throw new Error("Failed to load chats");
        console.log("----------")
        console.log(response)
        console.log("----------")
        const data: Chat[] = await response.json();
        setChats(data);
      } catch (error) {
        console.error("Error loading chats:", error);
      }
    }
    fetchChats();
  }, [accessToken]);

  // Load messages when selectedChat changes
  useEffect(() => {
    if (!selectedChat || !accessToken) return;

    async function fetchMessages() {
      try {
        const response = await fetch(`/api/chat/${selectedChat}/messages`, {
          headers: {
            "Authorization": `Bearer ${accessToken}` // Add bearer token
          }
        });
        if (!response.ok) throw new Error("Failed to load messages");
        const data: Message[] = await response.json();
        setMessages(data);
      } catch (error) {
        console.error(`Error loading messages for chat ${selectedChat}:`, error);
      }
    }
    fetchMessages();
  }, [selectedChat, accessToken]);

  const selectChat = async (chatId: string) => {
    setSelectedChat(chatId);
    // The messages will be loaded by the useEffect
    
    // Join the chat room via SignalR
    if (connection) {
      try {
        await connection.invoke("JoinChat", chatId);
      } catch (error) {
        console.error(`Error joining chat ${chatId}:`, error);
      }
    }
  };

  const sendMessage = async () => {
    if (!messageInput.trim() || !selectedChat || !connection) return;

    try {
      await connection.invoke("SendMessage", selectedChat, messageInput);
      setMessageInput("");
    } catch (error) {
      console.error(`Error sending message to chat ${selectedChat}:`, error);
      
      // Fallback to REST API if SignalR fails
      try {
        const response = await fetch("/api/message", {
          method: "POST",
          headers: {
            "Content-Type": "application/json",
            "Authorization": `Bearer ${accessToken}`
          },
          body: JSON.stringify({
            chatId: selectedChat,
            messageText: messageInput
          })
        });
        
        if (!response.ok) throw new Error("Failed to send message");
        setMessageInput("");
      } catch (fallbackError) {
        console.error("Fallback message sending failed:", fallbackError);
      }
    }
  };

  const sendMessageForm = async (e: FormEvent<HTMLFormElement>) => {
    e.preventDefault();
    await sendMessage();
  };

  // Format message timestamp
  const formatTime = (timestamp: string) => {
    const date = new Date(timestamp);
    return date.toLocaleTimeString([], { hour: '2-digit', minute: '2-digit' });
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
        {messages.length > 0 ? (
          messages.map((msg, index) => (
            <ChatMessage
              key={msg.messageId || index}
              message={msg.message}
              time={formatTime(msg.timestamp)}
              type={msg.senderId === user?.id ? "Me" : "Other"}
            />
          ))
        ) : (
          <>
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
          </>
        )}
        <div ref={messagesEndRef} />
      </div>
      <form className={styles["input-container"]} onSubmit={sendMessageForm}>
        <Input
          type={"text"}
          name={"text"}
          id={"text"}
          required={true}
          defaultValue={messageInput}
          onChange={(e) => setMessageInput(e.target.value)}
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