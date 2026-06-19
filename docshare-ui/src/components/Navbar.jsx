import { Link, useNavigate }
from "react-router-dom";

function Navbar() {

    const navigate =
        useNavigate();

    const logout = () => {

        localStorage.removeItem(
            "token"
        );

        navigate("/");
    };

    return (

        <nav className="navbar">

            <div className="brand">

                DocShare

            </div>

            <div className="nav-links">

                <Link to="/home">
                    Home
                </Link>

                <Link to="/upload">
                    Upload
                </Link>

                <Link to="/contact">
                    Contact
                </Link>

                <button
                    className="logout-btn"
                    onClick={logout}>
                    Logout
                </button>

            </div>

        </nav>

    );
}

export default Navbar;