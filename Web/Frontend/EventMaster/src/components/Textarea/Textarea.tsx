import React, { useRef, useState } from "react";
import textareaStyles from "./Textarea.module.css";
import useAutosizeTextArea from "../../utils/useAutosizeTextArea.ts";

type TextareaProps = {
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
  defaultValue?: string;
  required?: boolean;
  maxLength?: number;
  onChange: (event?: React.ChangeEvent<HTMLTextAreaElement>) => void;
};

const Textarea: React.FC<TextareaProps> = ({
  id,
  name,
  defaultValue = "",
  styles,
  placeholder,
  required = false,
    maxLength = 1000,
  onChange,
}) => {
  const propStyles = styles
    ? Object.fromEntries(Object.entries(styles).filter(([_, value]) => !!value))
    : {};

  const textAreaRef = useRef<HTMLTextAreaElement>(null);
  const [value, setValue] = useState(defaultValue); // Használjuk az állapotot

  useAutosizeTextArea(textAreaRef, value);

  const handleChange = (evt: React.ChangeEvent<HTMLTextAreaElement>) => {
    const val = evt.target.value;
    setValue(val);
    onChange(evt);
  };

  return (
    <textarea
      id={id}
      name={name}
      ref={textAreaRef}
      defaultValue={defaultValue}
      style={propStyles}
      placeholder={placeholder}
      required={required}
      onChange={handleChange}
      maxLength={maxLength}
      className={textareaStyles["textarea"]}
    />
  );
};

export default Textarea;
