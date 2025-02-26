import React from "react";
import styles from "./HamburgerIcon.module.css";

type HamburgerIconProps = {
  event: (event?: React.MouseEvent<HTMLImageElement>) => void;
};

const HamburgerIcon: React.FC<HamburgerIconProps> = ({ event }) => {
  return (
    <img src="/menu.png" className={styles["menu-icon"]} onClick={event} />
  );
};

export default HamburgerIcon;
