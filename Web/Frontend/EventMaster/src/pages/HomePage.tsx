import styles from "./HomePage.module.css";
import Header from "../components/Header/Header.tsx";

const HomePage = () => (
  <>
    <Header />
    <div className={styles.ads}></div>
  </>
);

export default HomePage;
