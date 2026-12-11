import type VersionFile from "../../models/VersionFile.ts";
import {memo} from "react";
import {getRowClassName} from "../../utils/getRowClassName.ts";
import {displayPlatform} from "../../utils/displayPlatform.ts";
import {formatFileSize} from "../../utils/formatFileSize.ts";

interface FileRowProps {
    file: VersionFile;
    index: number;
    pendingKey: string | null;
    onChecksum: (key: string, file: VersionFile) => void;
    onDownload: (key: string, file: VersionFile) => void;
}

export default memo(function FileRow({file, index, pendingKey, onChecksum, onDownload}: FileRowProps){
    const checksumkey = `checksum-${file.id}`
    const filekey = `file-${file.id}`
    return (
        <>
        <div className={"row row-cols-5 g-0"}>
            <div className={`col p-2 ${getRowClassName(index)} primary-text`}>{displayPlatform(file.platform)}</div>
            <div className={`col p-2 ${getRowClassName(index)} primary-text`}>{file.fileName}</div>
            <div className={`col p-2 ${getRowClassName(index)} primary-text`}>{formatFileSize(file.fileSize)}</div>
            <div className={`col p-2 ${getRowClassName(index)} primary-link`}>
                <button
                    type={"button"}
                    className={"primary-link clickable btn btn-link p-0"}
                    disabled={pendingKey === checksumkey}
                    onClick={() => onChecksum(file.id, file)}>
                    {pendingKey === checksumkey ? 'Downloading...' : 'Checksum'}
                </button>
            </div>
            <div className={`col p-2 ${getRowClassName(index)} primary-link`}>
                <button
                    type={"button"}
                    className={"primary-link clickable btn btn-link p-0"}
                    disabled={pendingKey === filekey}
                    onClick={() => onDownload(file.id, file)}>
                    {pendingKey === filekey ? 'Downloading...' : 'Download'}
                </button>
            </div>
        </div>
        </>
    )});