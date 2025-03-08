import HamburgerIcon from "../HamburgerIcon/HamburgerIcon";
import styles from "./Header.module.css";

const Header = () => {
  return (
    <header className={styles["main-header"]}>
      <img src="/logo/nextto_logo.png" alt="Logo" className={styles.logo} />
      <HamburgerIcon type={"header"} />
    </header>
  );
};

export default Header;
