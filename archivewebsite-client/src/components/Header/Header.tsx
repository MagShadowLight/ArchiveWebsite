import "./Header.css";
import {NavLink, useLocation} from "react-router";
import {useEffect, useState} from "react";

function Header() {
    let location = useLocation();
    const [path, setPath] = useState<string[]>([]);
    useEffect(() => {
        setPath(location.pathname.split("/").filter(Boolean));
    }, [location.pathname]);

    const displayPath = path.length === 0 ? ["Home"] : ["Home", ...path.map(decodeURIComponent)];

    return (
        <>
            <header className="site-header">
                <div className="site-header__icon">
                    <NavLink to={""} end>
                        <img src={"/archive.svg"} height={45} width={45} />
                    </NavLink>
                </div>
                <div className="site-header__title">Software Archive</div>
            </header>
            <div className="d-flex justify-content-center align-items-center m-2">
                {displayPath.map((p, index) => {

                    const isLast = index === displayPath.length - 1
                    return <div key={index}>
                        <span>{p}</span>
                        {!isLast && <span className={"mx-2"}>&gt;</span>}
                    </div>
                    }
                )}
            </div>
        </>
    );
}
export default Header;