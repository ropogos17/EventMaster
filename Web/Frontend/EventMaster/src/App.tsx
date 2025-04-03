import "./main.css";
import { BrowserRouter, Route, Routes } from "react-router-dom";
import LoginPage from "./pages/Authentication/LoginPage.tsx";
import HomePage from "./pages/HomePage.tsx";
import RegistrationPage from "./pages/Authentication/RegistrationPage.tsx";
import MyLayout from "./components/MyLayout/MyLayout.tsx";
import MyAccount from "./pages/MyAccount/MyAccount.tsx";
import Organizers from "./pages/Organizers/Organizers.tsx";
import Contact from "./pages/Contact/Contact.tsx";
import NewEvent from "./pages/NewEvent/NewEvent.tsx";
import Offers from "./pages/Offers/Offers.tsx";
import { QueryClient, QueryClientProvider } from "@tanstack/react-query";
import AboutUs from "./pages/AboutUs/AboutUsPage.tsx";
import Review from "./pages/Review/Review.tsx";
import ChatDashboard from "./pages/Chat/ChatDashboard.tsx";
import Chat from "./pages/Chat/Chat.tsx";
import TermsAndConditions from "./pages/TermsAndConditions/TermsAndConditions.tsx";
import { useAppDispatch, useAppSelector } from "../store/hooks.ts";
import { useEffect } from "react";
import { axiosInstance } from "./utils/axiosInstance.ts";
import { setDictionary, setLang } from "../store/user/slice.ts";

const App = () => {
  const queryClient = new QueryClient();
  const { lang } = useAppSelector((state) => state.user);
  const dispatch = useAppDispatch();

  const fetchDict = async () => {
    const newLang = localStorage.getItem("lang") ?? "hu";
    const res = await axiosInstance.get(`/api/dictionary/${newLang}`);
    dispatch(setLang(newLang));
    dispatch(setDictionary(res.data.data));
  };

  useEffect(() => {
    fetchDict();
  }, [lang]);

  return (
    <QueryClientProvider client={queryClient}>
      <BrowserRouter>
        <MyLayout>
          <Routes>
            <Route index element={<HomePage />} />
            <Route path={"about-us"} element={<AboutUs />} />
            <Route path="/auth">
              <Route path={"login"} element={<LoginPage />} />
              <Route path={"register"} element={<RegistrationPage />} />
            </Route>
            <Route path={"myaccount"} element={<MyAccount />} />
            <Route path={"organizers"} element={<Organizers />} />
            <Route path={"contact"} element={<Contact />} />
            <Route path={"newEvent"} element={<NewEvent />} />
            <Route path={"offers/:id"} element={<Offers />} />
            <Route path={"review/:id"} element={<Review />} />
            <Route path={"chat"} element={<ChatDashboard />} />
            <Route path={"chat/:id"} element={<Chat />} />
            <Route
              path={"terms-and-conditions"}
              element={<TermsAndConditions />}
            />
          </Routes>
        </MyLayout>
      </BrowserRouter>
    </QueryClientProvider>
  );
};

export default App;
