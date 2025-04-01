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
import LoadingOverlay from "@speedy4all/react-loading-overlay";

type MyLayoutProps = {
  children?: React.ReactNode;
};

const MyLayout: React.FC<MyLayoutProps> = ({ children }) => {
  const navigate = useNavigate();
  const location = useLocation();
  const { pathname } = location;
  const dispatch = useAppDispatch();
  const { user, isLoading } = useAppSelector((state) => state.user);

  useEffect(() => {
    dispatch(fetchOrganizers());
    refreshToken();
  }, [pathname]);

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
      <LoadingOverlay active={isLoading} spinner text={"Kérem várjon..."}>
        {isHeader && <Header />}
        {children}
        {pathname !== "/auth/login" && pathname !== "/auth/register" && (
          <Footer />
        )}
      </LoadingOverlay>
    </>
  );
};

export default MyLayout;
