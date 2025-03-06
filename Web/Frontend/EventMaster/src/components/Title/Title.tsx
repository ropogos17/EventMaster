import React from "react";
import "./Title.module.css";

type TitleProps = {
  styles?: {
    margin?: string;
    fontSize?: string;
    color?: string;
    fontWeight?: string;
  } | null;
  children?: React.ReactNode;
};

const Title: React.FC<TitleProps> = ({ styles, children }) => {
  const propStyles = styles
    ? Object.fromEntries(Object.entries(styles).filter(([_, value]) => !!value))
    : {};

  return <h1 style={propStyles}>{children}</h1>;
};

export default Title;
