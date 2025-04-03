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
import { Link, useNavigate } from "react-router-dom";
import { enqueueSnackbar } from "notistack";
import { setIsLoading } from "../../../store/user/slice.ts";
import { useAppDispatch, useAppSelector } from "../../../store/hooks.ts";
import { l } from "../../utils/translate.ts";

type ValidationErrorType = {
  name?: string;
  email?: string;
  accountType?: string;
  password?: string;
  passwordRepeat?: string;
  license?: string;
};

const RegistrationPage = () => {
  const dispatch = useAppDispatch();
  const [errors, setErrors] = useState<ValidationErrorType | null>(null);
  const navigate = useNavigate();
  const { dictionary, lang } = useAppSelector((state) => state.user);

  // Handles the user registration process. It performs validation checks on the form fields,
  // including name, email, account type, password, and license agreement.
  // If any validation fails, it sets appropriate error messages. If everything is valid,
  // it sends the registration data to the backend. On success, it displays a success message
  // and redirects the user to the login page.
  const register = async (e: FormEvent<HTMLFormElement>) => {
    e.preventDefault();
    try {
      setErrors(null);
      const formData = new FormData(e.currentTarget);
      const { name, email, accountType, password, passwordRepeat } =
        Object.fromEntries(formData.entries()) as Record<string, string>;

      const isLicenseChecked = e.currentTarget.license.checked;

      // Checking empty fields
      const emptyFields = Array.from(formData.entries())
        .filter(([key, value]) => !value && key !== "license")
        .map(([key]) => key);

      if (emptyFields.length > 0) {
        setErrors((prevErrors) => ({
          ...prevErrors,
          ...Object.fromEntries(
            emptyFields.map((field) => [
              field,
              l(dictionary, "all_fields_mandatory"),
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
          email: l(dictionary, "enter_valid_email"),
        }));
      }

      // Checking password
      const passwordRegex =
        /^(?=.*[a-z])(?=.*[A-Z])(?=.*\d)(?=.*[\W_])[A-Za-z\d\W_]{6,20}$/;
      if (!passwordRegex.test(password)) {
        setErrors((prevErrors) => ({
          ...prevErrors,
          password: l(dictionary, "password_requirements"),
        }));
      } else if (password !== passwordRepeat) {
        setErrors((prevErrors) => ({
          ...prevErrors,
          password: l(dictionary, "passwords_mismatch"),
          passwordRepeat: l(dictionary, "passwords_mismatch"),
        }));
      }

      // Checking license
      if (!isLicenseChecked) {
        setErrors((prevErrors) => ({
          ...prevErrors,
          license: l(dictionary, "accept_terms"),
        }));
      }

      if (!!errors === false) {
        dispatch(setIsLoading(true));
        const res = await axiosInstance.post("/api/auth/register", {
          Username: name,
          Email: email,
          Role: accountType,
          Password: password,
          Language: lang,
        });
        if (res.status === 200) {
          enqueueSnackbar(l(dictionary, "registration_successfully_sent"), {
            variant: "info",
            autoHideDuration: 5000,
          });
          navigate("/auth/login");
        }
      }
    } catch (e) {
      if (axios.isAxiosError(e) && e?.status === 400) {
        switch (e?.response?.data?.type) {
          case "email_in_use":
            setErrors((prevErrors) => ({
              ...prevErrors,
              email: l(dictionary, e?.response?.data?.type),
            }));
            break;
          case "role_not_exist":
            setErrors((prevErrors) => ({
              ...prevErrors,
              accountType: l(dictionary, e?.response?.data?.type),
            }));
            break;
          case "username_spaces":
            setErrors((prevErrors) => ({
              ...prevErrors,
              name: l(dictionary, e?.response?.data?.type),
            }));
            break;
        }
      } else {
        console.log(e);
        enqueueSnackbar(l(dictionary, "other_error"), {
          variant: "error",
          autoHideDuration: 5000,
        });
      }
    }
    dispatch(setIsLoading(false));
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
        {l(dictionary, "register")}
      </Title>

      <div className={styles["login-form"]}>
        <form onSubmit={register} method="POST">
          <div className={styles["form-group"]}>
            <label htmlFor="name" className={styles["form-label"]}>
              {l(dictionary, "name")}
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
              {l(dictionary, "email")}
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
              {l(dictionary, "account_type")}
            </label>
            <Select
              id={"accountType"}
              name={"accountType"}
              options={[
                {
                  id: "Client",
                  value: l(dictionary, "customer"),
                },
                {
                  id: "Organizer",
                  value: l(dictionary, "organizer"),
                },
              ]}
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
              required={true}
              onChange={() => {}}
              styles={{
                border: errors?.password ? "3px solid var(--red)" : "none",
              }}
            />
            {errors?.password && (
              <span className={styles["danger-text"]}>{errors?.password}</span>
            )}
          </div>
          <div className={styles["form-group"]}>
            <label htmlFor="passwordRepeat" className={styles["form-label"]}>
              {l(dictionary, "password_again")}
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
                <Link to={"/terms-and-conditions"}>
                  {l(dictionary, "accept_terms_checkbox")}
                </Link>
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
            {l(dictionary, "register_title")}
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
