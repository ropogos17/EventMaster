import React from "react";
import styles from "./ProgressBar.module.css";

type ProgressBarProps = {
  value: number;
};

const ProgressBar: React.FC<ProgressBarProps> = ({ value }) => {
  value = value < 0 ? 0 : value > 100 ? 100 : value;
  return (
    <div className={styles["progress-bar"]}>
      <div
        className={styles["progress-value"]}
        style={{
          width: value + "%",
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
          }}
        ></div>
      </div>
    </div>
  );
};

export default ProgressBar;
