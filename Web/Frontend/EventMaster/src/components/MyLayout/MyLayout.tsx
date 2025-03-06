import React, { useEffect } from "react";
import { axiosInstance } from "../../utils/axiosInstance.ts";
import { useLocation, useNavigate } from "react-router-dom";
import axios from "axios";
import { useAppDispatch, useAppSelector } from "../../../store/hooks.ts";
import { login, setUser } from "../../../store/user/slice.ts";
import Header from "../Header/Header.tsx";

type MyLayoutProps = {
  children?: React.ReactNode;
};

const MyLayout: React.FC<MyLayoutProps> = ({ children }) => {
  const navigate = useNavigate();
  const location = useLocation();
  const { pathname } = location;
  const { user } = useAppSelector((state) => state.user);
  const dispatch = useAppDispatch();

  console.log(user);

  useEffect(() => {
    refreshToken();
  }, []);

  const refreshToken = async () => {
    try {
      const res = await axiosInstance.post("/api/auth/refresh-token");
      dispatch(login(res?.data?.accessToken));
      if (res.status === 200) {
        const userRes = await axiosInstance.get("/api/user/profile", {
          headers: {
            Authorization: `Bearer ${res?.data?.accessToken}`,
          },
        });
        dispatch(
          setUser({ ...userRes?.data?.user, role: userRes?.data.role[0] }),
        );

        if (
          userRes.status === 200 &&
          (pathname === "/auth/login" || pathname === "/auth/register")
        ) {
          navigate("/");
        }
      }
    } catch (e) {
      if (axios.isAxiosError(e) && pathname !== "/") {
        navigate("/auth/login");
      }
    }
  };

  return (
    <>
      {pathname !== "/auth/login" && pathname !== "/auth/register" && (
        <Header />
      )}
      {children}
    </>
  );
};

export default MyLayout;
