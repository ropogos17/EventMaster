import React from "react";
import styles from "./ReviewCard.module.css";
import RatingStars from "../RatingStars/RatingStars.tsx";

type ReviewCardProps = {
  id?: number;
  userName: string;
  ratingValue: number;
  comment: string;
  createdAt?: Date;
};

const ReviewCard: React.FC<ReviewCardProps> = ({
  userName,
  ratingValue,
  comment,
}) => {
  return (
    <div className={styles["review"]}>
      <div className={styles["review-header"]}>
        <span className={styles["review-username"]}>{userName}</span>
        <RatingStars rating={ratingValue} />
      </div>
      <p className={styles["review-text"]}>{comment}</p>
    </div>
  );
};

export default ReviewCard;
