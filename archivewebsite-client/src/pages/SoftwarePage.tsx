import VersionService from "../services/VersionService.ts";
import SoftwareService from "../services/SoftwareService.ts";
import "./Page.css";
import SoftwareListItem from "../components/SoftwareListItem/SoftwareListItem.tsx";
import useDataFetch from "../hooks/useDataFetch.ts";
import {Recent_Versions_Count} from "../config/recentCount.ts";
import IsLoading from "../components/IsLoading/IsLoading.tsx";
import ErrorMessage from "../components/ErrorMessage/ErrorMessage.tsx";

function SoftwarePage() {
    const recentVersionsCount = Recent_Versions_Count;
    const {data: threeRecentVersions, isLoading: isLoadingThreeRecentVersion, error: versionError} = useDataFetch(() => VersionService.GetRecent(recentVersionsCount));
    const {data: allSoftwares, isLoading: isLoadingAllSoftware, error: softwareError} = useDataFetch(() => SoftwareService.GetAll());

    return (
        <>
            <div className="container-fluid mt-3">
                <div className="row row-cols-1 gap-3">

                    <div className="col card primary-card">
                        <div className="card-header primary-card-header m-2">Latest software</div>
                        <IsLoading loading={isLoadingThreeRecentVersion}/>
                        {
                            threeRecentVersions?.map((version, index) =>
                                <SoftwareListItem
                                    key={version.id}
                                    software={version.software}
                                    versionNumber={version.versionNumber}
                                    releaseDate={version.releaseDate}
                                    index={index}/>
                            )
                        }
                        <ErrorMessage error={versionError}/>
                    </div>

                    <div className="col card primary-card">
                        <div className={"card-header primary-card-header"}>All software</div>
                        <IsLoading loading={isLoadingAllSoftware}/>
                        {
                            allSoftwares?.map((software, index) =>
                                <SoftwareListItem
                                    key={software.id}
                                    software={software}
                                    versionNumber={software.versions[0].versionNumber}
                                    releaseDate={software.versions[0].releaseDate}
                                    index={index}/>
                            )
                        }
                        <ErrorMessage error={softwareError}/>
                    </div>
                </div>
            </div>
        </>
    )
}
export default SoftwarePage;