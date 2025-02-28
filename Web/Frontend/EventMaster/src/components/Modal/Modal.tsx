import React from "react";
import styles from "./Modal.module.css";
import Title from "../Title/Title.tsx";
import { FontAwesomeIcon } from "@fortawesome/react-fontawesome";
import { faChevronLeft } from "@fortawesome/free-solid-svg-icons";

type ModalProps = {
  title: string;
  type: string;
  modalRef: React.RefObject<HTMLDialogElement>;
  children?: React.ReactNode;
};

const Modal: React.FC<ModalProps> = ({ title, type, modalRef, children }) => {
  return (
    <dialog
      ref={modalRef}
      className={styles["modal"]}
      style={{
        backgroundColor:
          type === "bookedEvent"
            ? "var(--light-blue)ECFF"
            : type === "pendingEvent"
              ? "var(--light-green)D9"
              : "var(--pale-green)3DC",
      }}
    >
      <header>
        <FontAwesomeIcon
          icon={faChevronLeft}
          className={styles["back-icon"]}
          style={{
            color:
              type === "pendingEvent"
                ? "var(--dark-green)"
                : "var(--dark-blue)",
          }}
          onClick={() => modalRef.current?.close()}
        />
        <div className={styles["title"]}>
          <Title styles={{ margin: "0px", fontSize: "18px" }}>{title}</Title>
        </div>
      </header>
      {children}
    </dialog>
  );
};

export default Modal;
