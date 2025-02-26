import styles from "./HomePage.module.css";
import ServiceCard from "../components/ServiceCard/ServiceCard.tsx";

const HomePage = () => (
  <>
    <ServiceCard paidEvent={() => {}} status={"Success"} />
    <div className={styles.ads}></div>
  </>
);

export default HomePage;
