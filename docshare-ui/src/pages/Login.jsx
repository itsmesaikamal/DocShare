import { useState } from "react";
import { login } from "../services/authService";
import { useNavigate, Link } from "react-router-dom";

function Login() {
  const navigate = useNavigate();

  const [email, setEmail] = useState("");
  const [password, setPassword] = useState("");

  const handleLogin = async () => {
    try {
      const result = await login({
        email,
        password,
      });

      localStorage.setItem(
        "token",
        result.token
      );

      navigate("/home");
    }
    catch {
      alert("Invalid Login");
    }
  };

  return (
    <div className="page-container">

      <div className="card">

        <div className="logo">
          DocShare
        </div>

        <div className="subtitle">
          Secure Cloud Document Sharing
        </div>

        <div className="form-group">
          <label>Email</label>

          <input
            className="input"
            placeholder="Enter email"
            value={email}
            onChange={(e) =>
              setEmail(e.target.value)}
          />
        </div>

        <div className="form-group">
          <label>Password</label>

          <input
            type="password"
            className="input"
            placeholder="Enter password"
            value={password}
            onChange={(e) =>
              setPassword(e.target.value)}
          />
        </div>

        <button
          className="btn"
          onClick={handleLogin}>
          Sign In
        </button>

        <Link
          className="link"
          to="/register">
          Create Account
        </Link>

      </div>

    </div>
  );
}

export default Login;