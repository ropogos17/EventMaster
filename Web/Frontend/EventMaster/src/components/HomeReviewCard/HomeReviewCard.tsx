import { FontAwesomeIcon } from "@fortawesome/react-fontawesome";
import { faStar } from "@fortawesome/free-solid-svg-icons";
import { faStar as faEmptyStar } from "@fortawesome/free-regular-svg-icons";
import styles from "./HomeReviewCard.module.css";
import { useEffect, useState } from "react";

interface Review {
  name: string;
  rating: number;
  text: string;
}

const HomeReviewCard: React.FC = () => {
  const reviews: Review[] = [
    {
      name: "Fehér Anettka",
      rating: 5,
      text: "Kreatív és izgalmas programok, tökéletes hangulat, profi és figyelmes csapat. Ha emlékezetes bulit szeretnél, válaszd őket!",
    },
    {
      name: "János Kovács",
      rating: 5,
      text: "Fantasztikus élmény volt! A csapat minden részletre odafigyelt és tökéletes eseményt szerveztek számunkra.",
    },
    {
      name: "Katalin Nagy",
      rating: 4,
      text: "Nagyon elégedett voltam a szolgáltatással. Profi csapat, remek ötletek, csak ajánlani tudom mindenkinek!",
    },
    {
      name: "Péter Szabó",
      rating: 5,
      text: "Szuper hangulat, remek szervezés. Köszönjük a felejthetetlen élményt!",
    },
    {
      name: "Éva Molnár",
      rating: 5,
      text: "Minden várakozásunkat felülmúlta! Tökéletes volt minden pillanat az elejétől a végéig.",
    },
  ];

  const [currentIndex, setCurrentIndex] = useState(0);

  useEffect(() => {
    const interval = setInterval(() => {
      setCurrentIndex((prevIndex) => (prevIndex + 1) % reviews.length);
    }, 5000);

    return () => clearInterval(interval);
  }, [reviews.length]);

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

  const getPrevIndex = () => {
    return (currentIndex - 1 + reviews.length) % reviews.length;
  };

  const getNextIndex = () => {
    return (currentIndex + 1) % reviews.length;
  };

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
