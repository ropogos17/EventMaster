import styles from "./Authentication.module.css";
import loginStyles from "./LoginPage.module.css";
import Button from "../../components/Button/Button.tsx";
import Input from "../../components/Input/Input.tsx";
import Title from "../../components/Title/Title.tsx";
import HamburgerIcon from "../../components/HamburgerIcon/HamburgerIcon.tsx";
import { FontAwesomeIcon } from "@fortawesome/react-fontawesome";
import {
  faFacebook,
  faGoogle,
  faMicrosoft,
} from "@fortawesome/free-brands-svg-icons";
import { FormEvent, useState } from "react";
import { axiosInstance } from "../../utils/axiosInstance.ts";
import { Link, useNavigate } from "react-router-dom";
import axios from "axios";
import { fetchUserProfile, setIsLoading } from "../../../store/user/slice";
import { useAppDispatch, useAppSelector } from "../../../store/hooks.ts";
import { enqueueSnackbar } from "notistack";
import { l } from "../../utils/translate.ts";

const LoginPage = () => {
  const { dictionary } = useAppSelector((state) => state.user);
  const [error, setError] = useState<string | null>(null);
  const [twoFaUserId, setTwoFaUserId] = useState<string | null>(null);
  const navigate = useNavigate();
  const dispatch = useAppDispatch();

  // Handles user login logic by submitting email and password to the server.
  // If two-factor authentication is required, it sets the user's ID for 2FA.
  // On success, it either redirects the user or shows an error if login fails.
  const login = async (e: FormEvent<HTMLFormElement>) => {
    e.preventDefault();
    setError(null);
    try {
      const formData = new FormData(e.currentTarget);
      const { email, password } = Object.fromEntries(
        formData.entries(),
      ) as Record<string, string>;

      const res = await axiosInstance.post("/api/auth/login", {
        Email: email,
        Password: password,
      });
      if (res.status === 200) {
        if (res.data?.type === "2fa_required") {
          setTwoFaUserId(res.data?.userId);
        } else {
          dispatch(fetchUserProfile());
          navigate("/");
        }
      }
    } catch (e) {
      if (axios.isAxiosError(e)) {
        setError(
          e?.status === 400
            ? l(dictionary, "email_not_registered")
            : l(dictionary, "wrong_password"),
        );
      } else {
        alert(l(dictionary, "other_error"));
      }
    }
  };

  // Handles the two-factor authentication (2FA) login process by verifying the 2FA code entered by the user.
  // If the code is valid, the user profile is fetched, and the user is redirected to the homepage.
  // If the code is invalid or there are errors, an appropriate message is displayed.
  const twoFaLogin = async (e: FormEvent<HTMLFormElement>) => {
    e.preventDefault();
    setError(null);
    try {
      const formData = new FormData(e.currentTarget);
      const { twoFaCode } = Object.fromEntries(formData.entries()) as Record<
        string,
        string
      >;

      if (twoFaCode.trim().length === 0) {
        setError(l(dictionary, "enter_code"));
        return;
      }

      dispatch(setIsLoading(true));

      const res = await axiosInstance.post("/api/2fa/verify-login", {
        userId: twoFaUserId,
        code: twoFaCode,
        rememberMe: true,
        rememberMachine: true,
      });

      if (res.status === 200) {
        setTwoFaUserId(null);
        dispatch(fetchUserProfile());
        navigate("/");
      }
    } catch (e) {
      if (axios.isAxiosError(e)) {
        setError(l(dictionary, e?.response?.data?.type));
      }
    }
    dispatch(setIsLoading(false));
  };

  // Initiates the login process with an external account (Google, Facebook, or Microsoft).
  // It opens a popup for the user to sign in and listens for a message containing the access token.
  // If the login is successful, a success message is displayed and the user is redirected to the homepage.
  // If the login fails, an error message specific to the provider is shown.
  const loginWithExternalAccount = (
    provider: "google" | "facebook" | "microsoft",
  ) => {
    const popup = window.open(
      `https://localhost:7204/api/auth/${provider}-signin`,
      "_blank",
      "width=600,height=600",
    );

    const messageListener = (event: MessageEvent) => {
      if (event.origin !== "https://localhost:7204") return;
      dispatch(setIsLoading(true));

      const { accessToken } = event.data as {
        accessToken?: string;
      };

      if (accessToken) {
        enqueueSnackbar(l(dictionary, "login_success"), {
          variant: "success",
          autoHideDuration: 5000,
        });
        popup?.close();
        dispatch(setIsLoading(false));
        navigate("/");
      } else {
        enqueueSnackbar(
          provider === "google"
            ? l(dictionary, "google_not_connected")
            : provider === "facebook"
              ? l(dictionary, "facebook_not_connected")
              : l(dictionary, "microsoft_not_connected"),
          {
            variant: "error",
            autoHideDuration: 5000,
          },
        );
        dispatch(setIsLoading(false));
      }

      window.removeEventListener("message", messageListener);
    };

    window.addEventListener("message", messageListener);
  };

  return (
    <div className={styles["container"]}>
      <div
        className={"layer"}
        style={{ backgroundColor: "var(--dark-blue)" }}
      ></div>
      <div className={styles["upper-triangle-container"]}>
        <div className={styles["upper-triangle"]}></div>
      </div>
      <div className={styles["hamburger-container"]}>
        <HamburgerIcon type={"not-header"} />
      </div>
      <div className={loginStyles["title-container"]}>
        <Title
          styles={{
            color: "var(--white)",
            fontSize: "1.7rem",
          }}
        >
          {l(dictionary, "login_title")}
        </Title>
        {error && <span className={styles["danger-text"]}>{error}</span>}
      </div>

      <div className={styles["login-form"]}>
        {!twoFaUserId ? (
          <>
            <form className={styles["form"]} onSubmit={login} method="POST">
              <div className={styles["form-group"]}>
                <label htmlFor="email" className={styles["form-label"]}>
                  {l(dictionary, "email")}
                </label>
                <Input
                  type="email"
                  name={"email"}
                  id="email"
                  styles={{
                    border: error ? "3px solid var(--red)" : "none",
                  }}
                  required={true}
                  onChange={() => {}}
                />
              </div>
              <div className={styles["form-group"]}>
                <label htmlFor="password" className={styles["form-label"]}>
                  {l(dictionary, "password")}
                </label>
                <Input
                  type="password"
                  id="password"
                  name={"password"}
                  styles={{
                    border: error ? "3px solid var(--red)" : "none",
                  }}
                  required={true}
                  onChange={() => {}}
                />
              </div>
              <Button
                type={"submit"}
                styles={{
                  color: "var(--white)",
                  fontSize: "1rem",
                  backgroundColor: "var(--cyan)",
                  margin: "40px 0",
                  width: "100%",
                }}
                buttonEvent={() => {}}
              >
                {l(dictionary, "login_title")}
              </Button>
            </form>

            <div className={loginStyles["flex-container"]}>
              <Button
                styles={{
                  backgroundColor: "var(--white)",
                  padding: "0.5rem",
                }}
                buttonEvent={() => {
                  loginWithExternalAccount("google");
                }}
              >
                <FontAwesomeIcon
                  icon={faGoogle}
                  style={{
                    fontSize: "1.5rem",
                    color: "var(--blue)",
                  }}
                />
              </Button>
              <Button
                styles={{
                  backgroundColor: "var(--white)",
                  padding: "0.5rem",
                  color: "var(--blue)",
                }}
                buttonEvent={() => {
                  loginWithExternalAccount("facebook");
                }}
              >
                <FontAwesomeIcon
                  icon={faFacebook}
                  style={{
                    fontSize: "1.5rem",
                  }}
                />
              </Button>
              <Button
                styles={{
                  backgroundColor: "var(--white)",
                  padding: "0.5rem",
                }}
                buttonEvent={() => {
                  loginWithExternalAccount("microsoft");
                }}
              >
                <FontAwesomeIcon
                  icon={faMicrosoft}
                  style={{
                    fontSize: "1.5rem",
                    color: "var(--blue)",
                  }}
                />
              </Button>
            </div>

            <div className={loginStyles["horizontal-line"]}></div>

            <Link to={"/auth/register"}>
              <Button
                styles={{
                  color: "var(--white)",
                  fontSize: "1rem",
                  backgroundColor: "var(--cyan)",
                  width: "100%",
                }}
                buttonEvent={() => {}}
              >
                {l(dictionary, "register_title")}
              </Button>
            </Link>
          </>
        ) : (
          <>
            <form className={styles["form"]} onSubmit={twoFaLogin}>
              <div className={styles["form-group"]}>
                <label htmlFor="twoFaCode" className={styles["form-label"]}>
                  {l(dictionary, "enter_auth_code")}
                </label>
                <Input
                  type="number"
                  name={"twoFaCode"}
                  id="twoFaCode"
                  styles={{
                    border: error ? "3px solid var(--red)" : "none",
                  }}
                  required={true}
                  onChange={() => {}}
                />
              </div>
              <Button
                type={"submit"}
                styles={{
                  color: "var(--white)",
                  fontSize: "1rem",
                  backgroundColor: "var(--cyan)",
                  width: "100%",
                }}
                buttonEvent={() => {}}
              >
                {l(dictionary, "login_button")}
              </Button>
            </form>
          </>
        )}
      </div>

      <div className={styles["lower-triangle-container"]}>
        <div className={styles["lower-triangle"]}></div>
      </div>
    </div>
  );
};

export default LoginPage;
