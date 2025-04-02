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
import { useAppDispatch } from "../../../store/hooks.ts";
import { enqueueSnackbar } from "notistack";

const LoginPage = () => {
  const [error, setError] = useState<string | null>(null);
  const [twoFaUserId, setTwoFaUserId] = useState<string | null>(null);
  const navigate = useNavigate();
  const dispatch = useAppDispatch();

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
        if (res.data?.type === "TwoFactorAuth") {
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
            ? "Az alábbi e-mail címmel nincs fiók regisztrálva!"
            : "Hibás  jelszó!",
        );
      } else {
        alert("Egyéb hiba történt!");
      }
    }
  };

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
        setError("Kérem adja meg a kódot!");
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
        setError(e?.response?.data?.message);
      }
    }
    dispatch(setIsLoading(false));
  };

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
        enqueueSnackbar("Sikeres bejelentkezés!", {
          variant: "success",
          autoHideDuration: 5000,
        });
        popup?.close();
        dispatch(setIsLoading(false));
        navigate("/");
      } else {
        enqueueSnackbar(
          `A ${provider.charAt(0).toUpperCase()}${provider.slice(1)} nincs összekötve egy külső fiókkal sem!`,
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
          Bejelentkezés
        </Title>
        {error && <span className={styles["danger-text"]}>{error}</span>}
      </div>

      <div className={styles["login-form"]}>
        {!twoFaUserId ? (
          <>
            <form className={styles["form"]} onSubmit={login} method="POST">
              <div className={styles["form-group"]}>
                <label htmlFor="email" className={styles["form-label"]}>
                  E-mail cím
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
                  Jelszó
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
                Bejelentkezés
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
                Regisztráció
              </Button>
            </Link>
          </>
        ) : (
          <>
            <form className={styles["form"]} onSubmit={twoFaLogin}>
              <div className={styles["form-group"]}>
                <label htmlFor="twoFaCode" className={styles["form-label"]}>
                  A bejelentkezéshez írja be a 6 számjegyű kódot az autentikátor
                  alkalmazásból!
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
                Belépés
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
