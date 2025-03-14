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

const App = () => {
  return (
    <BrowserRouter>
      <MyLayout>
        <Routes>
          <Route index element={<HomePage />} />
          <Route path="/auth">
            <Route path={"login"} element={<LoginPage />} />
            <Route path={"register"} element={<RegistrationPage />} />
          </Route>
          <Route path={"myaccount"} element={<MyAccount />} />
          <Route path={"organizers"} element={<Organizers />} />
          <Route path={"contact"} element={<Contact />} />
          <Route path={"newEvent"} element={<NewEvent />} />
        </Routes>
      </MyLayout>
    </BrowserRouter>
  );
};

export default App;
