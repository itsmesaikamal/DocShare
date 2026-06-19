import { useState } from "react";
import { register } from "../services/authService";
import { useNavigate, Link } from "react-router-dom";

function Register() {

  const navigate = useNavigate();

  const [username,setUsername] =
    useState("");

  const [email,setEmail] =
    useState("");

  const [password,setPassword] =
    useState("");

  const handleRegister = async () => {

    try {

      await register({
        username,
        email,
        password
      });

      alert(
        "Registration Successful"
      );

      navigate("/");
    }
    catch {
      alert(
        "Registration Failed"
      );
    }
  };

  return (
    <div className="page-container">

      <div className="card">

        <div className="logo">
          Create Account
        </div>

        <div className="subtitle">
          Start sharing securely
        </div>

        <div className="form-group">

          <label>Username</label>

          <input
            className="input"
            value={username}
            placeholder="Username"
            onChange={(e)=>
              setUsername(
                e.target.value
              )}
          />

        </div>

        <div className="form-group">

          <label>Email</label>

          <input
            className="input"
            value={email}
            placeholder="Email"
            onChange={(e)=>
              setEmail(
                e.target.value
              )}
          />

        </div>

        <div className="form-group">

          <label>Password</label>

          <input
            type="password"
            className="input"
            value={password}
            placeholder="Password"
            onChange={(e)=>
              setPassword(
                e.target.value
              )}
          />

        </div>

        <button
          className="btn"
          onClick={handleRegister}>
          Register
        </button>

        <Link
          className="link"
          to="/">
          Back To Login
        </Link>

      </div>

    </div>
  );
}

export default Register;