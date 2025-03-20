import { useAppDispatch, useAppSelector } from "../../store/hooks.ts";
import { useEffect } from "react";
import { fetchDetailedUserData } from "../../store/user/slice.ts";
import { fetchEventTypes } from "../../store/events/slice.ts";
import Dashboard from "../components/Dashboard/Dashboard.tsx";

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

  return <>{user ? <Dashboard /> : <></>}</>;
};

export default HomePage;
