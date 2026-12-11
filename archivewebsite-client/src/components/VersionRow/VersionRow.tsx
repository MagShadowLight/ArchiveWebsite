import type SoftwareVersion from "../../models/SoftwareVersion.ts";
import {memo} from "react";
import {getRowClassName} from "../../utils/getRowClassName.ts";
import {formatDate} from "../../utils/formatDate.ts";
import {NavLink} from "react-router";

interface VersionRowProps {
    version: SoftwareVersion;
    index: number;
    pendingKey: string | null;
    onReleaseNote: (key: string, version: SoftwareVersion) => void;
}

export default memo(function VersionRow({version, index, pendingKey, onReleaseNote}: VersionRowProps) {
    const key = `releasenote-${version.id}`;
    return (
        <>
            <div className={`col p-2 ${getRowClassName(index)}`}>{version.versionNumber}</div>
            <div className={`col p-2 ${getRowClassName(index)}`}>{formatDate(version.releaseDate)}</div>
            <div className={`col p-2 ${getRowClassName(index)}`}>
                <button
                    type="button"
                    className="primary-link clickable btn btn-link p-0"
                    disabled={pendingKey === key}
                    onClick={() => onReleaseNote(version.id, version)}>
                    {pendingKey === key ? "Preparing…" : "Release Notes"}
                </button>
            </div>
            <div className={`col p-2 btn btn-link ${getRowClassName(index)}`}>
                <NavLink className={`primary-link`} to={`version/${version.id}`}>Download</NavLink>
            </div>
        </>
    )
});