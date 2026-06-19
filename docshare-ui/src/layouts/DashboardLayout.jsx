import Navbar
from "../components/Navbar";

function DashboardLayout({
    children
})
{
    return (
        <>
            <Navbar />

            <div
             className="page-content">

                {children}

            </div>
        </>
    );
}

export default DashboardLayout;