import { FontAwesomeIcon } from "@fortawesome/react-fontawesome";
import { faStar } from "@fortawesome/free-solid-svg-icons";
import { faStar as faEmptyStar } from "@fortawesome/free-regular-svg-icons";
import styles from "./HomeReviewCard.module.css";
import { useEffect, useState } from "react";
import { useAppSelector } from "../../../store/hooks.ts";
import { l } from "../../utils/translate.ts";

interface Review {
  name: string;
  rating: number;
  text: string;
}

const HomeReviewCard: React.FC = () => {
  const { dictionary } = useAppSelector((state) => state.user);

  const reviews: Review[] = [
    {
      name: "Fehér Anettka",
      rating: 5,
      text: l(dictionary, "testimonial_1") || "",
    },
    {
      name: "János Kovács",
      rating: 5,
      text: l(dictionary, "testimonial_2") || "",
    },
    {
      name: "Katalin Nagy",
      rating: 4,
      text: l(dictionary, "testimonial_3") || "",
    },
    {
      name: "Péter Szabó",
      rating: 5,
      text: l(dictionary, "testimonial_4") || "",
    },
    {
      name: "Éva Molnár",
      rating: 5,
      text: l(dictionary, "testimonial_5") || "",
    },
  ];

  const [currentIndex, setCurrentIndex] = useState(0);

  // Automatically cycles through reviews every 5 seconds, updating the current index.
  useEffect(() => {
    const interval = setInterval(() => {
      setCurrentIndex((prevIndex) => (prevIndex + 1) % reviews.length);
    }, 5000);

    return () => clearInterval(interval);
  }, [reviews.length]);

  // Renders a 5-star rating, filled stars based on the rating value, and empty stars for the remainder.
  const renderStars = (rating: number) => {
    return Array(5)
      .fill(0)
      .map((_, i) => (
        <span key={i} className={styles["star"]}>
          {i < rating ? (
            <FontAwesomeIcon icon={faStar} />
          ) : (
            <FontAwesomeIcon icon={faEmptyStar} />
          )}
        </span>
      ));
  };

  // Returns the index of the previous review, ensuring it loops back to the last review if at the start.
  const getPrevIndex = () => {
    return (currentIndex - 1 + reviews.length) % reviews.length;
  };

  // Returns the index of the next review, ensuring it loops back to the first review if at the end.
  const getNextIndex = () => {
    return (currentIndex + 1) % reviews.length;
  };

  // Updates the current review index when a navigation button is clicked and applies the active class to the button.
  const setCurrentBtnIndex = (
    e: React.MouseEvent<HTMLButtonElement, MouseEvent>,
    index: number,
  ) => {
    (e.target as HTMLButtonElement).className = styles["nav-dot"];
    setCurrentIndex(index);
  };

  return (
    <div className={styles["home-review-card"]}>
      <div className={styles["home-review-card-wrapper"]}>
        {/* Previous Card (visible at the edge) */}
        <div className={styles["home-review-card-item"]}>
          <div className={`${styles["review-card"]} ${styles["current-card"]}`}>
            <h2 className={styles["review-name"]}>
              {reviews[getPrevIndex()].name}
            </h2>
            <div className={styles["rating-container"]}>
              {renderStars(reviews[getPrevIndex()].rating)}
            </div>
            <p className={styles["review-text"]}>
              {reviews[getPrevIndex()].text}
            </p>
          </div>
        </div>

        {/* Current Card */}
        <div className={styles["home-review-card-item"]}>
          <div className={`${styles["review-card"]} ${styles["current-card"]}`}>
            <h2 className={styles["review-name"]}>
              {reviews[currentIndex].name}
            </h2>
            <div className={styles["rating-container"]}>
              {renderStars(reviews[currentIndex].rating)}
            </div>
            <p className={styles["review-text"]}>
              {reviews[currentIndex].text}
            </p>
          </div>
        </div>

        {/* Next Card (visible at the edge) */}
        <div className={styles["home-review-card-item"]}>
          <div className={`${styles["review-card"]} ${styles["current-card"]}`}>
            <h2 className={styles["review-name"]}>
              {reviews[getNextIndex()].name}
            </h2>
            <div className={styles["rating-container"]}>
              {renderStars(reviews[getNextIndex()].rating)}
            </div>
            <p className={styles["review-text"]}>
              {reviews[getNextIndex()].text}
            </p>
          </div>
        </div>
      </div>

      <div className={styles["navigation-dots"]}>
        {reviews.map((_, index) => (
          <button
            key={index}
            className={`${styles[`nav-dot`]} ${styles[`${index === currentIndex ? "selected" : ""}`]}`}
            onClick={(e) => setCurrentBtnIndex(e, index)}
            aria-label={`Go to review ${index + 1}`}
          />
        ))}
      </div>
    </div>
  );
};

export default HomeReviewCard;
