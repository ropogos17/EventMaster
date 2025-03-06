import React, { SetStateAction, useState } from "react";
import { FontAwesomeIcon } from "@fortawesome/react-fontawesome";
import {
  faAngleDown,
  faAngleUp,
  faPlus,
} from "@fortawesome/free-solid-svg-icons";
import styles from "./MobileMenu.module.css";
import { useAppDispatch, useAppSelector } from "../../../store/hooks.ts";
import { Link, useNavigate } from "react-router-dom";
import Button from "../Button/Button.tsx";
import { axiosInstance } from "../../utils/axiosInstance.ts";
import { logout as userLogout } from "../../../store/user/slice.ts";

type MobileMenuProps = {
  setShowMobileMenu: React.Dispatch<SetStateAction<boolean>>;
  type: string;
};

const MobileMenu: React.FC<MobileMenuProps> = ({ setShowMobileMenu, type }) => {
  const [showChooseLanguage, setShowChooseLanguage] = useState(false);
  const { user, accessToken } = useAppSelector((state) => state.user);
  const dispatch = useAppDispatch();
  const navigate = useNavigate();

  const logout = async () => {
    try {
      const res = await axiosInstance.post("/api/auth/logout", {
        headers: {
          Authorization: `Bearer ${accessToken}`,
        },
      });
      if (res.status === 200) {
        navigate("/auth/login");
        setShowMobileMenu(false);
        dispatch(userLogout());
      }
    } catch (e) {
      console.error(e);
      alert("Hiba történt a kijelentkezés során!");
    }
  };

  return (
    <div
      className={`${styles["mobile-menu"]} ${type === "not-header" ? styles["not-header"] : styles["header"]}`}
    >
      <header className={styles["menu-header"]}>
        <img
          src="/logo/nextto_logo.png"
          alt="Logo"
          className={styles["logo"]}
        />
        <FontAwesomeIcon
          icon={faPlus}
          className={styles["icon"]}
          onClick={() => setShowMobileMenu(false)}
        />
      </header>
      <nav>
        <div className={styles["menu"]}>
          {user ? (
            <>
              <Link to={"/"}>Kezelőfelület</Link>
              <Link to={"/profile"}>Fiók</Link>
              <Link to={"/chat"}>
                Chat
                <span className={styles["chat-notification"]}>0</span>
              </Link>
            </>
          ) : (
            <>
              <Link to={"/"}>Kezdőlap</Link>
            </>
          )}
          <Link to={"/about"}>Rólunk</Link>
          <Link to={"/about"}>Szervezők</Link>
          <Link to={"/contact"}>Kapcsolat</Link>
          {user ? (
            <Button
              styles={{ width: "80%", fontSize: "1.2rem" }}
              buttonEvent={async () => await logout()}
            >
              Kijelentkezés
            </Button>
          ) : (
            <>
              <Button
                styles={{ width: "80%", fontSize: "1.2rem" }}
                buttonEvent={() => navigate("/auth/login")}
              >
                Bejelentkezés
              </Button>
              <Button
                styles={{
                  width: "80%",
                  fontSize: "1.2rem",
                  margin: "-1.5rem 0 0 0",
                }}
                buttonEvent={() => navigate("/auth/register")}
              >
                Regisztráció
              </Button>
            </>
          )}
        </div>

        <div className={styles["language-choose"]}>
          {showChooseLanguage && (
            <div className={styles["other-languages"]}>
              <div onClick={() => setShowChooseLanguage(false)}>English</div>
              <div onClick={() => setShowChooseLanguage(false)}>Deutsch</div>
              <div onClick={() => setShowChooseLanguage(false)}>Русский</div>
              <div onClick={() => setShowChooseLanguage(false)}>日本</div>
            </div>
          )}
          <div
            className={styles["chosen"]}
            onClick={() => setShowChooseLanguage(!showChooseLanguage)}
          >
            <span>Magyar</span>
            <FontAwesomeIcon
              icon={showChooseLanguage ? faAngleUp : faAngleDown}
              className={styles["icon"]}
            />
          </div>
        </div>
      </nav>
    </div>
  );
};

export default MobileMenu;
