import React from "react";
import { twMerge } from "tailwind-merge";

const AppTitle = (props) => {
  const { className } = props;
  return (
    <div className={twMerge("text-md", className)}>
      <span className="text-[#285680]">0x</span>
      <span className="text-[#4482C3]">CommunityCard</span>
    </div>
  );
};

export default AppTitle;
