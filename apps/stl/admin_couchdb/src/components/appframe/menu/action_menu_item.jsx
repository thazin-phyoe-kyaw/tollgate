import React from "react";
import { Link } from "react-router-dom";
import { twMerge } from "tailwind-merge";

const ActionMenuItem = ({ menu, handleClick }) => {
  const { id, name, icon, link, children, status, open, selected } = menu;
  return (
    <li key={id}>
      <a onClick={(e) => handleClick(e, id)} className={twMerge("group", selected && ["active"])}>
        <span>{name}</span>
        {status && <span className="badge badge-sm font-mono">{status}</span>}
      </a>
    </li>
  );
};

export default ActionMenuItem;
