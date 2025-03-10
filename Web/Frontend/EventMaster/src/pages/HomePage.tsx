import styles from "./HomePage.module.css";
import { useAppDispatch, useAppSelector } from "../../store/hooks.ts";
import { useEffect } from "react";
import { fetchDetailedUserData } from "../../store/user/slice.ts";
import { fetchEventTypes } from "../../store/events/slice.ts";

const HomePage = () => {
  const { user, accessToken } = useAppSelector((state) => state.user);
  const dispatch = useAppDispatch();

  useEffect(() => {
    if (user && accessToken) {
      dispatch(
        fetchDetailedUserData({ accessToken: accessToken, role: user?.role }),
      );
      dispatch(fetchEventTypes(accessToken));
    }
  }, [user]);

  return (
    <>
      <div className={styles.ads}></div>
    </>
  );
};

export default HomePage;
