import React, { useEffect } from "react";
import { axiosInstance } from "../../utils/axiosInstance.ts";
import { useLocation, useNavigate } from "react-router-dom";
import axios from "axios";
import { useAppDispatch, useAppSelector } from "../../../store/hooks.ts";
import {
  fetchChats,
  fetchDetailedUserData,
  fetchUserProfile,
} from "../../../store/user/slice.ts";
import Header from "../Header/Header.tsx";
import {
  fetchEvents,
  fetchEventTypes,
  fetchLocations,
} from "../../../store/events/slice.ts";
import Footer from "../Footer/Footer.tsx";
import { fetchOrganizers } from "../../../store/organizers/slice.ts";
import { FontAwesomeIcon } from "@fortawesome/react-fontawesome";
import { faSpinner } from "@fortawesome/free-solid-svg-icons";
import styles from "./MyLayout.module.css";
import { l } from "../../utils/translate.ts";

type MyLayoutProps = {
  children?: React.ReactNode;
};

const MyLayout: React.FC<MyLayoutProps> = ({ children }) => {
  const navigate = useNavigate();
  const location = useLocation();
  const { pathname } = location;
  const dispatch = useAppDispatch();
  const { user, isLoading, dictionary } = useAppSelector((state) => state.user);

  // Fetches the organizers' data and refreshes the token whenever the pathname changes.
  useEffect(() => {
    dispatch(fetchOrganizers());
    refreshToken();
  }, [pathname]);

  // Refreshes the authentication token, fetches user profile and necessary data, and redirects if needed.
  const refreshToken = async () => {
    try {
      const res = await axiosInstance.post("/api/auth/refresh-token");
      if (res.status === 200) {
        const userRes = await dispatch(fetchUserProfile()).unwrap();
        dispatch(
          fetchDetailedUserData({
            role: userRes?.data?.roles[0],
          }),
        );
        dispatch(fetchEventTypes());
        dispatch(
          fetchEvents({
            role: userRes?.data?.roles[0],
          }),
        );
        dispatch(fetchLocations());
        dispatch(fetchChats());
        if (
          userRes?.status === 200 &&
          (pathname === "/auth/login" || pathname === "/auth/register")
        ) {
          navigate("/");
        }
      }
    } catch (e) {
      if (
        axios.isAxiosError(e) &&
        pathname !== "/" &&
        pathname !== "/organizers" &&
        pathname !== "/contact" &&
        pathname !== "/about-us" &&
        pathname !== "/auth/register" &&
        pathname !== "/terms-and-conditions"
      ) {
        navigate("/auth/login");
      }
    }
  };

  let isHeader = true;
  if (
    (pathname === "/" && !user) ||
    pathname === "/auth/login" ||
    pathname === "/auth/register" ||
    pathname === "/newEvent"
  ) {
    isHeader = false;
  }

  return (
    <>
      {isLoading && (
        <div
          style={{
            position: "fixed",
            top: 0,
            left: 0,
            zIndex: 10000,
            height: "100vh",
            width: "100vw",
            backgroundColor: "rgba(0,0,0,.5)",
            color: "white",
            display: "flex",
            justifyContent: "center",
            alignItems: "center",
            fontSize: "3rem",
          }}
        >
          <FontAwesomeIcon
            icon={faSpinner}
            className={styles["spinner"]}
            style={{ marginRight: 20 }}
          />
          {l(dictionary, "please_wait")}
        </div>
      )}
      {isHeader && <Header />}
      {children}
      {pathname !== "/auth/login" && pathname !== "/auth/register" && (
        <Footer />
      )}
    </>
  );
};

export default MyLayout;
