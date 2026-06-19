import DashboardLayout from "../layouts/DashboardLayout";

function Home() {
  return (
    <DashboardLayout>

      <div className="hero-section">

        <div className="hero-content">

          <span className="hero-badge">
            Secure Cloud Sharing Platform
          </span>

          <h1>
            Share Documents
            <br />
            Faster & Safer
          </h1>

          <p>
            Upload files securely to Azure Blob Storage,
            generate temporary share links,
            and collaborate without friction.
          </p>

        </div>

        <div className="hero-image">
          <img
            src="https://images.unsplash.com/photo-1558494949-ef010cbdcc31"
            alt="cloud"
          />
        </div>

      </div>

      <div className="feature-grid">

        <div className="feature-card">
          <h3>☁ Azure Storage</h3>
          <p>Highly available cloud file storage.</p>
        </div>

        <div className="feature-card">
          <h3>🔒 JWT Security</h3>
          <p>Authenticated access and secure APIs.</p>
        </div>

        <div className="feature-card">
          <h3>⏰ Expiring Links</h3>
          <p>Temporary sharing with automatic expiry.</p>
        </div>

      </div>

    </DashboardLayout>
  );
}

export default Home;