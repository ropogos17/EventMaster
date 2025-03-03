import React, { useEffect } from "react";
import { axiosInstance } from "../../utils/axiosInstance.ts";
import { useLocation, useNavigate } from "react-router-dom";
import axios from "axios";
import { useAppSelector } from "../../../store/hooks.ts";

type MyLayoutProps = {
  children?: React.ReactNode;
};

const MyLayout: React.FC<MyLayoutProps> = ({ children }) => {
  const navigate = useNavigate();
  const location = useLocation();
  const { pathname } = location;
  const { user } = useAppSelector((state) => state.user);

  console.log(user);

  useEffect(() => {
    refreshToken();
  }, []);

  const refreshToken = async () => {
    try {
      const res = await axiosInstance.post("/api/auth/refresh-token");
      if (
        res.status === 200 &&
        (pathname === "/auth/login" || pathname === "/auth/register")
      ) {
        navigate("/");
      }
    } catch (e) {
      if (axios.isAxiosError(e)) {
        navigate("/auth/login");
      }
    }
  };

  return <>{children}</>;
};

export default MyLayout;
