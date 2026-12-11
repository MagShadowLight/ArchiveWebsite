import {NavLink, useParams} from "react-router";
import {useCallback, useEffect} from "react";
import SoftwareService from "../services/SoftwareService.ts";
import "./Page.css"
import VersionService from "../services/VersionService.ts";
import CategoryBadge from "../components/CategoryBadge/CategoryBadge.tsx";
import {useDownload} from "../hooks/useDownload.ts";
import useDataFetch from "../hooks/useDataFetch.ts";
import VersionRow from "../components/VersionRow/VersionRow.tsx";
import type SoftwareVersion from "../models/SoftwareVersion.ts";
import IsLoading from "../components/IsLoading/IsLoading.tsx";
import ErrorMessage from "../components/ErrorMessage/ErrorMessage.tsx";


function VersionsPage() {
    const { softwareslug } = useParams();
    if (!softwareslug)
        return <>
            <div className={"primary-card"}>
                <p>Error: Missing software.</p>
            </div>
        </>
    const {data: software, isLoading: isLoadingSoftware, error: softwareError, refetch: softwareRefetch} = useDataFetch(() => SoftwareService.GetBySlug(softwareslug))
    const {start, pendingKey, error: downloadError} = useDownload();
    useEffect(() => {
        softwareRefetch();
    }, [softwareslug])

    const handleReleaseNote = useCallback((key: string, version: SoftwareVersion) => {
        start(key, () => VersionService.DownloadReleaseNote(key, version.releaseNotePath.split('/')))
    }, [start])

    return (
      <>
          <IsLoading loading={isLoadingSoftware} className={"primary-card"}/>
          {software ?
          <>
              <div className={"container-fluid mt-3"}>
                  <div className={"row row-cols-1 gap-5"}>
                      <ErrorMessage error={downloadError} className="alert alert-danger" role="alert"/>

                      <div className={"col card primary-card"}>
                          <div className={"card-header primary-card-header m-2 d-flex justify-content-between"}>
                              <p>{software.name}</p>
                              <p>Latest: {software.versions[0].versionNumber}</p>
                          </div>
                          <div className={"text-start primary-text"}>
                              {software.description}
                          </div>
                          <div className={"text-start m-2 primary-text"}>
                              {
                                software.softwareCategories?.map(
                                    (softwareCategory) => (
                                        <>
                                            <CategoryBadge
                                                name={softwareCategory.category?.name}
                                                backgroundColor={softwareCategory.category?.backgroundColor}
                                                textColor={softwareCategory.category?.textColor}
                                                marginClass={"me-2"}/>
                                        </>
                                    ))
                              }
                          </div>
                      </div>

                      <div className={"col card pr primary-card"}>
                          <div className={"card-header primary-card-header m-2"}>All Versions</div>
                          <div className={"row row-cols-4 g-0 m-2"}>
                              <div className={"col card-header table-header text-start p-2"}>Version</div>
                              <div className={"col card-header table-header text-start p-2"}>Release Date</div>
                              <div className={"col card-header table-header text-start p-2"}>Notes</div>
                              <div className={"col card-header table-header text-start p-2"}>Download</div>
                              {
                                  software.versions.map((version, index) => (
                                    <VersionRow key={version.id}
                                        version={version}
                                        index={index}
                                        pendingKey={pendingKey}
                                        onReleaseNote={handleReleaseNote}
                                      />
                                  ))
                              }
                          </div>
                          <div className={"text-start m-2"}>
                              <div className={"btn btn-link"}>
                                <NavLink className={"nav-link primary-link"} to={"/software"}>All Software</NavLink>
                              </div>
                          </div>
                      </div>

                  </div>
              </div>
          </> :
          <ErrorMessage error={softwareError} className="text-danger"/>
          }
      </>
    );
}
export default VersionsPage;