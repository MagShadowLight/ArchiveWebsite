import {NavLink, useParams} from "react-router";
import {useCallback, useEffect} from "react";
import VersionService from "../services/VersionService.ts";
import "./Page.css"
import FileService from "../services/FileService.ts";
import {formatDate} from "../utils/formatDate.ts";
import CategoryBadge from "../components/CategoryBadge/CategoryBadge.tsx";
import {useDownload} from "../hooks/useDownload.ts";
import useDataFetch from "../hooks/useDataFetch.ts";
import {sanitizeHtml} from "../utils/sanitizeHtml.ts";
import FileRow from "../components/FileRow/FileRow.tsx";
import type VersionFile from "../models/VersionFile.ts";
import IsLoading from "../components/IsLoading/IsLoading.tsx";
import ErrorMessage from "../components/ErrorMessage/ErrorMessage.tsx";

function getSafeSourceUrl(value: string): URL | undefined {
    if (!value)
        return undefined;

    try {
        const url = new URL(value);
        return url.protocol === "https:" ? url : undefined;
    } catch {
        return undefined;
    }
}

function VersionPage() {
    const {softwareslug, versionid} = useParams();
    if (!versionid)
        return <>
            <div className={"primary-card"}>
                <p>Error: Missing version. Go back to software page.</p>
                <NavLink to={`/software/${softwareslug}`} className={"link"}>
                    <button className={"action-button"}>
                        Go back
                    </button>
                </NavLink>
            </div>
        </>
    const {data: version, isLoading: isLoadingVersion, error: versionError, refetch: versionRefetch} = useDataFetch(() => VersionService.GetById(versionid))
    const {start, pendingKey, error : downloadError} = useDownload();
    useEffect(() => {
        versionRefetch();
    }, [versionid])
    const sourceCodeUrl = version ? getSafeSourceUrl(version.software.sourceCodeUrl) : undefined;

    const handleChecksum = useCallback((key: string, file: VersionFile) => {
        start(key, () => FileService.DownloadChecksum(key, file.checkSumPath.split('/')))
    }, [start])
    const handleDownload = useCallback((key: string, file: VersionFile) => {
        start(key, () => FileService.DownloadFile(key, file.filePath.split('/')))
    }, [start])



    return (
        <>
            <IsLoading loading={isLoadingVersion} className={"primary-card"}/>
            {
                version ?
                    <div className={"container-fluid mt-3 mb-2"}>
                        <div className={"row row-cols-1 gap-5"}>
                            <ErrorMessage error={downloadError} className="alert alert-danger" role="alert"/>

                            <div className={"col card primary-card"}>
                                <div className={"card-header primary-card-header m-2"}>{version.software.name} v.{version.versionNumber}</div>
                                <div className={"text-start primary-text m-2"}>{version.software.description}</div>
                                <div className={"text-start primary-text m-2"}>
                                    {
                                        version.software.softwareCategories?.map(
                                            (softwareCategory) => (
                                                <>
                                                    <CategoryBadge
                                                        name={softwareCategory.category?.name}
                                                        backgroundColor={softwareCategory.category?.backgroundColor}
                                                        textColor={softwareCategory.category?.textColor}
                                                        marginClass={"me-2 ps-1 pe-1"}/>
                                                </>
                                            ))
                                    }
                                </div>
                                <div className={"text-start primary-text m-2"}>Released {
                                    formatDate(version.releaseDate)
                                } - License: {version.software.license} - {
                                    sourceCodeUrl
                                        ? <a aria-label={`Visit Source Code on ${sourceCodeUrl.hostname}`} className={"primary-link"} href={sourceCodeUrl.href}>Source Code</a>
                                        : <span>Source code link unavailable</span>
                                }</div>
                            </div>

                            <div className={"col card primary-card"}>
                                <div className={"card-header primary-card-header m-2"}>Release Notes</div>
                                <div dangerouslySetInnerHTML={{__html: sanitizeHtml(version.releaseNote)}} className={"text-start primary-text m-2"}></div>
                                <div className={"text-start"}>
                                    <button
                                        type={"button"}
                                        className={"primary-link btn btn-link clickable"}
                                        disabled={pendingKey === `releasenote-${version.id}`}
                                        onClick={() => start(
                                            `releasenote-${version.id}`,
                                            () => VersionService.DownloadReleaseNote(version.id, version.releaseNotePath.split('/'))
                                        )}>
                                        {pendingKey === `releasenote-${version.id}` ? 'Downloading...' : 'Download Release Notes'}
                                    </button>
                                </div>
                            </div>

                            <div className={"col card primary-card"}>
                                <div className={"card-header primary-card-header m-2"}>Downloads</div>
                                <div className={"row row-cols-5 g-0 m-2"}>
                                    <div className={"col card-header table-header p-2"}>Platform</div>
                                    <div className={"col card-header table-header p-2"}>FileName</div>
                                    <div className={"col card-header table-header p-2"}>FileSize</div>
                                    <div className={"col card-header table-header p-2"}>Checksum</div>
                                    <div className={"col card-header table-header p-2"}>Download</div>
                                </div>
                                {version.files.map((file, index) => (
                                    <FileRow key={file.id}
                                        file={file}
                                        index={index}
                                        pendingKey={pendingKey}
                                        onChecksum={handleChecksum}
                                        onDownload={handleDownload}
                                    />
                                ))}
                            </div>

                            <div className={"card col primary-card"}>
                                <div className={"card-header primary-card-header m-2"}>Verify your download</div>
                                <div className={"text-start primary-text m-2"}>Compare the checksum of the downloaded file with the one listed above.</div>
                                <div className={"text-start card-header code m-2"}>
                                    <div className={"d-flex justify-content-between"}>
                                        <div className={""}>sha256sum [FileName]</div>
                                        <div className={""}># Linux / MacOS</div>
                                    </div>
                                    <div className={"d-flex justify-content-between"}>
                                        <div className={""}>certutil -hashfile [FileName] SHA256</div>
                                        <div className={""}># Windows</div>
                                    </div>
                                </div>
                                <div className={"m-2 text-start"}>
                                    <NavLink className={"primary-link"} to={`/software/${softwareslug}`}>All Versions</NavLink>
                                </div>
                            </div>

                        </div>
                    </div> :
                    <ErrorMessage error={versionError}/>
            }
        </>
    )
}
export default VersionPage