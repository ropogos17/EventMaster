import styles from "./HomePage.module.css";
import HamburgerIcon from "../components/HamburgerIcon/HamburgerIcon.tsx";
import { useAppDispatch, useAppSelector } from "../../store/hooks.ts";
import { useEffect } from "react";
import { fetchDetailedUserData } from "../../store/user/slice.ts";
import { fetchEventTypes } from "../../store/events/slice.ts";
import Dashboard from "../components/Dashboard/Dashboard.tsx";
import HomeReviewCard from "../components/HomeReviewCard/HomeReviewCard.tsx";
import { useNavigate } from "react-router-dom";

const HomePage = () => {
  const { user, accessToken } = useAppSelector((state) => state.user);
  const dispatch = useAppDispatch();
  const navigate = useNavigate();

  useEffect(() => {
    if (user && accessToken) {
      dispatch(
        fetchDetailedUserData({ accessToken: accessToken, role: user?.role }),
      );
      dispatch(fetchEventTypes(accessToken));
    }
  }, [user]);

  return user ? (
    <Dashboard />
  ) : (
    <>
      <section className={styles["section"]}>
        <div className={"layer"} style={{ background: "var(--body-bg)" }}></div>
        <div className={styles["hamburger-container"]}>
          <HamburgerIcon type={"not-header"} />
        </div>

        <img
          src={"/logo/normal_logo.png"}
          alt="normal-logo"
          className={styles["homePage-logo"]}
        />
        <p className={styles["p"]}>Szervezzen Ön is rendezvényt egyszerűen!</p>
        <a href={"#reviews"}>
          <button className={styles["button"]}>Bővebben</button>
        </a>
      </section>
      <section className={styles["section"]} id="reviews">
        <p
          className={`${styles["p"]} ${styles["p-white"]} ${styles["reviews-p"]}`}
        >
          Esküvők, konferenciák, standupok...
        </p>
        <div className={styles["almost-everything-text"]}>
          <p
            className={`${styles["p"]} ${styles["p-almost"]} ${styles["almost-everything-text-p"]}`}
          >
            (majdnem)
          </p>
          <p
            className={`${styles["p"]} ${styles["p-everything"]} ${styles["almost-everything-text-p"]}`}
          >
            MINDENT
          </p>
          <p className={`${styles["p"]} ${styles["almost-everything-text-p"]}`}>
            elintézünk!
          </p>
        </div>
        <p
          className={`${styles["p"]} ${styles["p-white"]} ${styles["reviews-p"]}`}
        >
          És ezt nem csak mi állítjuk:
        </p>
        <HomeReviewCard />
      </section>
      <section className={styles["section"]}>
        <div className={styles["number-data-container"]}>
          <div className={styles["number-data-card"]}>
            <h4 className={styles["number-data"]}>324.432</h4>
            <p className={styles["p"]}>regisztrált felhasználó</p>
          </div>
          <div className={styles["number-data-card"]}>
            <h4 className={styles["number-data"]}>1.041.566</h4>
            <p className={styles["p"]}>sikeres rendezvény</p>
          </div>
        </div>
        <p className={`${styles["p"]} ${styles["p-white"]}`}>
          Készen áll megszervezni első rendezvényét?
        </p>
        <button
          className={styles["button"]}
          onClick={() => {
            navigate("/auth/register");
          }}
        >
          Vágjunk bele!
        </button>
      </section>
    </>
  );
};

export default HomePage;
