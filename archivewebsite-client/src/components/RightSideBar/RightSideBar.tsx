import {NavLink, useLocation} from "react-router";
import type SoftwareVersion from "../../models/SoftwareVersion.ts";
import VersionService from "../../services/VersionService.ts";
import type Software from "../../models/Software.ts";
import SoftwareService from "../../services/SoftwareService.ts";
import type Category from "../../models/Category.ts";
import CategoryService from "../../services/CategoryService.ts";
import useDataFetch from "../../hooks/useDataFetch.ts";
import {useEffect} from "react";
import {Recent_Software_Count, Recent_Versions_Count} from "../../config/recentCount.ts";
import IsLoading from "../IsLoading/IsLoading.tsx";
import ErrorMessage from "../ErrorMessage/ErrorMessage.tsx";

function RightSideBar() {
    const recentVersionsCount = Recent_Versions_Count;
    const recentSoftwareList = Recent_Software_Count;
    const location = useLocation();
    const {data: threeRecentVersions, isLoading: versionLoading, error: versionError, refetch: versionRefetch} = useDataFetch<SoftwareVersion[]>(() => VersionService.GetRecent(recentVersionsCount));
    const {data: twoRecentSoftwares, isLoading: softwareLoading, error: softwareError, refetch: softwareRefetch} = useDataFetch<Software[]>(() => SoftwareService.GetRecent(recentSoftwareList));
    const {data: categories, isLoading: categoryLoading, error: categoryError, refetch: categoryRefetch} = useDataFetch<Category[]>(CategoryService.GetAll);

    useEffect(() => {
        versionRefetch();
        softwareRefetch();
        categoryRefetch();
    }, [location.pathname])

    return (
        <div className="container-fluid mt-3">
            <div className="row row-cols-1 gap-5">

                <div className="col card primary-card">
                    <div className="card-header primary-card-header">
                        Latest Version
                    </div>
                    <IsLoading loading={versionLoading}/>
                    {threeRecentVersions?.map(version =>
                        <div key={version.id}>
                            <div className="text-start primary-link m-2">
                                <NavLink className={"nav-link"} to={`software/${version.software.slug}/version/${version.id}`}>
                                    {version.software.name} {version.versionNumber}
                                </NavLink>
                            </div>
                        </div>
                    )}
                    <ErrorMessage error={versionError}/>
                </div>

                <div className="col card primary-card">
                    <div className="card-header primary-card-header">Categories</div>
                    <IsLoading loading={categoryLoading}/>
                    {categories?.map(category =>
                        <div key={category.id}>
                            <div className="text-start primary-text m-2">
                                <div className="nav-link">{category.name}</div>
                            </div>
                        </div>
                    )}
                    <ErrorMessage error={categoryError}/>
                </div>

                <div className="col card primary-card">
                    <div className="card-header primary-card-header">Recent Software</div>
                    <IsLoading loading={softwareLoading}/>
                    {twoRecentSoftwares?.map(software =>
                        <div key={software.id}>
                            <div className="text-start primary-link m-2">
                                <NavLink className={"nav-link"} to={`software/${software.slug}`}>{software.name}</NavLink>
                            </div>
                        </div>
                    )}
                    <ErrorMessage error={softwareError}/>
                    <NavLink to="/software" className="text-start primary-link nav-link m-2">Show all software</NavLink>
                </div>

            </div>
        </div>
    );
}

export default RightSideBar;