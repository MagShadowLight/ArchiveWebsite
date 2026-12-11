import './App.css'
import {ErrorBoundary} from "./components/ErrorBoundary/ErrorBoundary.tsx";
import {Route, Routes} from "react-router";
import HomePage from "./pages/HomePage.tsx";
import MainLayout from "./components/MainLayout/MainLayout.tsx";
import SoftwarePage from "./pages/SoftwarePage.tsx";
import AboutPage from "./pages/AboutPage.tsx";
import VersionsPage from "./pages/VersionsPage.tsx";
import VersionPage from "./pages/VersionPage.tsx";

function App() {
  return (
    <>
      <ErrorBoundary>
        <Routes>
          <Route element={<MainLayout />}>
            <Route index element={<HomePage />}></Route>

            <Route path="software" element={<SoftwarePage />}></Route>

            <Route path="about" element={<AboutPage />}></Route>

            <Route path="software/:softwareslug" element={<VersionsPage />}></Route>

            <Route path="software/:softwareslug/version" element={<VersionPage />}></Route>

            <Route path="software/:softwareslug/version/:versionid" element={<VersionPage />}></Route>
          </Route>
          <Route path="*" element={<MainLayout />}></Route>
        </Routes>
      </ErrorBoundary>
    </>
  )
}

export default App
