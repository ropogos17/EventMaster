import './main.css'
import {BrowserRouter, Route, Routes} from "react-router-dom";

const App = () => {
  return (
      <BrowserRouter>
          <Routes>
              <Route index element={<></>} />
              <Route path="dashboard" element={<></>}>
                  <Route index element={<></>} />
                  <Route path="project/:id" element={<></>} />
              </Route>
          </Routes>
      </BrowserRouter>
  )
}

export default App
