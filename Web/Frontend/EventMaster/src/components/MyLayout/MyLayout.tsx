import React, {useEffect} from "react";
import {axiosInstance} from "../../utils/axiosInstance.ts";
import {useLocation, useNavigate} from "react-router-dom";
import axios from "axios";
import {useAppDispatch, useAppSelector} from "../../../store/hooks.ts";
import {
    fetchDetailedUserData,
    fetchUserProfile,
    login,
} from "../../../store/user/slice.ts";
import Header from "../Header/Header.tsx";
import {
    fetchEvents,
    fetchEventTypes,
    fetchLocations,
} from "../../../store/events/slice.ts";
import Footer from "../Footer/Footer.tsx";
import {fetchOrganizers} from "../../../store/organizers/slice.ts";

type MyLayoutProps = {
    children?: React.ReactNode;
};

const MyLayout: React.FC<MyLayoutProps> = ({children}) => {
    const navigate = useNavigate();
    const location = useLocation();
    const {pathname} = location;
    const dispatch = useAppDispatch();
    const {user} = useAppSelector((state) => state.user);

    useEffect(() => {
        dispatch(fetchOrganizers());
        refreshToken();
    }, []);

    const refreshToken = async () => {
        try {
            const res = await axiosInstance.post("/api/auth/refresh-token");
            dispatch(login(res?.data?.accessToken));
            if (res.status === 200) {
                const userRes = await dispatch(
                    fetchUserProfile(res?.data?.accessToken),
                ).unwrap();
                dispatch(
                    fetchDetailedUserData({
                        accessToken: res?.data?.accessToken,
                        role: userRes?.data?.roles[0],
                    }),
                );
                dispatch(fetchEventTypes(res?.data?.accessToken));
                dispatch(
                    fetchEvents({
                        accessToken: res?.data?.accessToken,
                        role: userRes?.data?.roles[0],
                    }),
                );
                dispatch(fetchLocations(res?.data?.accessToken));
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
                pathname !== "/contact"
            ) {
                navigate("/auth/login");
            }
        }
    };

    return (
        <>
            {(!user && pathname !== "/") &&
                pathname !== "/auth/login" &&
                pathname !== "/auth/register" &&
                pathname !== "/newEvent" && <Header/>}
            {children}
            {pathname !== "/auth/login" && pathname !== "/auth/register" && (
                <Footer/>
            )}
        </>
    );
};

export default MyLayout;
