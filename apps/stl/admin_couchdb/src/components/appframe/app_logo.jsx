import React from "react";
import logo from "../../assets/images/STL-logo2.png";
import { twMerge } from "tailwind-merge";

const AppLogo = (props) => {
  const { className } = props;
  return <img className={twMerge("w-6 h-6 rounded-full", className)} src={logo} alt="Logo" />;
};

export default AppLogo;
