import React from "react";

const Footer = () => {
    return (
        <footer className="app-footer">
            <small>
                © {new Date().getFullYear()} SMIT Studio
                <span className="footer-divider">•</span>
                GameWish v1.0
            </small>
        </footer>
    );
};

export default Footer;