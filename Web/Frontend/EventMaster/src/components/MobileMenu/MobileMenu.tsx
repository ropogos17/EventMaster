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
import { setIsLoading, setLang } from "../../../store/user/slice.ts";
import { l } from "../../utils/translate.ts";

type MobileMenuProps = {
  setShowMobileMenu: React.Dispatch<SetStateAction<boolean>>;
  type: string;
};

const MobileMenu: React.FC<MobileMenuProps> = ({ setShowMobileMenu, type }) => {
  const [showChooseLanguage, setShowChooseLanguage] = useState(false);
  const [unreadMessagesCount, setUnreadMessagesCount] = useState<number>(0);
  const { user, lang, dictionary } = useAppSelector((state) => state.user);
  const dispatch = useAppDispatch();
  const navigate = useNavigate();
  const languages = {
    hu: "Magyar",
    en: "English",
    de: "Deutsch",
    it: "Italiano",
    cz: "Čeština",
    ru: "Русский",
    jp: "日本",
  };

  // Fetches the count of unread messages from the server and updates the state with the unread message count.
  const fetchUnreadMessageCount = async () => {
    const res = await axiosInstance.get("/api/chat/unread-messages-count");
    setUnreadMessagesCount(res?.data?.unreadMessagesCount);
  };

  // Calls the fetchUnreadMessageCount function when the component is mounted to fetch the unread message count.
  useEffect(() => {
    fetchUnreadMessageCount();
  }, []);

  // Logs out the user by calling the logout API, and redirects to the login page if successful, while hiding the mobile menu and resetting the state.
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
                {l(dictionary, "dashboard")}
              </Link>
              <Link to={"/myaccount"} onClick={() => setShowMobileMenu(false)}>
                {l(dictionary, "account")}
              </Link>
              <Link to={"/chat"} onClick={() => setShowMobileMenu(false)}>
                {l(dictionary, "chat")}
                <span className={styles["chat-notification"]}>
                  {unreadMessagesCount || 0}
                </span>
              </Link>
            </>
          ) : (
            <>
              <Link to={"/"} onClick={() => setShowMobileMenu(false)}>
                {l(dictionary, "home")}
              </Link>
            </>
          )}
          <Link to={"/about-us"} onClick={() => setShowMobileMenu(false)}>
            {l(dictionary, "about_us")}
          </Link>
          <Link to={"/organizers"} onClick={() => setShowMobileMenu(false)}>
            {l(dictionary, "organizers")}
          </Link>
          <Link to={"/contact"} onClick={() => setShowMobileMenu(false)}>
            {l(dictionary, "contact")}
          </Link>
          {user ? (
            <Button
              styles={{ width: "80%", fontSize: "1.2rem" }}
              buttonEvent={async () => await logout()}
            >
              {l(dictionary, "logout")}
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
                {l(dictionary, "login")}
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
                {l(dictionary, "register")}
              </Button>
            </>
          )}
        </div>

        <div className={styles["language-choose"]}>
          {showChooseLanguage && (
            <div className={styles["other-languages"]}>
              <div
                onClick={() => {
                  setShowChooseLanguage(false);
                  dispatch(setLang("hu"));
                }}
              >
                Magyar
              </div>
              <div
                onClick={() => {
                  setShowChooseLanguage(false);
                  dispatch(setLang("en"));
                }}
              >
                English
              </div>
              <div
                onClick={() => {
                  setShowChooseLanguage(false);
                  dispatch(setLang("de"));
                }}
              >
                Deutsch
              </div>
              <div
                onClick={() => {
                  setShowChooseLanguage(false);
                  dispatch(setLang("it"));
                }}
              >
                Italiano
              </div>
              <div
                onClick={() => {
                  setShowChooseLanguage(false);
                  dispatch(setLang("cz"));
                }}
              >
                Čeština
              </div>
              <div
                onClick={() => {
                  setShowChooseLanguage(false);
                  dispatch(setLang("ru"));
                }}
              >
                Русский
              </div>
              <div
                onClick={() => {
                  setShowChooseLanguage(false);
                  dispatch(setLang("jp"));
                }}
              >
                日本
              </div>
            </div>
          )}
          <div
            className={styles["chosen"]}
            onClick={() => setShowChooseLanguage(!showChooseLanguage)}
          >
            <span>
              {languages[localStorage.getItem("lang") || lang || "hu"]}
            </span>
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
