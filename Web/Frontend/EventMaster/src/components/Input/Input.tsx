import React, { forwardRef } from "react";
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
  defaultValue?: string | number | Date;
  required?: boolean;
  onChange: (event?: React.ChangeEvent<HTMLInputElement>) => void;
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
      required = false,
      onChange,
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
        style={propStyles}
        className={inputStyles.input}
        required={required}
        accept={"image/png, image/jpg, image/jpeg"}
      />
    );
  },
);

export default Input;
