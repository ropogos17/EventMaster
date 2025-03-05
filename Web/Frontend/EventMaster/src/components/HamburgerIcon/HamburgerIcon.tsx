import styles from "./HamburgerIcon.module.css";
import React, { useState } from "react";
import MobileMenu from "../MobileMenu/MobileMenu.tsx";

type HamburgerIconProps = {
  type: string;
};

const HamburgerIcon: React.FC<HamburgerIconProps> = ({ type }) => {
  const [showMobileMenu, setShowMobileMenu] = useState(false);
  return (
    <>
      {!showMobileMenu ? (
        <img
          src="/menu.png"
          className={`${styles["menu-icon"]}`}
          onClick={() => {
            setShowMobileMenu(true);
          }}
        />
      ) : (
        <MobileMenu setShowMobileMenu={setShowMobileMenu} type={type} />
      )}
    </>
  );
};

export default HamburgerIcon;
