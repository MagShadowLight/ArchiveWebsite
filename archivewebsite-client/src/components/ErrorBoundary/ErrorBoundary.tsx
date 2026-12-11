import {Component} from "react";
import * as React from "react";
import {NavLink} from "react-router";

export class ErrorBoundary extends Component<{ children: React.ReactNode }, {hasError: boolean}> {
    constructor(props : {children: React.ReactNode}) {
        super(props);
        this.state = {hasError: false};
    }

    static getDerivedStateFromError() {
        return {hasError: true};
    }

    componentDidCatch(error: Error, errorInfo: React.ErrorInfo) {
        console.error(`uncaught error. Reason: ${error.message}`, error, errorInfo);
    }

    render() {
        if (this.state.hasError)
            return <>
                    <div className={"d-flex justify-content-center align-items-center min-vh-100"}>
                        <div className={"primary-card text-center p-4"}>
                            <p>Icon</p>
                            <h1>Uh oh! Something went wrong!</h1>
                            <p>If you see this message, Click the button below to report issue.</p>
                            <NavLink to={"https://www.github.com"} className={"text-decoration-none"}>
                                <button className={"btn action-button"}>
                                    Report Issue
                                </button>
                            </NavLink>
                        </div>
                    </div>
                </>;
        return this.props.children;
    }
}