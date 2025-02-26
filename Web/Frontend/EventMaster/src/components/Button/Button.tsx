import React from "react";
import { FontAwesomeIcon } from "@fortawesome/react-fontawesome";
import { faChevronRight } from "@fortawesome/free-solid-svg-icons";
import buttonStyles from "./Button.module.css";

type ButtonProps = {
  styles?: {
    backgroundColor?: string;
    borderRadius?: string;
    width?: string;
    height?: string;
    border?: string;
    margin?: string;
    fontSize?: string;
    color?: string;
  } | null;
  hasRightArrow?: boolean;
  buttonEvent: (event?: React.MouseEvent<HTMLButtonElement>) => void;
  children?: React.ReactNode;
};

const Button: React.FC<ButtonProps> = ({
  styles,
  hasRightArrow = false,
  buttonEvent,
  children,
}) => {
  const propStyles = styles
    ? Object.fromEntries(Object.entries(styles).filter(([_, value]) => !!value))
    : {};

  return (
    <button
      className={buttonStyles.button}
      style={propStyles}
      onClick={buttonEvent}
    >
      {children}
      {hasRightArrow && (
        <FontAwesomeIcon
          style={{ marginLeft: 3 }}
          color={styles?.color}
          icon={faChevronRight}
        />
      )}
    </button>
  );
};

export default Button;
