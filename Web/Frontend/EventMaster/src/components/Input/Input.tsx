import React, { forwardRef } from "react";
import inputStyles from "./Input.module.css";

type InputProps = {
  type: string;
  name: string;
  id?: string;
  styles?: {
    backgroundColor?: string;
    width?: string;
    height?: string;
    borderWidth?: string;
    margin?: string;
    padding?: string;
    fontSize?: string;
    border?: string;
    borderRadius?: string;
  } | null;
  placeholder?: string;
  defaultValue?: string | number | Date;
  required?: boolean;
  min?: number;
  max?: number;
  step?: number;
  onChange: (event?: React.ChangeEvent<HTMLInputElement>) => void;
  onKeyDown?: React.KeyboardEventHandler<HTMLInputElement>;
};

const Input = forwardRef<HTMLInputElement, InputProps>(
  (
    {
      type,
      id,
      name,
      defaultValue,
      styles,
      placeholder,
      min = 0,
      max = 1000000000,
      step = 0,
      required = false,
      onChange,
      onKeyDown,
    },
    ref,
  ) => {
    const propStyles = styles
      ? Object.fromEntries(
          Object.entries(styles).filter(([_, value]) => !!value),
        )
      : {};

    return (
      <input
        id={id || ""}
        type={type}
        name={name}
        min={min}
        max={max}
        step={step}
        ref={ref}
        defaultValue={
          defaultValue instanceof Date
            ? defaultValue
                .toLocaleString("sv-SE", { timeZone: "Europe/Budapest" })
                .split(" ")[0]
            : defaultValue?.toString()
        }
        placeholder={placeholder}
        onChange={onChange}
        onKeyDown={(e) => {
          if (e.key === "Enter" && onKeyDown) {
            e.preventDefault();
            onKeyDown(e);
          }
        }}
        style={propStyles}
        className={inputStyles.input}
        required={required}
        accept={
          id === "avatar"
            ? "image/png, image/jpg, image/jpeg"
            : "application/pdf"
        }
      />
    );
  },
);

export default Input;
