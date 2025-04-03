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
  setIsLoading,
} from "../../../store/user/slice.ts";
import { l } from "../../utils/translate.ts";

const Review = () => {
  const navigate = useNavigate();
  const dispatch = useAppDispatch();
  const { user, dictionary } = useAppSelector((state) => state.user);
  const { events } = useAppSelector((state) => state.events);
  const [rating, setRating] = useState(5);
  const [textAreaLength, setTextAreLength] = useState<number>(0);
  const { id } = useParams();
  const event = events?.signedEvents.find(
    (event) => event.id === parseInt(id ?? ""),
  );

  // Checks if the event is undefined or if the event has already been reviewed.
  // If either condition is true, it redirects the user to the homepage.
  useEffect(() => {
    if (!event || event?.hasReviewed) {
      navigate("/");
    }
  }, [event]);

  // Validates and submits a review, updates data on success, handles errors, and manages loading state.
  const submitReview = async (e: FormEvent<HTMLFormElement>) => {
    e.preventDefault();
    try {
      const formData = new FormData(e.currentTarget);
      const { review } = Object.fromEntries(formData.entries()) as Record<
        string,
        string
      >;
      if (textAreaLength > 500) {
        enqueueSnackbar(l(dictionary, "review_length"), {
          variant: "error",
          autoHideDuration: 5000,
        });
        return;
      }
      if (textAreaLength === 0) {
        enqueueSnackbar(l(dictionary, "empty_review"), {
          variant: "error",
          autoHideDuration: 5000,
        });
        return;
      }

      dispatch(setIsLoading(true));

      const res = await axiosInstance.post(
        `/api/client/event/${event?.id}/review`,
        {
          rating,
          comment: review,
        },
      );
      if (res.status === 200) {
        enqueueSnackbar(l(dictionary, "thanks_for_review"), {
          variant: "success",
          autoHideDuration: 5000,
        });
        dispatch(fetchEvents({ role: user?.role || "" }));
        dispatch(fetchUserProfile());
        dispatch(fetchDetailedUserData({ role: user?.role || "" }));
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

    dispatch(setIsLoading(false));
  };

  return (
    <div className={styles["container"]}>
      <Title styles={{ margin: "2rem 0 0 0" }}>{l(dictionary, "rating")}</Title>
      <div className={styles["section"]}>
        <div className={styles["item"]}>
          <span className={styles["label"]}>
            {l(dictionary, "event_name_review")}
          </span>{" "}
          {event?.name}
        </div>
        <div className={styles["item"]}>
          <span className={styles["label"]}>
            {l(dictionary, "event_date_colon")}
          </span>{" "}
          {new Date(event?.topData?.date || "").toLocaleDateString()} (
          {l(dictionary, "days_ago").replace(
            "%",
            Math.floor(
              (new Date().getTime() -
                new Date(event?.topData?.date || 0).getTime()) /
                (1000 * 60 * 60 * 24),
            ).toString(),
          )}
          )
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
          {l(dictionary, "review_text")}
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
            {l(dictionary, "send")}
          </Button>
        </div>
      </form>
    </div>
  );
};

export default Review;
