import type Software from "../../models/Software.ts";
import {NavLink} from "react-router";
import {formatDate} from "../../utils/formatDate.ts";
import CategoryBadge from "../CategoryBadge/CategoryBadge.tsx";
import {getRowClassName} from "../../utils/getRowClassName.ts";
import { memo } from "react";

interface SoftwareListItemProps {
    software: Software;
    versionNumber: string;
    releaseDate: Date | string;
    index?: number;
}

export default memo(function SoftwareListItem({
        software,
        versionNumber,
        releaseDate,
        index }: SoftwareListItemProps) {
        return (
            <div className={index !==  undefined ? getRowClassName(index) : ""}>
                <div className="nav-link d-flex justify-content-between align-items-center">
                    <div className="">
                        <div>
                            <p className={"m-0 text-start"}>
                                <strong className="me-2">{software.name}</strong>
                                {software.shortDescription}
                            </p>
                        </div>
                        <div className={"m-2 text-start small"}>
                        <span>
                            Latest {versionNumber} - {formatDate(releaseDate)}
                        </span>
                            <div>
                            {
                                software.softwareCategories?.map(
                                    (softwareCategory) => (
                                        <>
                                            <CategoryBadge
                                                key={softwareCategory.category?.id}
                                                name={softwareCategory.category?.name}
                                                backgroundColor={softwareCategory.category?.backgroundColor}
                                                textColor={softwareCategory.category?.textColor}/>
                                        </>
                                    ))
                            }
                            </div>
                        </div>
                    </div>


                    <NavLink className="text-nowrap ms-2 nav-link primary-link" to={`/software/${software.slug}`}>All Versions</NavLink>
                </div>
            </div>
        )
    }
);