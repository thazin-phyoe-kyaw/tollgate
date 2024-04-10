import React from "react";
import { twMerge } from "tailwind-merge";

const AppTitle = (props) => {
  const { className } = props;
  return (
    <div className={twMerge("text-md", className)}>
      <span className="text-[#285680]"></span>
      <span className="text-[#4482C3]">TGMS Server</span> 
    </div>
  );
};

export default AppTitle;
