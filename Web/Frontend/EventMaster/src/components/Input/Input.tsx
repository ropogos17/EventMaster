import React from "react";
import inputStyles from "./Input.module.css"

type InputProps = {
    type: string;
    name: string;
    styles?: {
        width?: string;
        borderWidth?: string;
        margin?: string;
        padding?: string;
        fontSize?: string;
        border?: string;
    } | null;
    placeholder?: string;
    onChange: (event?: React.ChangeEvent<HTMLInputElement>) => void;
};

const Input: React.FC<InputProps> = ({ type, name, styles, placeholder, onChange }) => {
    const propStyles = styles
        ? Object.fromEntries(Object.entries(styles).filter(([_, value]) => !!value))
        : {};

    return (
        <input
            type={type}
            name={name}
            placeholder={placeholder}
            onChange={onChange}
            style={propStyles}
            className={inputStyles.input}
        />
    );
};

export default Input;
