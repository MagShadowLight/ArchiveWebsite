import {NavLink, useNavigate} from "react-router";
import "./LeftSideBar.css";
import {useState} from "react";

function LeftSideBar() {
    const [error, setError] = useState("");
    const [softwareSlug, setSoftwareSlug] = useState("");
    const navigate = useNavigate();

    async function handleSearch() {
        if (softwareSlug === "") {
            setError("Please enter a software name");
            return;
        }
        navigate(`/software/${softwareSlug}`);
        setError("");
        setSoftwareSlug("");
    }

  return (
      <div className="container-fluid mt-3">
          <div className="row row-cols-1 gap-5">

              <div className="col card primary-card">
                  <div className="card-header primary-card-header">
                      Getting Around
                  </div>
                  <NavLink to="/" end className="nav-link text-start m-2 primary-button">Home</NavLink>
                  <NavLink to="/software" className="nav-link text-start m-2 primary-button">Software</NavLink>
                  <NavLink to="/about" className="nav-link text-start m-2 primary-button">About</NavLink>
              </div>

              <div className="col card primary-card">
                  <div className="card-header primary-card-header m-1">Search Software</div>
                  <label className={"primary-text text-start fs-6"}>Software:</label>
                  <input type="text" className="form-control primary-textfield m-1" value={softwareSlug}
                         onKeyDown={(e) => {if (e.key === 'Enter') handleSearch()}}
                         onChange={(e) => setSoftwareSlug(e.target.value)}/>
                  <button aria-label={"Search for software"} onClick={handleSearch} className="btn action-button m-1">Search</button>
                  <div className="danger">{error ? `ERROR: ${error}` : ""}</div>
              </div>

              <div className="col card primary-card">
                  <div className="card-header pr primary-card-header m-1">Site</div>
                  <NavLink to="https://github.com/MagShadowLight/ArchiveWebsite" className="text-start m-3 primary-link">Source Code</NavLink>
                  <NavLink to="https://github.com/MagShadowLight/ArchiveWebsite/issues" className="text-start m-3 pr primary-link">Report a bug</NavLink>
                  <NavLink to="mailto:test@magshadowlight.com" className="text-start m-3 primary-link">Contact</NavLink>
              </div>

          </div>
      </div>
  );
}

export default LeftSideBar;