import {BrowserRouter,Routes,Route}
from "react-router-dom";
import ProtectedRoute from "./components/ProtectedRoute";
import Login from "./pages/Login";
import Register from "./pages/Register";
import Upload from "./pages/Upload";
import Home from "./pages/Home";
import Contact from "./pages/Contact";
function App()
{
    return (
        <BrowserRouter>

            <Routes>

              <Route path="/" element={<Login />} />

              <Route path="/register" element={<Register />} />

              <Route path="/home" element={
              <ProtectedRoute>
                <Home />
              </ProtectedRoute>} />

              <Route path="/upload" element={
                <ProtectedRoute>
                  <Upload />
                </ProtectedRoute>} />

              <Route path="/contact" element={
                <ProtectedRoute>
                  <Contact />
                </ProtectedRoute>} />
            </Routes>

        </BrowserRouter>
    );
}

export default App;