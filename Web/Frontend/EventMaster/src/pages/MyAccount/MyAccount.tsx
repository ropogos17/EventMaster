import React, { useEffect, useRef } from "react";
import styles from "./MyAccount.module.css";
import { useAppSelector } from "../../../store/hooks.ts";
import Title from "../../components/Title/Title.tsx";
import { axiosInstance } from "../../utils/axiosInstance.ts";
import { FontAwesomeIcon } from "@fortawesome/react-fontawesome";
import { faPencil, faUser } from "@fortawesome/free-solid-svg-icons";
import Button from "../../components/Button/Button.tsx";
import Input from "../../components/Input/Input.tsx";
import axios from "axios";

const MyAccount = () => {
  const { user } = useAppSelector((state) => state.user);
  const role = user?.role?.length ? user?.role[0] : ""; // TODO
  const avatarRef = useRef<HTMLInputElement>(null);

  useEffect(() => {
    if (user?.hasAvatar) {
      fetchAvatar();
    }
  }, []);

  const fetchAvatar = async () => {
    const res = await axiosInstance.get("/api/user/avatar");
    console.log(res);
  };

  const handleFileChange = async (e: React.ChangeEvent<HTMLInputElement>) => {
    const file = e.target.files?.[0];
    console.log(file);
    if (file) {
      const formData = new FormData();
      formData.append("avatar", file);

      try {
        const res = await axiosInstance.put("/api/user/avatar", formData, {
          headers: {
            "Content-Type": "multipart/form-data",
          },
        });
        console.log(res);
      } catch (e) {
        if (axios.isAxiosError(e)) {
        }
      }
    }
  };

  return (
    <div className={styles["container"]}>
      <Title styles={{ fontSize: "1.8rem" }}>Fiókom</Title>
      <Title styles={{ fontSize: "1rem", fontWeight: "400", margin: "0" }}>
        Üdv, {user?.userName} (
        {role === "Client"
          ? "Ügyfél"
          : role === "Organizer"
            ? "Szervező"
            : role}
        )
      </Title>

      <div className={styles["avatar-container"]}>
        {user?.hasAvatar ? (
          <img src={user?.hasAvatar ? "" : ""} alt={"User profile"} />
        ) : (
          <div className={styles["avatar-placeholder"]}>
            <FontAwesomeIcon icon={faUser} />
          </div>
        )}
        <Button
          buttonEvent={() => {
            avatarRef?.current?.click();
          }}
          styles={{
            backgroundColor: "var(--cyan)",
            color: "var(--white)",
            margin: "1rem 0 0 0",
            padding: "0.5rem",
          }}
        >
          <FontAwesomeIcon icon={faPencil} className={styles["pencil-icon"]} />{" "}
          Profilkép módosítása
        </Button>
        <div className="d-none">
          <Input
            type={"file"}
            id={"avatar"}
            name={"avatar"}
            ref={avatarRef}
            onChange={async (e) => {
              if (e) await handleFileChange(e);
            }}
          />
        </div>
      </div>
    </div>
  );
};

export default MyAccount;
