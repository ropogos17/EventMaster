import "./main.css";
import { BrowserRouter, Route, Routes } from "react-router-dom";
import LoginPage from "./pages/Authentication/LoginPage.tsx";
import HomePage from "./pages/HomePage.tsx";
import RegistrationPage from "./pages/Authentication/RegistrationPage.tsx";

const App = () => {
  return (
    <BrowserRouter>
      <Routes>
        <Route index element={<HomePage />} />
        <Route path="/auth">
          <Route path={"login"} element={<LoginPage />} />
          <Route path={"register"} element={<RegistrationPage />} />
        </Route>
      </Routes>
    </BrowserRouter>
  );
};

export default App;
