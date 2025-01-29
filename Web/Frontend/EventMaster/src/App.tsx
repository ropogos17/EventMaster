import './main.css'
import {BrowserRouter, Route, Routes} from "react-router-dom";
import LoginPage from "./pages/Authentication/LoginPage.tsx";

const App = () => {
  return (
      <BrowserRouter>
          <Routes>
              <Route index element={<></>} />
              <Route path="/auth">
                  <Route path={"login"} element={<LoginPage />} />
              </Route>
              <Route path="dashboard" element={<></>}>
                  <Route index element={<></>} />
                  <Route path="project/:id" element={<></>} />
              </Route>
          </Routes>
      </BrowserRouter>
  )
}

export default App
