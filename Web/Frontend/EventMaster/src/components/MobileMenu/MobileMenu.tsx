import React, { SetStateAction, useEffect, useState } from "react";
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
import { setIsLoading } from "../../../store/user/slice.ts";

type MobileMenuProps = {
  setShowMobileMenu: React.Dispatch<SetStateAction<boolean>>;
  type: string;
};

const MobileMenu: React.FC<MobileMenuProps> = ({ setShowMobileMenu, type }) => {
  const [showChooseLanguage, setShowChooseLanguage] = useState(false);
  const [unreadMessagesCount, setUnreadMessagesCount] = useState<number>(0);
  const { user } = useAppSelector((state) => state.user);
  const dispatch = useAppDispatch();
  const navigate = useNavigate();

  const fetchUnreadMessageCount = async () => {
    const res = await axiosInstance.get("/api/chat/unread-messages-count");
    setUnreadMessagesCount(res?.data?.unreadMessagesCount);
  };

  useEffect(() => {
    fetchUnreadMessageCount();
  }, []);

  const logout = async () => {
    dispatch(setIsLoading(true));
    try {
      const res = await axiosInstance.post("/api/auth/logout");
      if (res.status === 200) {
        navigate("/auth/login");
        setShowMobileMenu(false);
        dispatch({ type: "LOGOUT" });
      }
    } catch (e) {
      console.error(e);
      alert("Hiba történt a kijelentkezés során!");
    }
    dispatch(setIsLoading(false));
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
              <Link to={"/"} onClick={() => setShowMobileMenu(false)}>
                Kezelőfelület
              </Link>
              <Link to={"/myaccount"} onClick={() => setShowMobileMenu(false)}>
                Fiók
              </Link>
              <Link to={"/chat"} onClick={() => setShowMobileMenu(false)}>
                Chat
                <span className={styles["chat-notification"]}>
                  {unreadMessagesCount || 0}
                </span>
              </Link>
            </>
          ) : (
            <>
              <Link to={"/"} onClick={() => setShowMobileMenu(false)}>
                Kezdőlap
              </Link>
            </>
          )}
          <Link to={"/about-us"} onClick={() => setShowMobileMenu(false)}>
            Rólunk
          </Link>
          <Link to={"/organizers"} onClick={() => setShowMobileMenu(false)}>
            Szervezők
          </Link>
          <Link to={"/contact"} onClick={() => setShowMobileMenu(false)}>
            Kapcsolat
          </Link>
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
                buttonEvent={() => {
                  setShowMobileMenu(false);
                  navigate("/auth/login");
                }}
              >
                Bejelentkezés
              </Button>
              <Button
                styles={{
                  width: "80%",
                  fontSize: "1.2rem",
                  margin: "-1.5rem 0 0 0",
                }}
                buttonEvent={() => {
                  setShowMobileMenu(false);
                  navigate("/auth/register");
                }}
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
