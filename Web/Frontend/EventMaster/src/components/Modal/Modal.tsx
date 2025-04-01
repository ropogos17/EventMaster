import React from "react";
import styles from "./Modal.module.css";
import Title from "../Title/Title.tsx";
import { FontAwesomeIcon } from "@fortawesome/react-fontawesome";
import { faChevronLeft } from "@fortawesome/free-solid-svg-icons";
import { useAppSelector } from "../../../store/hooks.ts";

type ModalProps = {
  title: string;
  type: string;
  modalRef: React.RefObject<HTMLDialogElement>;
  titleFontSize?: string;
  backButtonFontSize?: string;
  maxWidth?: number;
  children?: React.ReactNode;
  onClose?: () => void;
};

const Modal: React.FC<ModalProps> = ({
  title,
  type,
  modalRef,
  titleFontSize = "1.2rem",
  backButtonFontSize = "1.5rem",
  maxWidth,
  children,
  onClose,
}) => {
  const { isLoading } = useAppSelector((state) => state.user);
  return (
    <dialog
      ref={modalRef}
      className={styles["modal"]}
      style={{
        backgroundColor:
          type === "bookedEvent"
            ? "var(--light-blue)"
            : type === "pendingEvent"
              ? "var(--light-green)"
              : "var(--pale-green)",
        maxWidth: maxWidth || 1100,
      }}
      onClose={onClose}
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
            fontSize: backButtonFontSize,
          }}
          onClick={() => modalRef.current?.close()}
        />
        <div className={styles["title"]}>
          <Title styles={{ margin: "0px", fontSize: titleFontSize }}>
            {title}
          </Title>
        </div>
      </header>
      {children}
    </dialog>
  );
};

export default Modal;
