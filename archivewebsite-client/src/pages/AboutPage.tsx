import {NavLink} from "react-router";
import "./Page.css"

function AboutPage() {
    return (
        <>
            <div className="container-fluid mt-3">
                <div className={"row row-cols-1 gap-3"}>

                    <div className={"col card primary-card"}>
                        <div className={"card-header primary-card-header m-2"}>
                            About this site
                        </div>
                        <div className={"p-3"}>
                            <h5 className={"text-start primary-text"}>
                                About this site
                            </h5>
                            <p className="text-start primary-text">This site serves as a centralized repository for all older versions of the software that I have built.</p>
                            <p className={"text-start primary-text"}>you can browse through historical releases and compare them with modern versions alongside release notes and verified checksums.</p>
                            <p className={"text-start primary-text"}>As projects have evolved over time, previous releases and documentation were often lost or replaced. This site aims to preserve and make accessible these valuable resources for future generations.</p>
                        </div>
                    </div>

                    <div className={"col card primary-card"}>
                        <div className={"card-header primary-card-header m-2"}>
                            Open source
                        </div>
                        <p className={"text-start primary-text m-2"}>
                            This site is open source and available on GitHub. Go check it out!
                        </p>
                        <div className={"text-start m-2"}>
                            <NavLink className={"btn action-button"} to={"https://www.github.com"}>View Source code</NavLink>
                        </div>
                    </div>

                    <div className={"col card primary-card"}>
                        <div className={"card-header primary-card-header m-2"}>
                            Issues and suggestions
                        </div>
                        <p className={"text-start primary-text m-2"}>
                            Found a bug or have any suggestions? Please open an issue on GitHub!
                        </p>
                        <div className={"text-start m-2"}>
                            <NavLink className={"btn action-button"} to={"https://www.github.com"}>Open an Issue</NavLink>
                        </div>
                    </div>

                    <div className={"col card primary-card"}>
                        <div className={"card-header primary-card-header m-2"}>
                            Contact
                        </div>
                        <p className={"text-start primary-text m-2"}>
                            Have some concerns about the site security? Contact me below:
                        </p>
                        <div className={"text-start m-2"}>
                            <NavLink className={"btn action-button"} to={"mailto:test@magshadowlight.com"}>Email me!</NavLink>
                        </div>
                    </div>

                </div>
            </div>
        </>
    )
}
export default AboutPage;