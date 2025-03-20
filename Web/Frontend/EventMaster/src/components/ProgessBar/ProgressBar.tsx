import React from "react";
import styles from "./ProgressBar.module.css";

type ProgressBarProps = {
  value: number;
  isEventInProgress: boolean;
};

const ProgressBar: React.FC<ProgressBarProps> = ({
  value,
  isEventInProgress,
}) => {
  value = value < 0 ? 0 : value > 100 ? 100 : value;
  return (
    <div className={styles["progress-bar"]}>
      <div
        className={styles["progress-value"]}
        style={{
          width: value + "%",
          color: isEventInProgress ? "var(--blue)" : "var(--dark-green)",
        }}
      >
        {value}%
      </div>
      <div className={styles["progress-line"]}>
        <div
          className={styles["progress-line-value"]}
          style={{
            width: value + "%",
            borderRadius: value === 100 ? "15px" : "15px 0 0 15px",
            backgroundColor: isEventInProgress
              ? "var(--blue)"
              : "var(--dark-green)",
          }}
        ></div>
      </div>
    </div>
  );
};

export default ProgressBar;
