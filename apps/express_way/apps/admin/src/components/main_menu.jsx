/* eslint-disable react-hooks/exhaustive-deps */
import React, { useCallback, useEffect, useRef, useState } from "react";
import { produce } from "immer";
import { useNavigate, useLocation, Link } from "react-router-dom";
import { GateIcon, HomeIcon, LogoutIcon, MoneyOffIcon, ReportsIcon, ShiftIcon, TollFareIcon, UsersIcon } from "../assets/icons/svg_icons";
import { useAuth } from "../auth/auth_provider";
import paths from "../routes/paths";
import _ from "lodash";

const menuData = [
  {
    name: "Home",
    link: paths.home,
    icon: HomeIcon,
    roles: ["ADMIN", "MANAGER"],
    active: true,
  },
  {
    name: "Users",
    link: paths.user,
    icon: UsersIcon,
    roles: ["ADMIN", "MANAGER"],
    active: false,
  },
  // {
  //   name: "Toll Fares",
  //   link: paths.toll_fare,
  //   icon: TollFareIcon,
  //   roles: ["ADMIN", "MANAGER"],
  //   active: false,
  // },
  // {
  //   name: "Free Pass",
  //   link: paths.free_pass,
  //   icon: MoneyOffIcon,
  //   roles: ["ADMIN", "MANAGER"],
  //   active: false,
  // },
  // {
  //   name: "Toll Lane",
  //   link: paths.toll_lane,
  //   icon: GateIcon,
  //   roles: ["ADMIN", "MANAGER"],
  //   active: false,
  // },
  // {
  //   name: "Work Shift",
  //   link: paths.work_shift,
  //   icon: ShiftIcon,
  //   roles: ["ADMIN", "MANAGER"],
  //   active: false,
  // },
  {
    name: "Reports",
    link: paths.report,
    icon: ReportsIcon,
    roles: ["ADMIN", "MANAGER"],
    active: false,
  },
];

const MainMenu = () => {
  const [activeMenu, setActiveMenu] = useState([]);
  const auth = useAuth();
  const navigate = useNavigate();
  const location = useLocation();

  const labelRef = useRef();

  const getActiveMenu = (menu) => {
    //console.log(location);
    const result = menu.filter((m) => m.link != paths.home).filter((m) => location.pathname.startsWith(m.link));
    if (result.length > 0) return result[0];
    return null;
  };

  const initializeMenu = () => {
    const cloneMenu = _.cloneDeep(menuData);
    const menuToShow = filterByRole(cloneMenu);
    const currentMenu = getActiveMenu(menuToShow);
    // console.log(currentMenu);
    if (currentMenu) {
      for (let index = 0; index < menuToShow.length; index++) {
        const menuItem = menuToShow[index];
        menuItem.active = menuItem.name === currentMenu.name;
      }
    }

    setActiveMenu(menuToShow);
  };

  useEffect(() => {
    initializeMenu();
  }, []);

  useEffect(() => {
    initializeMenu();
  }, [auth.user]);

  const filterByRole = (menu) => {
    try {
      if (_.isEmpty(auth?.user)) {
        return [];
      } else {
        const user = auth?.user;
        const hasPlace = user?.places?.length > 0;
        if (hasPlace) {
          //console.log(hasPlace);
          const role = auth.user.role;
          const filteredMenu = menu.filter((m) => m.roles.some((r) => r === role));
          return filteredMenu;
        } else {
          return menu;
        }
      }
    } catch (err) {
      console.log(err);
    }
    return [];
  };

  const isEMSUser = () => (auth.user.places?.length === 0 ? true : false);

  const requirePlace = (m) => {
    if (m.name === "Users") {
      return !isEMSUser();
    }
    return !["Home", "Companies", "Places"].includes(m.name);
  };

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

  const handleLogout = (e) => {
    setActiveMenu(
      produce((draft) => {
        for (let index = 0; index < draft.length; index++) {
          const menu = draft[index];
          menu.active = menu.name === draft[0].name;
        }
      })
    );
    auth.signOut();
    navigate(paths.home, { replace: true });
  };

  return (
    <>
      <ul className="menu menu-sm lg:menu-md px-4 py-0">
        {/* <li className="menu-title">
        <span>Navigation</span>
      </li> */}
        <label ref={labelRef} htmlFor="place-selection" className="hidden" />
        {activeMenu.map((m) => (
          <li key={m.name}>
            <label htmlFor="drawer" className={`flex gap-4 ${m.active && "active"}`} onClick={(e) => handleClickMenu(e, m)}>
              <span className="flex-none">
                <m.icon />
              </span>
              <span className="flex-1">{m.name}</span>
            </label>
          </li>
        ))}
      </ul>
      {activeMenu.length > 0 && (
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
      )}
    </>
  );
};

export default MainMenu;
