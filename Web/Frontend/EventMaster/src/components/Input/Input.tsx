import React from "react";
import inputStyles from "./Input.module.css";

type InputProps = {
  type: string;
  name: string;
  id?: string;
  styles?: {
    width?: string;
    height?: string;
    borderWidth?: string;
    margin?: string;
    padding?: string;
    fontSize?: string;
    border?: string;
  } | null;
  placeholder?: string;
  required?: boolean;
  onChange: (event?: React.ChangeEvent<HTMLInputElement>) => void;
};

const Input: React.FC<InputProps> = ({
  type,
  id,
  name,
  styles,
  placeholder,
  required = false,
  onChange,
}) => {
  const propStyles = styles
    ? Object.fromEntries(Object.entries(styles).filter(([_, value]) => !!value))
    : {};

  return (
    <input
      id={id || ""}
      type={type}
      name={name}
      placeholder={placeholder}
      onChange={onChange}
      style={propStyles}
      className={inputStyles.input}
      required={required}
    />
  );
};

export default Input;
