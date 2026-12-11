import {NavLink} from "react-router";
import './Footer.css';
import '../../pages/Page.css'

function Footer() {
    return (
      <>
          <footer className="site-footer d-flex m-3 p-3 justify-content-between align-items-center">
              <div className="site-footer__sitemap">
                  <div>
                      <h6 className={"text-center primary-text"}>Sitemap</h6>
                      <ul className={"text-start"}>
                          <li><NavLink className={"primary-link"} to="">Home</NavLink></li>
                          <li><NavLink className={"primary-link"} to="/software">Software</NavLink></li>
                          <li><NavLink className={"primary-link"}  to="/about">About</NavLink></li>
                      </ul>
                  </div>
              </div>
              <div className="site-footer__title">Software Archive &copy; 2026 William </div>
              <div className={"site-footer__site"}>
                  <h6 className={"text-center"}>References</h6>
                  <ul className={"text-start"}>
                      <li><a className={"primary-link"} aria-label={"Visit Github Profile"} href={"https://www.github.com/magshadowlight"}>GitHub</a></li>
                      <li><a className={"primary-link"} aria-label={"Visit Website"} href={"https://www.magshadowlight.com"}>Website</a></li>
                      <li><NavLink className={"primary-link"}  to="mailto:test@magshadowlight.com">Contact</NavLink></li>
                  </ul>
              </div>
          </footer>
      </>
    );
}
export default Footer;