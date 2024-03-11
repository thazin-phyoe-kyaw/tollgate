import React from "react";

const Footer = () => {
  return (
    <footer className="p-[1px] bg-neutral text-neutral-content footer footer-center z-30  bottom-0">
      <div className="flex flex-row">
        <span className="text-sm font-light">Copyright © 2024 - All rights reserved by </span>
        <a className="link z-50" href="https://intellivale.com" target="_blank" rel="noopener noreferrer">
          Intellivale Ltd
        </a>
      </div>
    </footer>
  );
};

export default Footer;
