import _ from "lodash";
import { BankIcon, DataIcon, GameItemIcon, HomeIcon, LogoutIcon, NetworkIcon, UsersIcon } from "../assets/icons/svg_icons";
import paths from "../routes/paths";
import { ROLES } from "./index";

const menuData = [
  {
    id: "home",
    name: "Home",
    link: paths.home,
    icon: HomeIcon,
    roles: [ROLES.all],
    active: true,
  },
  {
    id: "reports",
    name: "Reports",
    icon: GameItemIcon,
    roles: [ROLES.superadmin, ROLES.admin, ROLES.manager],
    link: "",
    active: false,
    open: false,
    children: [
      {
        id: "tolllane",
        name: "Toll Lane",
        icon: BankIcon,
        roles: [ROLES.superadmin, ROLES.admin, ROLES.manager],
        active: true,
        children: [
          {
            id: "tolllane.detail",
            name: "Detail Report",
            link: paths.detail_report,
            roles: [ROLES.superadmin, ROLES.admin, ROLES.manager],
            active: true,
          },
          {
            id: "tolllane.classchange",
            name: "Class Change Report",
            link: paths.class_change,
            roles: [ROLES.superadmin, ROLES.admin, ROLES.manager],
            active: true,
          },
          // CLOSE TEMP
          // {
          //   id: "tolllane.section",
          //   name: "Section Report",
          //   link: paths.section_report,
          //   roles: [ROLES.superadmin, ROLES.admin, ROLES.manager],
          //   active: true,
          // },
          // {
          //   id: "tolllane.lane_report",
          //   name: "Daily Lane Report",
          //   link: paths.daily_lane_report,
          //   roles: [ROLES.superadmin, ROLES.admin, ROLES.manager],
          //   active: true,
          // },
          // {
          //   id: "tolllane.class",
          //   name: "Class Report",
          //   link: paths.class_report,
          //   roles: [ROLES.superadmin, ROLES.admin, ROLES.manager],
          //   active: true,
          // },
          // {
          //   id: "tolllane.barrier_action",
          //   name: "Barrier Action",
          //   link: paths.barrier_action,
          //   roles: [ROLES.superadmin, ROLES.admin, ROLES.manager],
          //   active: true,
          // },
        ],
      },
    ],
  },
  // {
  //   id: "separator1",
  // },
  // CLOSE TEMP
  // {
  //   id: "network_monitor",
  //   name: "System Status",
  //   link: paths.network_monitor,
  //   icon: NetworkIcon,
  //   roles: [ROLES.all],
  //   active: true,
  // },
  {
    id: "separator2",
  },
  {
    id: "mobile user",
    name: "Mobile User",
    link: paths.mobile_user,
    icon: UsersIcon,
    roles: [ROLES.all],
    active: true,
  },
  // {
  //   id: "separator3",
  // },
  // {
  //   id: "Data Entry",
  //   name: "Data Entry",
  //   link: paths.data_entry,
  //   icon: DataIcon,
  //   roles: [ROLES.all],
  //   active: true,
  // },
  {
    id: "separator4",
  },
  {
    id: "logout",
    name: "Logout",
    icon: LogoutIcon,
    active: true,
    onSelect: () => {},
    roles: [ROLES.all],
  },
];

const filterMenuByRoles = (menu, roles) => {
  return menu.filter((item) => {
    if (item.roles) {
      const hasRole = item.roles.includes(ROLES.all) || item.roles?.some((role) => roles.includes(role));
      if (!hasRole) return false;
    }

    // If the item has children, recursively filter the children
    if (item.children) {
      item.children = filterMenuByRoles(item.children, roles);
    }

    return true;
  });
};

let filteredMenu = null;
const getMenu = (userRoles) => {
  console.log("User Roles", userRoles);
  if (!filteredMenu) {
    if (userRoles === undefined) {
      filteredMenu = _.cloneDeep(menuData);
    } else {
      const temp = filterMenuByRoles(menuData, userRoles);
      filteredMenu = _.cloneDeep(temp);
    }
  }
  console.log("Filtered Menu", filteredMenu);
  return filteredMenu;
};
const assignOnSelectFunction = (menuItem, onSelectFunction) => {
  const descriptor = Object.getOwnPropertyDescriptor(menuItem, "onSelect");
  if (descriptor && descriptor.writable) {
    menuItem.onSelect = onSelectFunction;
  } else {
    console.error("Cannot assign onSelect to a read-only property.");
  }
};

// Assuming you have a method to initialize the menu
const initializeMenu = (userRoles) => {
  const menu = getMenu(userRoles);
  menu.forEach((item) => {
    if (item.id === "logout") {
      assignOnSelectFunction(item, () => {
        console.log("Logout function triggered");
        // Your logout logic here
      });
    }
    if (item.children) {
      item.children.forEach((subItem) => {
        // Recursively set onSelect if needed
        if (subItem.id === "someChildId") {
          assignOnSelectFunction(subItem, () => {
            console.log("Child function triggered");
            // Your child logic here
          });
        }
      });
    }
  });
  return menu;
};

export { initializeMenu, getMenu };
