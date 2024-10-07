/* eslint-disable react-hooks/exhaustive-deps */
import React, { useCallback, useEffect, useRef, useState } from "react";
import { produce } from "immer";
import { useNavigate, useLocation, Link } from "react-router-dom";
import { useAuth } from "../../auth/auth_provider";
import paths from "../../routes/paths";
import _ from "lodash";
import MainMenuItem from "./menu/main_menu_item";
import { getMenu } from "../../constants/menu_data";

const MainMenu = () => {
  const [activeMenu, setActiveMenu] = useState([]);
  const auth = useAuth();
  const navigate = useNavigate();
  const location = useLocation();
  const labelRef = useRef();
  const gateFromEnv = import.meta.env.VITE_GATE_CODE;

  const getActiveMenu = (menu) => {
    //console.log(location);
    const result = menu.filter((m) => m.link != paths.home).filter((m) => location.pathname.startsWith(m.link));
    if (result.length > 0) return result[0];
    return null;
  };

  const assignOnSelectFunction = (menu, id, onSelect) => {
    for (let index = 0; index < menu.length; index++) {
      const menuItem = menu[index];
      if (menuItem?.id === id) {
        const descriptor = Object.getOwnPropertyDescriptor(menuItem, "onSelect");
        if (!descriptor || descriptor.writable || descriptor.configurable) {
          menuItem.onSelect = onSelect;
        } else {
          console.error("Cannot assign onSelect to a read-only property.");
        }
        break;
      }
      if (menuItem.children) {
        assignOnSelectFunction(menuItem.children, id, onSelect);
      }
    }
  };

  const selectMenuItem = (menu, id) => {
    for (let index = 0; index < menu.length; index++) {
      const menuItem = menu[index];
      if (menuItem.id === id) {
        menuItem.selected = true;
        //break;
      } else {
        menuItem.selected = false;
      }
      if (menuItem.children) {
        selectMenuItem(menuItem.children, id);
      }
    }
  };

  const expandCollapseMenu = (menu, id) => {
    for (let index = 0; index < menu.length; index++) {
      const menuItem = menu[index];
      if (menuItem.id === id) {
        menuItem.open = true; // !menuItem.open;
        break;
      }
      if (menuItem.children) {
        expandCollapseMenu(menuItem.children, id);
      }
    }
  };

  const handleLogout = (e) => {
    auth.signOut();
    navigate(paths.home, { replace: true });
  };

  // const initializeMenu = () => {
  //   const menuToShow = getMenu(auth?.user?.roles);
  //   const currentMenu = getActiveMenu(menuToShow);

  //   if (currentMenu) {
  //     currentMenu.active = true;
  //   } else {
  //     menuToShow[0].active = true;
  //   }

  //   assignOnSelectFunction(menuToShow, "logout", handleLogout);
  //   setActiveMenu(menuToShow);
  // };
  const initializeMenu = () => {
    let menuToShow = getMenu(auth?.user?.roles);
  
    if (gateFromEnv !== "PORTAL") {
      menuToShow = menuToShow.filter((item) => item.name !== "Mobile User");
    }
  
    const currentMenu = getActiveMenu(menuToShow);
    
    if (currentMenu) {
      currentMenu.active = true;
    } else {
      menuToShow[0].active = true;
    }
  
    assignOnSelectFunction(menuToShow, "logout", handleLogout);
    setActiveMenu(menuToShow);
  };
  

  useEffect(() => {
    initializeMenu();
  }, []);

 

  const handleClickMenu = (e, m) => {
    console.log(m);
    setActiveMenu(
      produce((draft) => {
        for (let index = 0; index < draft.length; index++) {
          const menu = draft[index];
          menu.active = menu.name === m.name;
        }
      })
    );
    navigate(m.link, { replace: true });
  };

  const findMenu = (menuId) => {
    let requiredMenu = null;
    const findSelectedMenuRecursive = (menu) => {
      for (let index = 0; index < menu.length; index++) {
        const menuItem = menu[index];
        if (menuItem.id === menuId) {
          requiredMenu = menuItem;
          break;
        }
        if (menuItem.children) {
          findSelectedMenuRecursive(menuItem.children);
        }
      }
    };
    findSelectedMenuRecursive(activeMenu);
    return requiredMenu;
  };

  const mergeLink2 = (link1, link2) => {
    if (!link1) return link2;
    if (!link2) return link1;
    return `${link1}/${link2}`;
  };

  const findMenuLink2 = (menuId) => {
    const findMenuLinkRecursive = (menu, parentLink) => {
      let link = parentLink ?? "";
      for (let index = 0; index < menu.length; index++) {
        const menuItem = menu[index];
        if (menuItem.id === menuId && menuItem.link) {
          link = mergeLink2(parentLink, menuItem.link);
          console.log("found", menuItem.link, parentLink, link);
          break;
        }
        if (menuItem.children) {
          let tmpLink = mergeLink2(parentLink, menuItem.link);
          link = findMenuLinkRecursive(menuItem.children, tmpLink);
        }
      }
      return link;
    };
    const link = findMenuLinkRecursive(activeMenu, "");
    console.log("findMenuLink", menuId, link);
    return link;
  };

  const mergeLink = (link1, link2) => {
    if (!link1 && !link2) return "";
    if (!link1) return link2;
    if (!link2) return link1;
    return `${link1}/${link2}`;
  };

  const findMenuLink = (menuId) => {
    const findMenuLinkRecursive = (menu, parentLink) => {
      for (let index = 0; index < menu.length; index++) {
        const menuItem = menu[index];

        console.log(menuItem.id, menuId, menuItem.link, parentLink);

        // Construct the current link only if menuItem has a non-empty link.
        const currentLink = menuItem.link ? mergeLink(parentLink, menuItem.link) : parentLink;

        // Check if this is the matching menu item
        if (menuItem.id === menuId) {
          console.log("found", menuItem.link, parentLink, currentLink);
          // Return currentLink, which will be parentLink if menuItem.link is empty.
          return currentLink;
        }

        // Recursively search in children, if any
        if (menuItem.children) {
          // Pass currentLink to children. If menuItem.link is empty, it passes parentLink.
          const foundLink = findMenuLinkRecursive(menuItem.children, currentLink);
          if (foundLink) {
            // If a link is found in children, return it.
            return foundLink;
          }
        }
      }

      // Return null if the menu item is not found in this branch
      return null;
    };

    const link = findMenuLinkRecursive(activeMenu, "");
    console.log("findMenuLink", menuId, link);
    return link;
  };

  const handleMenuClick = (e, menuId, action) => {
    if (!action) action = "SELECT";

    //console.log("handleMenuClick", menuId, action);
    setActiveMenu(
      produce((draft) => {
        if (action === "EXPAND") {
          expandCollapseMenu(draft, menuId, true);
        } else if (action === "COLLAPSE") {
          expandCollapseMenu(draft, menuId, false);
        } else if (action === "TOGGLE") {
          expandCollapseMenu(draft, menuId);
        }

        if (action === "SELECT") {
          selectMenuItem(draft, menuId);
        }
      })
    );

    if (action === "SELECT") {
      e.preventDefault();
      e.stopPropagation();

      const menuLink = findMenuLink(menuId);
      if (menuLink) {
        navigate(menuLink);
      }
    }
  };

  return (
    <>
      <ul className="menu menu-sm lg:menu-md px-2 py-0">
        {/* <label ref={labelRef} htmlFor="place-selection" className="hidden" /> */}
        {activeMenu.map((m) => (
          <MainMenuItem key={m.id} menu={m} handleClick={handleMenuClick} />
        ))}
      </ul>
      {/* {activeMenu.length > 0 && (
        <ul className="menu menu-sm lg:menu-md px-4 py-0">
          <li></li>
          <li className="menu-title flex flex-row gap-4">
            <span className="text-base-content">
              <svg xmlns="http://www.w3.org/2000/svg" viewBox="0 0 20 20" fill="currentColor" className="w-5 h-5 text-fuchsia-600">
                <path
                  fillRule="evenodd"
                  d="M10 1a.75.75 0 01.75.75v1.5a.75.75 0 01-1.5 0v-1.5A.75.75 0 0110 1zM5.05 3.05a.75.75 0 011.06 0l1.062 1.06A.75.75 0 116.11 5.173L5.05 4.11a.75.75 0 010-1.06zm9.9 0a.75.75 0 010 1.06l-1.06 1.062a.75.75 0 01-1.062-1.061l1.061-1.06a.75.75 0 011.06 0zM3 8a.75.75 0 01.75-.75h1.5a.75.75 0 010 1.5h-1.5A.75.75 0 013 8zm11 0a.75.75 0 01.75-.75h1.5a.75.75 0 010 1.5h-1.5A.75.75 0 0114 8zm-6.828 2.828a.75.75 0 010 1.061L6.11 12.95a.75.75 0 01-1.06-1.06l1.06-1.06a.75.75 0 011.06 0zm3.594-3.317a.75.75 0 00-1.37.364l-.492 6.861a.75.75 0 001.204.65l1.043-.799.985 3.678a.75.75 0 001.45-.388l-.978-3.646 1.292.204a.75.75 0 00.74-1.16l-3.874-5.764z"
                  clipRule="evenodd"
                ></path>
              </svg>
            </span>{" "}
            <span>Actions</span>
          </li>
          <li key="logout">
            <label htmlFor="drawer" className="flex gap-4" onClick={handleLogout}>
              <span className="flex-none">
                <LogoutIcon />
              </span>
              <span className="flex-1">Logout</span>
            </label>
          </li>
        </ul>
      )} */}
    </>
  );
};

export default MainMenu;
