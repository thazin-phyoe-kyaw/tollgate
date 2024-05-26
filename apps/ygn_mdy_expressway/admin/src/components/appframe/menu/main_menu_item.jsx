import React from "react";
import ChildMenuItem from "./child_menu_item";
import { twMerge } from "tailwind-merge";
import { Link } from "react-router-dom";
//import { Link } from "react-router-dom";

const MainMenuItem = ({ menu, handleClick }) => {
  const { id, name, children } = menu;

  const MainMenuItemWithChild = ({ menu, handleClick }) => {
    const { id, name, icon, link, children, status, open, selected } = menu;
    //console.log("MainMenuItemWithChild", menu);

    return (
      <li key={id}>
        <details
          id="disclosure-components"
          {...(open && { open: true })}
          onClick={(e) => handleClick(e, id, "TOGGLE")}
        >
          <summary className="group">
            <span>
              <menu.icon />
            </span>
            {name}
          </summary>
          <ul>
            {children.map((child) => (
              <ChildMenuItem
                key={child.id}
                menu={child}
                handleClick={handleClick}
              />
            ))}
          </ul>
        </details>
      </li>
    );
  };

  const MainMenuItemWithoutChild = ({ menu, handleClick }) => {
    const { id, name, icon, link, children, status, open, selected, onSelect } =
      menu;
    //console.log("MainMenuItemWithoutChild", menu);
    const handleOnClick = (e) => {
      if (onSelect) {
        onSelect(e);
      }
      handleClick(e, id, "SELECT");
    };
    return (
      <li key={id}>
        <a
          onClick={handleOnClick}
          className={twMerge("group", selected && ["active"])}
        >
          <span>
            <menu.icon />
          </span>{" "}
          <span>{name}</span>{" "}
        </a>
      </li>
    );
  };

  const SeparatorMenuItem = ({ menu }) => {
    const { id, name, icon, link, children, status, open, selected } = menu;
    return <li key={id}></li>;
  };

  if (!name) {
    return <SeparatorMenuItem menu={menu} />;
  }

  if (children && children.length > 0) {
    return <MainMenuItemWithChild menu={menu} handleClick={handleClick} />;
  } else {
    return <MainMenuItemWithoutChild menu={menu} handleClick={handleClick} />;
  }
};

export default MainMenuItem;
