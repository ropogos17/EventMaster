import React, { forwardRef } from "react";
import "./Select.module.css";

type SelectProps = {
  name: string;
  id?: string;
  options: OptionProp[];
  styles?: {
    width?: string;
    border?: string;
    margin?: string;
    padding?: string;
    fontSize?: string;
  } | null;
  placeholder?: string;
  required?: boolean;
  defaultValue?: string;
  onChange: (event?: React.ChangeEvent<HTMLSelectElement>) => void;
};

type OptionProp = {
  id: string;
  value: string;
};

const Select = forwardRef<HTMLSelectElement, SelectProps>(
  (
    {
      id,
      name,
      options,
      styles,
      placeholder,
      defaultValue,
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
      <select
        id={id || ""}
        name={name}
        style={propStyles}
        ref={ref}
        defaultValue={defaultValue}
        onChange={onChange}
        required={required}
      >
        {placeholder && (
          <option value="" disabled hidden selected>
            {placeholder}
          </option>
        )}
        {options.map((option) => (
          <option key={option.id} value={option.id}>
            {option.value}
          </option>
        ))}
      </select>
    );
  },
);

export default Select;
