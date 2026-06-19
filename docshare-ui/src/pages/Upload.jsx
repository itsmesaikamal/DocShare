import { useState } from "react";
import { uploadDocument }
from "../services/documentService";
import DashboardLayout
from "../layouts/DashboardLayout";
function Upload() {

  const [file,setFile] =
    useState(null);

  const [expiry,setExpiry] =
    useState(24);

  const [shareLink,
    setShareLink] =
    useState("");

  const upload = async () => {

    if(!file)
    {
      alert(
        "Please select file"
      );

      return;
    }

    const formData =
      new FormData();

    formData.append(
      "file",
      file
    );

    formData.append(
      "expiryHours",
      expiry
    );

    const result =
      await uploadDocument(
        formData
      );

    setShareLink(
      result.shareLink
    );
  };

  return (
        <DashboardLayout>
    <div className="page-container">

      <div className="card upload-card">

        <div className="logo">
          Upload Document
        </div>

        <div className="subtitle">
          Share files instantly using Azure Blob Storage
        </div>

        <div className="upload-area">

          <h3>
            Select a File
          </h3>

          <input
            type="file"
            onChange={(e)=>
              setFile(
                e.target.files[0]
              )}
          />

        </div>

        <div className="form-group">

          <label>
            Link Expiry
          </label>

          <select
            className="select"
            value={expiry}
            onChange={(e)=>
              setExpiry(
                e.target.value
              )}
          >
            <option value="1">
              1 Hour
            </option>

            <option value="24">
              24 Hours
            </option>

            <option value="168">
              7 Days
            </option>

          </select>

        </div>

        <button
          className="btn"
          onClick={upload}>
          Upload File
        </button>

        {
          shareLink &&
          (
            <div
              className="share-box">

              <h4>
                Share Link
              </h4>

              <a
                href={shareLink}
                target="_blank"
                rel="noreferrer">

                {shareLink}

              </a>

            </div>
          )
        }

      </div>

    </div>
    </DashboardLayout>
  );
}

export default Upload;