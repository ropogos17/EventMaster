import React from "react";
import "./Select.module.css"

type SelectProps = {
    name: string;
    options: OptionProp[];
    styles?: {
        width?: string;
        border?: string;
        margin?: string;
        padding?: string;
        fontSize?: string;
    } | null;
    placeholder?: string;
    onChange: (event?: React.ChangeEvent<HTMLSelectElement>) => void;
};

type OptionProp = {
    id: string;
    value: string;
};

const Select: React.FC<SelectProps> = ({ name, options, styles, placeholder, onChange }) => {
    const propStyles = styles
        ? Object.fromEntries(Object.entries(styles).filter(([_, value]) => !!value))
        : {};

    return (
        <select name={name} style={propStyles} onChange={onChange}>
            {placeholder && <option value="" disabled hidden>{placeholder}</option>}
            {options.map((option) => (
                <option key={option.id} value={option.id}>{option.value}</option>
            ))}
        </select>
    );
};

export default Select;
