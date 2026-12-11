import {NavLink, useLocation} from "react-router";
import {useEffect} from "react";
import VersionService from "../services/VersionService.ts";
import type SoftwareVersion from "../models/SoftwareVersion.ts";
import "./Page.css";
import SoftwareListItem from "../components/SoftwareListItem/SoftwareListItem.tsx";
import useDataFetch from "../hooks/useDataFetch.ts";
import {Recent_Versions_Count} from "../config/recentCount.ts";
import IsLoading from "../components/IsLoading/IsLoading.tsx";
import ErrorMessage from "../components/ErrorMessage/ErrorMessage.tsx";

function HomePage() {
    const recentVersionsCount = Recent_Versions_Count;
    const location = useLocation();
    const {data: threeRecentVersions, isLoading: isLoadingThreeRecentVersion, error: versionError, refetch: threeRecentVersionRefetch} = useDataFetch<SoftwareVersion[]>(() => VersionService.GetRecent(recentVersionsCount));
    useEffect(() => {
        threeRecentVersionRefetch();
    }, [location.pathname])

    return (
        <div className="container-fluid mt-3">
            <div className="row row-cols-1 g-5">

                <div className="col card primary-card">
                    <div className="card-header primary-card-header">Welcome!</div>
                    <div className={"p-3"}>
                        <h4 className="text-start primary-text">Software Archive</h4>
                        <p className="text-start primary-text">A centralized repository for all older versions of the software that I have built.</p>
                        <p className={"text-start primary-text"}>Browse through historical releases and compare them with modern versions alongside release notes and verified checksums.</p>
                        <div className="text-center">
                            <NavLink to={"/software"} className="btn action-button m-2">Browse all software</NavLink>
                            <NavLink to={"/about"} className="btn secondary-button m-2   ">About this site</NavLink>
                        </div>
                    </div>

                </div>

                <div className="col card primary-card">
                    <div className="card-header primary-card-header">Recent releases</div>
                    <IsLoading loading={isLoadingThreeRecentVersion}/>
                    {
                        threeRecentVersions?.map((version, index) => {
                            return (
                                <SoftwareListItem
                                    key={version.id}
                                    software={version.software}
                                    versionNumber={version.versionNumber}
                                    releaseDate={version.releaseDate}
                                    index={index}/>
                                )
                            }
                        )
                    }
                    <ErrorMessage error={versionError}/>
                </div>

                <div className="col card primary-card">
                    <div className="card-header primary-card-header">What you can do here?</div>
                    <ol>
                        <li className="text-start primary-text mt-2 mb-2">Browse software releases and categories.</li>
                        <li className="text-start primary-text mt-2 mb-2">View version histories and read release notes.</li>
                        <li className="text-start primary-text mt-2 mb-2">Download any release with verified checksum.</li>
                    </ol>
                </div>

            </div>
        </div>
    );
}

export default HomePage;