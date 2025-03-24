import { useAppDispatch, useAppSelector } from "../../../store/hooks.ts";
import { useNavigate, useParams } from "react-router-dom";
import { FormEvent, useEffect, useState } from "react";
import styles from "./Review.module.css";
import Title from "../../components/Title/Title.tsx";
import { FontAwesomeIcon } from "@fortawesome/react-fontawesome";
import { faStar } from "@fortawesome/free-solid-svg-icons";
import { faStar as notFilledStar } from "@fortawesome/free-regular-svg-icons";
import Textarea from "../../components/Textarea/Textarea.tsx";
import Button from "../../components/Button/Button.tsx";
import axios from "axios";
import { enqueueSnackbar } from "notistack";
import { axiosInstance } from "../../utils/axiosInstance.ts";
import { fetchEvents } from "../../../store/events/slice.ts";
import {
  fetchDetailedUserData,
  fetchUserProfile,
} from "../../../store/user/slice.ts";

const Review = () => {
  const navigate = useNavigate();
  const dispatch = useAppDispatch();
  const { user, accessToken } = useAppSelector((state) => state.user);
  const { events } = useAppSelector((state) => state.events);
  const [rating, setRating] = useState(5);
  const [textAreaLength, setTextAreLength] = useState<number>(0);
  const { id } = useParams();
  const event = events?.signedEvents.find(
    (event) => event.id === parseInt(id ?? ""),
  );

  useEffect(() => {
    if (!event || event?.hasReviewed) {
      navigate("/");
    }
  }, [event]);

  const submitReview = async (e: FormEvent<HTMLFormElement>) => {
    e.preventDefault();
    try {
      const formData = new FormData(e.currentTarget);
      const { review } = Object.fromEntries(formData.entries()) as Record<
        string,
        string
      >;
      if (textAreaLength > 500) {
        enqueueSnackbar(
          "Az értékelés hossza nem haladhatja meg az 500 karaktert!",
          {
            variant: "error",
            autoHideDuration: 5000,
          },
        );
        return;
      }
      if (textAreaLength === 0) {
        enqueueSnackbar("Üres véleményt nem adhat le!", {
          variant: "error",
          autoHideDuration: 5000,
        });
        return;
      }

      const res = await axiosInstance.post(
        `/api/client/event/${event?.id}/review`,
        {
          rating,
          comment: review,
        },
        {
          headers: {
            Authorization: `Bearer ${accessToken}`,
          },
        },
      );
      if (res.status === 200) {
        enqueueSnackbar("Köszönjük véleményét!", {
          variant: "success",
          autoHideDuration: 5000,
        });
        if (accessToken) {
          dispatch(fetchEvents({ accessToken, role: user?.role || "" }));
          dispatch(fetchUserProfile(accessToken));
          dispatch(
            fetchDetailedUserData({ accessToken, role: user?.role || "" }),
          );
        }
        navigate("/");
      }
    } catch (e) {
      if (axios.isAxiosError(e)) {
        if (e.status === 401) {
          navigate("/auth/login");
          dispatch({ type: "LOGOUT" });
        }
      }
    }
  };

  return (
    <div className={styles["container"]}>
      <Title styles={{ margin: "2rem 0 0 0" }}>Értékelés</Title>
      <div className={styles["section"]}>
        <div className={styles["item"]}>
          <span className={styles["label"]}>Esemény neve:</span> {event?.name}
        </div>
        <div className={styles["item"]}>
          <span className={styles["label"]}>Esemény dátuma:</span>{" "}
          {new Date(event?.topData?.date || "").toLocaleDateString()} (
          {Math.floor(
            (new Date().getTime() -
              new Date(event?.topData?.date || 0).getTime()) /
              (1000 * 60 * 60 * 24),
          )}{" "}
          napja)
        </div>
      </div>
      <div className={`${styles["section"]} ${styles["stars"]}`}>
        {[1, 2, 3, 4, 5].map((number) => (
          <FontAwesomeIcon
            key={number}
            icon={number <= rating ? faStar : notFilledStar}
            className={styles["star"]}
            onClick={() => setRating(number)}
          />
        ))}
      </div>
      <form
        className={`${styles["section"]} ${styles["form"]}`}
        onSubmit={submitReview}
      >
        <label htmlFor={"review"} className={styles["review-label"]}>
          Vélemény:
        </label>
        <Textarea
          id={"review"}
          name={"review"}
          required={true}
          maxLength={500}
          onChange={(e) => {
            if (e) setTextAreLength(e.target.value.length);
          }}
        />
        <div
          className={styles["length"]}
          style={{
            color: textAreaLength > 500 ? "var(--red)" : "var(--black)",
          }}
        >
          {textAreaLength} / 500
        </div>
        <div className={styles["button"]}>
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
      </form>
    </div>
  );
};

export default Review;
