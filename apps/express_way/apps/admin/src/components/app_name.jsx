import React from "react";
import { Link } from "react-router-dom";
import paths from "../routes/paths";

const AppName = (props) => {
  return (
    <Link to={paths.home} aria-current="page" aria-label="Homepage" className="flex-0 btn btn-ghost px-2 ">
      <div className="font-title text-primary inline-flex text-lg md:text-2xl">
        <span className="text-[#285680] text-md">IV</span> <span className="text-[#4482C3] text-md">TGMS</span>
      </div>
    </Link>
  );
};

export default AppName;
