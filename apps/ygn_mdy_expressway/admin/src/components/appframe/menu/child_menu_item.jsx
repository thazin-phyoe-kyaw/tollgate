import React from "react";
import ActionMenuItem from "./action_menu_item";

const ChildMenuItem = ({ menu, handleClick }) => {
  const { id, name, icon, link, children, status, open, selected } = menu;
  if (children) {
    return (
      <li key={id}>
        <h2 className="menu-title flex items-center gap-4 px-1.5">
          <span className="text-base-content">
            {" "}
            <menu.icon />
          </span>
          {name}
        </h2>
        <ul>
          {children.map((child) => (
            <ActionMenuItem key={child.id} menu={child} handleClick={handleClick} />
          ))}
        </ul>
      </li>
    );
  } else {
    return <ActionMenuItem menu={menu} handleClick={handleClick} />;
  }
};

export default ChildMenuItem;
