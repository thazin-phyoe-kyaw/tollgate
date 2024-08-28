import React from "react";
import ChildMenuItem from "./child_menu_item";
import { twMerge } from "tailwind-merge";
import { Link } from "react-router-dom";
import { ClimbingBoxLoader } from "react-spinners";
//import { Link } from "react-router-dom";

const MainMenuItem = ({ menu, handleClick }) => {
  const { id, name, children } = menu;
  const gateCode = import.meta.env.VITE_GATE_CODE;
  console.log(gateCode,"GateCode")
  const MainMenuItemWithChild = ({ menu, handleClick }) => {
    const { id, name, icon, link, children, status, open, selected } = menu;
    //console.log("MainMenuItemWithChild", menu);

    return (
      <li key={id}>
        <details id="disclosure-components" {...(open && { open: true })} onClick={(e) => handleClick(e, id, "TOGGLE")}>
          <summary className="group">
            <span>
              <menu.icon />
            </span>
            {name}
          </summary>
          <ul>
            {children.map((child) => (
              <ChildMenuItem key={child.id} menu={child} handleClick={handleClick} />
            ))}
          </ul>
        </details>
      </li>
    );
  };

  const MainMenuItemWithoutChild = ({ menu, handleClick }) => {
    const { id, name, icon, link, children, status, open, selected, onSelect } = menu;
    //console.log("MainMenuItemWithoutChild", menu);
    const handleOnClick = (e) => {
      if (onSelect) {
        onSelect(e);
      }
      handleClick(e, id, "SELECT");
    };
    // if (gateCode === "PORTAL" && name === "System Status") {
    //   return null; 
    // }
 
    return (
      <li key={id}>
        <a onClick={handleOnClick} className={twMerge("group", selected && ["active"])}>
          <span>
            <menu.icon />
          </span>{" "}
          <span>{name}</span>{" "}
        </a>
      </li>
    );
  };
  // const MainMenuItemWithoutChild = ({ menu, handleClick }) => {
  //   const { id, name, icon, link, children, status, open, selected, onSelect } = menu;
  
  //   const handleOnClick = (e) => {
  //     if (onSelect) {
  //       onSelect(e);
  //     }
  //     handleClick(e, id, "SELECT");
  //   };
  //   const gate ="portal"
  
  //   // Conditionally render the "System Status" item based on the gate value
  //   if (gate === "portal" && name === "System Status") {
  //     return null; // Exclude this item if gate is "portal"
  //   }
  
  //   return (
  //     <li key={id}>
  //       <a onClick={handleOnClick} className={twMerge("group", selected && ["active"])}>
  //         <span>
  //           <icon />
  //         </span>{" "}
  //         <span>{name}</span>{" "}
  //       </a>
  //     </li>
  //   );
  // };
  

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
