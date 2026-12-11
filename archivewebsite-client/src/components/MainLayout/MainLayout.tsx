import Header from "../Header/Header.tsx";
import LeftSideBar from "../LeftSideBar/LeftSideBar.tsx";
import {Outlet} from "react-router";
import RightSideBar from "../RightSideBar/RightSideBar.tsx";
import "./MainLayout.css";
import Footer from "../Footer/Footer.tsx";
import ScrollToTop from "../../utils/ScrollToTop.ts";

function MainLayout() {
    return (
        <>
            <ScrollToTop />
            <Header />

            <div className="container-fluid">
                <div className="row row-cols-1 row-cols-md-3">
                    <div className="col col-md-3 left-sidebar-container">
                        <LeftSideBar />
                    </div>
                    <div className="col col-md-6 main-section-container">
                        <Outlet />
                    </div>
                    <div className="col col-md-3 right-sidebar-container">
                        <RightSideBar />
                    </div>
                </div>
            </div>

            <Footer />
        </>
    )
}
export default MainLayout;