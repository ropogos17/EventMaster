import HamburgerIcon from "../HamburgerIcon/HamburgerIcon";
import styles from "./Header.module.css";

const Header = () => {
  return (
    <header>
      <img src="/logo/nextto_logo.png" alt="Logo" className={styles.logo} />
      <HamburgerIcon event={() => {}} />
    </header>
  );
};

export default Header;
