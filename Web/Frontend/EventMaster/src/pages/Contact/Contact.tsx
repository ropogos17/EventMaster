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
import { useAppDispatch, useAppSelector } from "../../../store/hooks.ts";
import { l } from "../../utils/translate.ts";

type validationErrors = {
  name?: string;
  email?: string;
  message?: string;
};

const Contact = () => {
  const { dictionary } = useAppSelector((state) => state.user);
  const dispatch = useAppDispatch();
  const [validationErrors, setValidationErrors] =
    useState<validationErrors | null>(null);

  // The onSubmit function handles form submission for sending an email. It validates the form fields, ensuring that none are empty and that the email is correctly formatted. If the validation passes, it sends the form data to the server and shows a success message.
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
      setValidationErrors((prevErrors) => ({
        ...prevErrors,
        email: l(dictionary, "enter_valid_email"),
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
        enqueueSnackbar(l(dictionary, "message_sent_success"), {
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
          <Title styles={{ fontSize: "1.8rem" }}>
            {l(dictionary, "contact")}
          </Title>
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
            <h2>{l(dictionary, "message_us")}</h2>
          </div>
          <div className={styles["form-group"]}>
            <label htmlFor="name" className={styles["form-label"]}>
              {l(dictionary, "name")}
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
              {l(dictionary, "email")}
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
              {l(dictionary, "message")}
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
              {l(dictionary, "send")}
            </Button>
          </div>
        </div>
      </form>
    </>
  );
};

export default Contact;
