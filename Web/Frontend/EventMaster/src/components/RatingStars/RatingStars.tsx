import React from "react";
import styles from "./RatingStars.module.css";
import { FontAwesomeIcon } from "@fortawesome/react-fontawesome";
import {
  faStar as filledStar,
  faStarHalfAlt,
} from "@fortawesome/free-solid-svg-icons";
import { faStar as notFilledStar } from "@fortawesome/free-regular-svg-icons";

export type StarType = {
  rating: number;
};

const RatingStars: React.FC<StarType> = ({ rating }) => {
  let unfilledStars = 0;
  let filledStars = 0;
  let isLastStarHalf = false;

  //let testRating = 4.5;

  if (rating === -1) {
    unfilledStars = 5;
  } else {
    const roundedRating = Math.round(rating * 2) / 2;
    filledStars = Math.floor(roundedRating);
    isLastStarHalf = roundedRating % 1 === 0.5;
    unfilledStars = 5 - filledStars - (isLastStarHalf ? 1 : 0);
  }

  return (
    <div className={styles["stars"]}>
      {[...Array(filledStars)].map((_, i) => (
        <FontAwesomeIcon
          key={`full-${i}`}
          icon={filledStar}
          style={{
            color: "var(--yellow)",
            marginRight: "0.2rem",
          }}
        />
      ))}
      {isLastStarHalf && (
        <FontAwesomeIcon
          key="half"
          icon={faStarHalfAlt}
          style={{ marginRight: "0.2rem", color: "var(--yellow)" }}
        />
      )}
      {[...Array(unfilledStars)].map((_, i) => (
        <FontAwesomeIcon
          key={`empty-${i}`}
          icon={notFilledStar}
          style={{ marginRight: "0.2rem" }}
        />
      ))}
    </div>
  );
};

export default RatingStars;
