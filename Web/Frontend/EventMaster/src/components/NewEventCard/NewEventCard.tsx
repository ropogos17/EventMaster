import React, { SetStateAction } from "react";
import styles from "./NewEventCard.module.css";
import { NewEventTemplate } from "../../pages/NewEvent/NewEvent.tsx";
import { faChevronRight } from "@fortawesome/free-solid-svg-icons";
import { FontAwesomeIcon } from "@fortawesome/react-fontawesome";

type NewEventCardProps = {
  type: "Empty" | "NotEmpty";
  name: string;
  description?: string;
  template: NewEventTemplate;
  setChosenTemplate: React.Dispatch<SetStateAction<NewEventTemplate | null>>;
};

const NewEventCard: React.FC<NewEventCardProps> = ({
  type,
  name,
  description,
  template,
  setChosenTemplate,
}) => {
  return (
    <div
      className={styles["new-event-card"]}
      style={{
        backgroundColor:
          type === "NotEmpty" ? "var(--dark-blue)" : "var(--teal)",
        cursor: "pointer",
      }}
      onClick={() => setChosenTemplate(template)}
    >
      <div className={styles["content"]}>
        <h3 className={styles["name"]}>{name}</h3>
        <p className={styles["description"]}>{description}</p>
      </div>
      <div>
        <FontAwesomeIcon icon={faChevronRight} className={styles["arrow"]} />
      </div>
    </div>
  );
};

export default NewEventCard;
