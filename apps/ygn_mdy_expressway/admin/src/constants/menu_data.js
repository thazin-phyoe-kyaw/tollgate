import _ from "lodash";
import { BankIcon, GameItemIcon, HomeIcon, LogoutIcon, UsersIcon } from "../assets/icons/svg_icons";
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
  // {
  //   id: "users",
  //   name: "Operators",
  //   icon: UsersIcon,
  //   roles: [ROLES.superadmin, ROLES.admin, ROLES.manager],
  //   link: paths.user,
  //   active: false,
  //   open: false,
  //   children: [
  //     {
  //       id: "users.list",
  //       name: "List",
  //       link: paths.user_list,
  //       roles: [ROLES.superadmin, ROLES.admin, ROLES.manager],
  //       active: true,
  //     },
  //     {
  //       id: "users.create",
  //       name: "Create",
  //       link: paths.user_create,
  //       roles: [ROLES.superadmin, ROLES.admin, ROLES.manager],
  //       active: true,
  //     },
  //   ],
  // },
  // {
  //   id: "extracharge",
  //   name: "ExtraCharge",
  //   link: paths.extracharge,
  //   icon: MoneyIconBlack,
  //   roles: [ROLES.superadmin, ROLES.admin, ROLES.manager],
  //   active: true,
  // },
  // {
  //   id: "extracharge",
  //   name: "ExtraCharge",
  //   icon: TransactionIcon,
  //   roles: [ROLES.superadmin, ROLES.admin, ROLES.manager],
  //   link: paths.extracharge,
  //   active: false,
  //   open: false,
  //   children: [
  //     {
  //       id: "extracharge.list",
  //       name: "List",
  //       link: paths.extracharge,
  //       roles: [ROLES.superadmin, ROLES.admin, ROLES.manager],
  //       active: true,
  //     },
  //     {
  //       id: "players.create",
  //       name: "Create",
  //       link: paths.player_create,
  //       roles: [ROLES.superadmin, ROLES.admin, ROLES.manager],
  //       active: true,
  //     },
  //   ],
  // },

  // {
  //   id: "separator1",
  // },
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
            name: " Detail Report",
            link: paths.detail_report,
            roles: [ROLES.superadmin, ROLES.admin, ROLES.manager],
            active: true,
          },
          {
            id: "tolllane.class",
            name: " Class Report",
            link: paths.class_report,
            roles: [ROLES.superadmin, ROLES.admin, ROLES.manager],
            active: true,
          },
          {
            id: "tolllane.section",
            name: "Section Report",
            link: paths.section_report,
            roles: [ROLES.superadmin, ROLES.admin, ROLES.manager],
            active: true,
          },
          // {
          //   id: "tolllane.timerange",
          //   name: "Daily Toll Lane(Time Range)",
          //   link: paths.daily_tolllane_timerange,
          //   roles: [ROLES.superadmin, ROLES.admin, ROLES.manager],
          //   active: true,
          // },
          // {
          //   id: "tolllane.tolllane",
          //   name: "Daily Toll Lane Summary",
          //   link: paths.detail_report,
          //   roles: [ROLES.superadmin, ROLES.admin, ROLES.manager],
          //   active: true,
          // },
          // {
          //   id: "tolllane.shiftsummary",
          //   name: "Daily Shift Summary",
          //   link: paths.daily_shift_summary,
          //   roles: [ROLES.superadmin, ROLES.admin, ROLES.manager],
          //   active: true,
          // },
          // {
          //   id: "tolllane.freepass",
          //   name: "Daily Free Pass Report (By Type)",
          //   link: paths.daily_free_pass,
          //   roles: [ROLES.superadmin, ROLES.admin, ROLES.manager],
          //   active: true,
          // },
          // {
          //   id: "tolllane.freepassdirections",
          //   name: "Daily Toll Report (Free)",
          //   link: paths.daily_free_pass_directions,
          //   roles: [ROLES.superadmin, ROLES.admin, ROLES.manager],
          //   active: true,
          // },
          // {
          //   id: "tolllane.dailytollgateincome",
          //   name: "Daily Tollgate Income Summary",
          //   link: paths.daily_toll_gate_income_summary,
          //   roles: [ROLES.superadmin, ROLES.admin, ROLES.manager],
          //   active: true,
          // },
          // {
          //   id: "tolllane.dailytolllaneincome",
          //   name: "Daily Toll Lane Income Summary",
          //   link: paths.daily_toll_lane_income_summary,
          //   roles: [ROLES.superadmin, ROLES.admin, ROLES.manager],
          //   active: true,
          // },
        ],
      },
    ],
  },

  {
    id: "separator2",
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

export default getMenu;
