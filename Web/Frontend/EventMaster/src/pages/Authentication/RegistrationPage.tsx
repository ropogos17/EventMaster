import styles from "./Authentication.module.css";
import registrationStyles from "./Registration.module.css";
import Button from "../../components/Button/Button.tsx";
import Input from "../../components/Input/Input.tsx";
import Title from "../../components/Title/Title.tsx";
import HamburgerIcon from "../../components/HamburgerIcon/HamburgerIcon.tsx";
import { FormEvent, useState } from "react";
import { axiosInstance } from "../../utils/axiosInstance.ts";
import Select from "../../components/Select/Select.tsx";
import axios from "axios";
import { useNavigate } from "react-router-dom";
import { useAppDispatch } from "../../../store/hooks.ts";
import { login as userLogin, setUser } from "../../../store/user/slice.ts";

type ValidationErrorType = {
  name?: string;
  email?: string;
  accountType?: string;
  password?: string;
  passwordRepeat?: string;
  license?: string;
};

const RegistrationPage = () => {
  const [errors, setErrors] = useState<ValidationErrorType | null>(null);
  const navigate = useNavigate();
  const dispatch = useAppDispatch();

  const register = async (e: FormEvent<HTMLFormElement>) => {
    e.preventDefault();
    try {
      setErrors(null);
      const formData = new FormData(e.currentTarget);
      const { name, email, accountType, password, passwordRepeat, license } =
        Object.fromEntries(formData.entries()) as Record<string, string>;

      // Checking empty fields
      const emptyFields = Array.from(formData.entries())
        .filter(([_, value]) => !value)
        .map(([key]) => key);

      if (emptyFields.length > 0) {
        setErrors((prevErrors) => ({
          ...prevErrors,
          ...Object.fromEntries(
            emptyFields.map((field) => [
              field,
              "Minden mező megadása kötelező!",
            ]),
          ),
        }));
        return;
      }

      // Checking email
      const emailRegex = /^[a-zA-Z0-9._%+-]+@[a-zA-Z0-9.-]+\.[a-zA-Z]{2,}$/;
      if (!emailRegex.test(email)) {
        setErrors((prevErrors) => ({
          ...prevErrors,
          email: "Kérem rendes email címet adjon meg!",
        }));
      }

      // Checking password
      const passwordRegex =
        /^(?=.*[a-z])(?=.*[A-Z])(?=.*\d)(?=.*[\W_])[A-Za-z\d\W_]{6,20}$/;
      if (!passwordRegex.test(password)) {
        setErrors((prevErrors) => ({
          ...prevErrors,
          password:
            "A jelszónak 6 és 20 karakter között kell lennie, és tartalmaznia kell legalább egy kisbetűt, egy nagybetűt, egy számot és egy speciális karaktert.",
        }));
      } else if (password !== passwordRepeat) {
        setErrors((prevErrors) => ({
          ...prevErrors,
          password: "A két jelszó nem egyezik!",
          passwordRepeat: "A két jelszó nem egyezik!",
        }));
      }

      // Checking license
      if (!license) {
        setErrors((prevErrors) => ({
          ...prevErrors,
          license: "Kérem fogadja el az ÁSZF-t!",
        }));
      }

      if (!!errors === false) {
        const res = await axiosInstance.post("/api/auth/register", {
          Username: name,
          Email: email,
          Role: accountType,
          Password: password,
        });
        console.log(res);
        if (res.status === 200) {
          dispatch(userLogin(res?.data?.accessToken));

          const userRes = await axiosInstance.get("/api/user/profile", {
            headers: {
              Authorization: `Bearer ${res?.data?.accessToken}`,
            },
          });
          dispatch(
            setUser({ ...userRes?.data?.user, role: userRes?.data?.role[0] }),
          );

          navigate("/");
        }
      }
    } catch (e) {
      if (axios.isAxiosError(e) && e?.status === 400) {
        switch (e?.response?.data?.type) {
          case "EmailError":
            setErrors((prevErrors) => ({
              ...prevErrors,
              email: "Az alábbi e-mail címmel már regisztráltak!",
            }));
            break;
          case "InvalidError":
            setErrors((prevErrors) => ({
              ...prevErrors,
              accountType: "Ilyen szerepkör nem létezik!",
            }));
            break;
          case "UserSpaceError":
            setErrors((prevErrors) => ({
              ...prevErrors,
              name: "A név nem tartalmazhat két szóközt!",
            }));
            break;
        }
      } else {
        console.log(e);
        alert("Egyéb hiba történt!");
      }
    }
  };

  return (
    <>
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
      <Title
        styles={{
          color: "var(--white)",
          fontSize: "1.7rem",
        }}
      >
        Regisztráció
      </Title>

      <div className={styles["login-form"]}>
        <form onSubmit={register} method="POST">
          <div className={styles["form-group"]}>
            <label htmlFor="name" className={styles["form-label"]}>
              Név
            </label>
            <Input
              type="text"
              name={"name"}
              id="name"
              onChange={() => {}}
              required={true}
              styles={{
                border: errors?.name ? "3px solid var(--red)" : "none",
              }}
            />
            {errors?.name && (
              <span className={styles["danger-text"]}>{errors?.name}</span>
            )}
          </div>
          <div className={styles["form-group"]}>
            <label htmlFor="email" className={styles["form-label"]}>
              E-mail cím
            </label>
            <Input
              type="email"
              name={"email"}
              id="email"
              onChange={() => {}}
              required={true}
              styles={{
                border: errors?.email ? "3px solid var(--red)" : "none",
              }}
            />
            {errors?.email && (
              <span className={styles["danger-text"]}>{errors?.email}</span>
            )}
          </div>
          <div className={styles["form-group"]}>
            <label htmlFor="accountType" className={styles["form-label"]}>
              Fiók típusa
            </label>
            <Select
              id={"accountType"}
              name={"accountType"}
              options={[
                {
                  id: "client",
                  value: "Ügyfél",
                },
                {
                  id: "organizer",
                  value: "Szervező",
                },
              ]}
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
              required={true}
              onChange={() => {}}
              styles={{
                border: errors?.password ? "3px solid var(--red)" : "none",
              }}
            />
            {errors?.name && (
              <span className={styles["danger-text"]}>{errors?.password}</span>
            )}
          </div>
          <div className={styles["form-group"]}>
            <label htmlFor="passwordRepeat" className={styles["form-label"]}>
              Jelszó újra
            </label>
            <Input
              type="password"
              id="passwordRepeat"
              name={"passwordRepeat"}
              required={true}
              onChange={() => {}}
              styles={{
                border: errors?.passwordRepeat
                  ? "3px solid var(--red)"
                  : "none",
              }}
            />
            {errors?.passwordRepeat && (
              <span className={styles["danger-text"]}>
                {errors?.passwordRepeat}
              </span>
            )}
          </div>
          <div className={styles["form-group"]}>
            <div className={registrationStyles["license-container"]}>
              <Input
                type={"checkbox"}
                id={"license"}
                name={"license"}
                styles={{
                  width: "19px",
                  height: "19px",
                  border: errors?.license ? "3px solid var(--red)" : "none",
                }}
                required={true}
                onChange={() => {}}
              />
              <label htmlFor="license" className={styles["form-label"]}>
                Elfogadom az ÁSZF-et
              </label>
            </div>
            {errors?.license && (
              <span className={styles["danger-text"]}>{errors?.license}</span>
            )}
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
            Regisztráció
          </Button>
        </form>
      </div>

      <div className={styles["lower-triangle-container"]}>
        <div className={styles["lower-triangle"]}></div>
      </div>
    </>
  );
};

export default RegistrationPage;
