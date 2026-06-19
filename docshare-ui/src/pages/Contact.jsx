import DashboardLayout from "../layouts/DashboardLayout";

function Contact() {
  return (
    <DashboardLayout>
      <div className="contact-container">

        <div className="contact-header">
          <h1>Get In Touch</h1>
          <p>
            Have questions about DocShare?
            We'd love to hear from you.
          </p>
        </div>

        <div className="contact-grid">

          <div className="contact-card">
            <div className="contact-icon">📧</div>
            <h3>Email</h3>
            <p>support@docshare.com</p>
          </div>

          <div className="contact-card">
            <div className="contact-icon">📞</div>
            <h3>Phone</h3>
            <p>+91 99999 99999</p>
          </div>

          <div className="contact-card">
            <div className="contact-icon">📍</div>
            <h3>Location</h3>
            <p>Hyderabad, India</p>
          </div>

        </div>

        <div className="contact-info-card">
          <h2>About DocShare</h2>

          <p>
            DocShare is a secure cloud-based document sharing
            platform built using ASP.NET Core, Azure Blob Storage,
            JWT Authentication and React.
          </p>

          <p>
            Upload files, generate secure links,
            and share documents instantly.
          </p>
        </div>

      </div>
    </DashboardLayout>
  );
}

export default Contact;