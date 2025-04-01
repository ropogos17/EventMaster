import styles from "./Contact.module.css";
import Title from "../../components/Title/Title.tsx";
import ContactInfos from "../../components/ContactInfos/ContactInfos.tsx";
import Input from "../../components/Input/Input.tsx";
import { FormEvent, useState } from "react";
import Textarea from "../../components/Textarea/Textarea.tsx";
import Button from "../../components/Button/Button.tsx";
import { axiosInstance } from "../../utils/axiosInstance.ts";
import { enqueueSnackbar } from "notistack";
import { setIsLoading } from "../../../store/user/slice.ts";
import { useAppDispatch } from "../../../store/hooks.ts";

type validationErrors = {
  name?: string;
  email?: string;
  message?: string;
};

const Contact = () => {
  const dispatch = useAppDispatch();
  const [validationErrors, setValidationErrors] =
    useState<validationErrors | null>(null);

  const onSubmit = async (e: FormEvent<HTMLFormElement>) => {
    e.preventDefault();
    const form = e.currentTarget;
    const formData = new FormData(e.currentTarget);
    const { name, email, message } = Object.fromEntries(
      formData.entries(),
    ) as Record<string, string>;

    // Checking empty fields
    const emptyFields = Array.from(formData.entries())
      .filter(([_, value]) => !value)
      .map(([key]) => key);

    if (emptyFields.length > 0) {
      setValidationErrors((prevErrors) => ({
        ...prevErrors,
        ...Object.fromEntries(
          emptyFields.map((field) => [field, "Minden mező megadása kötelező!"]),
        ),
      }));
      return;
    }

    // Checking email
    const emailRegex = /^[a-zA-Z0-9._%+-]+@[a-zA-Z0-9.-]+\.[a-zA-Z]{2,}$/;
    if (!emailRegex.test(email)) {
      setValidationErrors((prevErrors) => ({
        ...prevErrors,
        email: "Kérem rendes email címet adjon meg!",
      }));
    }

    if (!!validationErrors === false) {
      dispatch(setIsLoading(true));
      const res = await axiosInstance.post("/api/email", {
        Name: name,
        Email: email,
        Message: message,
      });
      if (res.status === 200) {
        form?.reset();
        enqueueSnackbar("Üzenet elküldése sikeres!", {
          variant: "success",
          autoHideDuration: 5000,
        });
      }
    }
    dispatch(setIsLoading(false));
  };

  return (
    <>
      <div className={styles["container"]}>
        <div className={styles["content"]}>
          <Title styles={{ fontSize: "1.8rem" }}>Kapcsolat</Title>
          <ContactInfos
            contactData={{
              email: "info@eventmaster.de",
              phoneNumber: "+49 157 3636 8182",
              location: "86150 Augsburg Rathaus Platz 2.",
            }}
          />
        </div>
      </div>
      <form className={styles["contact-form"]} onSubmit={onSubmit}>
        <div className={styles["content"]}>
          <div className={styles["form-group"]}>
            <h2>Üzenj nekünk!</h2>
          </div>
          <div className={styles["form-group"]}>
            <label htmlFor="name" className={styles["form-label"]}>
              Név
            </label>
            <Input
              type="text"
              name={"name"}
              id="name"
              styles={{
                border: validationErrors?.name
                  ? "3px solid var(--red)"
                  : "2px solid var(--dark-blue)",
              }}
              required={true}
              onChange={() => {}}
            />
            {validationErrors?.name && (
              <span className={styles["danger-text"]}>
                {validationErrors?.name}
              </span>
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
              styles={{
                border: validationErrors?.email
                  ? "3px solid var(--red)"
                  : "2px solid var(--dark-blue)",
              }}
              required={true}
              onChange={() => {}}
            />
            {validationErrors?.email && (
              <span className={styles["danger-text"]}>
                {validationErrors?.email}
              </span>
            )}
          </div>

          <div className={styles["form-group"]}>
            <label htmlFor="message" className={styles["form-label"]}>
              Üzenet
            </label>
            <Textarea
              name={"message"}
              id={"message"}
              onChange={() => {}}
              required={true}
              styles={{
                border: validationErrors?.message
                  ? "3px solid var(--red)"
                  : "2px solid var(--dark-blue)",
              }}
            />
            {validationErrors?.message && (
              <span className={styles["danger-text"]}>
                {validationErrors?.message}
              </span>
            )}
          </div>

          <div className={`${styles["form-group"]} ${styles["form-button"]}`}>
            <Button
              buttonEvent={() => {}}
              type={"submit"}
              styles={{
                backgroundColor: "var(--cyan)",
                color: "var(--white)",
                padding: "0.5rem 0.8rem",
              }}
            >
              Küldés
            </Button>
          </div>
        </div>
      </form>
    </>
  );
};

export default Contact;
