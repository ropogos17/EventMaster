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
import { Link } from "react-router-dom";

const LoginPage = () => {
  const [error, setError] = useState("");
  const login = async (e: FormEvent<HTMLFormElement>) => {
    e.preventDefault();
    try {
      const formData = new FormData(e.currentTarget);
      const { email, password } = Object.fromEntries(
        formData.entries(),
      ) as Record<string, string>;

      const res = await axiosInstance.post("/api/auth/login", {
        email,
        password,
      });
      if (res.status !== 200) {
        setError(res.data.message);
      } else {
        // TODO: Redirect to dashboard
      }
    } catch (e) {
      console.error(e);
    }
  };

  return (
    <>
      <div className={styles["upper-triangle-container"]}>
        <div className={styles["upper-triangle"]}></div>
      </div>
      <div className={styles["hamburger-container"]}>
        <HamburgerIcon event={() => {}} />
      </div>
      <Title
        styles={{
          color: "var(--white)",
          fontSize: "1.7rem",
        }}
      >
        Bejelentkezés
      </Title>

      <div className={styles["login-form"]}>
        <form onSubmit={login} method="POST">
          <div className={styles["form-group"]}>
            <label htmlFor="email" className={styles["form-label"]}>
              E-mail cím
            </label>
            <Input type="email" name={"email"} id="email" onChange={() => {}} />
          </div>
          <div className={styles["form-group"]}>
            <label htmlFor="password" className={styles["form-label"]}>
              Jelszó
            </label>
            <Input
              type="password"
              id="password"
              name={"password"}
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
            buttonEvent={() => {}}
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
            buttonEvent={() => {}}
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
            buttonEvent={() => {}}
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
      </div>

      <div className={styles["lower-triangle-container"]}>
        <div className={styles["lower-triangle"]}></div>
      </div>
    </>
  );
};

export default LoginPage;
