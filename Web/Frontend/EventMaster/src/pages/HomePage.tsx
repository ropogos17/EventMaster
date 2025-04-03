import styles from "./HomePage.module.css";
import HamburgerIcon from "../components/HamburgerIcon/HamburgerIcon.tsx";
import { useAppDispatch, useAppSelector } from "../../store/hooks.ts";
import { useEffect } from "react";
import { fetchDetailedUserData } from "../../store/user/slice.ts";
import { fetchEventTypes } from "../../store/events/slice.ts";
import Dashboard from "../components/Dashboard/Dashboard.tsx";
import HomeReviewCard from "../components/HomeReviewCard/HomeReviewCard.tsx";
import { useNavigate } from "react-router-dom";
import { l } from "../utils/translate.ts";

const HomePage = () => {
  const { user, dictionary } = useAppSelector((state) => state.user);
  const dispatch = useAppDispatch();
  const navigate = useNavigate();

  // Fetches detailed user data and event types when user changes.
  useEffect(() => {
    if (user) {
      dispatch(fetchDetailedUserData({ role: user?.role }));
      dispatch(fetchEventTypes());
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
        <p className={styles["p"]}>{l(dictionary, "organize_event")}</p>
        <a href={"#reviews"}>
          <button className={styles["button"]}>
            {l(dictionary, "more_info")}
          </button>
        </a>
      </section>
      <section className={styles["section"]} id="reviews">
        <p
          className={`${styles["p"]} ${styles["p-white"]} ${styles["reviews-p"]}`}
        >
          {l(dictionary, "event_types_tagline")}
        </p>
        <div className={styles["almost-everything-text"]}>
          <p
            className={`${styles["p"]} ${styles["p-almost"]} ${styles["almost-everything-text-p"]}`}
          >
            {l(dictionary, "we_handle_almost")}
          </p>
          <p
            className={`${styles["p"]} ${styles["p-everything"]} ${styles["almost-everything-text-p"]}`}
          >
            {l(dictionary, "we_handle_everything")}
          </p>
          <p className={`${styles["p"]} ${styles["almost-everything-text-p"]}`}>
            {l(dictionary, "we_handle")}
          </p>
        </div>
        <p
          className={`${styles["p"]} ${styles["p-white"]} ${styles["reviews-p"]}`}
        >
          {l(dictionary, "not_just_us")}
        </p>
        <HomeReviewCard />
      </section>
      <section className={styles["section"]}>
        <div className={styles["number-data-container"]}>
          <div className={styles["number-data-card"]}>
            <h4 className={styles["number-data"]}>324.432</h4>
            <p className={styles["p"]}>{l(dictionary, "registered_users")}</p>
          </div>
          <div className={styles["number-data-card"]}>
            <h4 className={styles["number-data"]}>1.041.566</h4>
            <p className={styles["p"]}>{l(dictionary, "successful_events")}</p>
          </div>
        </div>
        <p className={`${styles["p"]} ${styles["p-white"]}`}>
          {l(dictionary, "ready_to_organize")}
        </p>
        <button
          className={styles["button"]}
          onClick={() => {
            navigate("/auth/register");
          }}
        >
          {l(dictionary, "lets_get_started")}
        </button>
      </section>
    </>
  );
};

export default HomePage;
