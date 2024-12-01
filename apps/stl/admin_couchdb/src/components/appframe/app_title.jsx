import React from "react";
import { twMerge } from "tailwind-merge";

const AppTitle = (props) => {
  const { className, fullname } = props;
  return (
    <div className={twMerge("text-md", className)}>
      {fullname && <span className="text-[#4482C3]">Shwe ThanLwin&nbsp;</span>}
      <span className="text-[#285680]"></span>
      <span className="text-[#4482C3]">Toll</span>
    </div>
  );
};

export default AppTitle;
