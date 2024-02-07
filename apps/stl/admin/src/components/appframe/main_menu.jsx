/* eslint-disable react-hooks/exhaustive-deps */
import React, { useCallback, useEffect, useRef, useState } from "react";
import { produce } from "immer";
import { useNavigate, useLocation, Link } from "react-router-dom";
import {
  AvatarIcon,
  AwardIcon,
  Cards2Icon,
  CardsIcon,
  GameLogicIcon,
  GameRoomIcon,
  GameRoomTypeIcon,
  GamesIcon,
  HomeIcon,
  LogoutIcon,
  PlayersIcon,
  TournamentIcon,
  UsersIcon,
  GameItemIcon,
  CategoryIcon,
  GameItemIcon2,
  GameItemIcon3,
  FinaceIcon,
  BankIcon,
  TopupIcon,
  TransactionIcon,
  ItemStoreIcon,
} from "../../assets/icons/svg_icons";
import { useAuth } from "../../auth/auth_provider";
import paths from "../../routes/paths";
import _ from "lodash";
import MainMenuItem from "./menu/main_menu_item";

const menuData = [
  {
    id: "home",
    name: "Home",
    link: paths.home,
    icon: HomeIcon,
    roles: ["ADMIN", "MANAGER"],
    active: true,
  },
  {
    id: "users",
    name: "Users",
    icon: UsersIcon,
    roles: ["ADMIN", "MANAGER"],
    link: paths.user,
    active: false,
    open: false,
    children: [
      {
        id: "users.list",
        name: "List",
        link: paths.user_list,
        roles: ["ADMIN", "MANAGER"],
        active: true,
      },
      {
        id: "users.create",
        name: "Create",
        link: paths.user_create,
        roles: ["ADMIN", "MANAGER"],
        active: true,
      },
    ],
  },
  {
    id: "players",
    name: "Players",
    icon: PlayersIcon,
    roles: ["ADMIN", "MANAGER"],
    link: paths.player,
    active: false,
    open: false,
    children: [
      {
        id: "players.list",
        name: "List",
        link: paths.player_list,
        roles: ["ADMIN", "MANAGER"],
        active: true,
      },
      {
        id: "players.create",
        name: "Create",
        link: paths.player_create,
        roles: ["ADMIN", "MANAGER"],
        active: true,
      },
    ],
  },
  {
    id: "games",
    name: "Games",
    icon: GamesIcon,
    roles: ["ADMIN", "MANAGER"],
    link: "",
    active: false,
    open: false,
    children: [
      {
        id: "games.game_type",
        name: "Game Types",
        icon: CardsIcon,
        roles: ["ADMIN", "MANAGER"],
        link: paths.game_type,
        active: true,
        children: [
          {
            id: "games.game_type.list",
            name: "List",
            link: paths.game_type_list,
            roles: ["ADMIN", "MANAGER"],
            active: true,
          },
          {
            id: "games.game_type.create",
            name: "Create",
            link: paths.game_type_create,
            roles: ["ADMIN", "MANAGER"],
            active: true,
          },
        ],
      },
      {
        id: "games.game_logic",
        name: "Game Logic",
        icon: GameLogicIcon,
        roles: ["ADMIN", "MANAGER"],
        link: paths.game_logic,
        active: true,
        children: [
          {
            id: "games.game_logic.list",
            name: "List",
            link: paths.game_logic_list,
            roles: ["ADMIN", "MANAGER"],
            active: true,
          },
          {
            id: "games.game_logic.create",
            name: "Create",
            link: paths.game_logic_create,
            roles: ["ADMIN", "MANAGER"],
            active: true,
          },
        ],
      },
      {
        id: "games.game_room_type",
        name: "Game Room Types",
        icon: GameRoomTypeIcon,
        roles: ["ADMIN", "MANAGER"],
        link: paths.game_room_type,
        active: true,
        children: [
          {
            id: "games.game_room_type.list",
            name: "List",
            link: paths.game_room_type_list,
            roles: ["ADMIN", "MANAGER"],
            active: true,
          },
          {
            id: "games.game_room_type.create",
            name: "Create",
            link: paths.game_room_type_create,
            roles: ["ADMIN", "MANAGER"],
            active: true,
          },
        ],
      },
      // {
      //   id: "games.game",
      //   name: "Game",
      //   icon: GameRoomIcon,
      //   roles: ["ADMIN", "MANAGER"],
      //   link: paths.game,
      //   active: true,
      //   children: [
      //     {
      //       id: "games.game.list",
      //       name: "List",
      //       link: paths.game_list,
      //       roles: ["ADMIN", "MANAGER"],
      //       active: true,
      //     },
      //     {
      //       id: "games.game.create",
      //       name: "Create",
      //       link: paths.game_create,
      //       roles: ["ADMIN", "MANAGER"],
      //       active: true,
      //     },
      //   ],
      // },
    ],
  },
  {
    id: "avatar",
    name: "Avatars",
    icon: AvatarIcon,
    roles: ["ADMIN", "MANAGER"],
    link: paths.avatar,
    active: false,
    open: false,
    children: [
      {
        id: "avatar.list",
        name: "List",
        link: paths.avatar_list,
        roles: ["ADMIN", "MANAGER"],
        active: true,
      },
      {
        id: "avatar.create",
        name: "Create",
        link: paths.avatar_create,
        roles: ["ADMIN", "MANAGER"],
        active: true,
      },
    ],
  },
  {
    id: "award",
    name: "Award",
    icon: AwardIcon,
    roles: ["ADMIN", "MANAGER"],
    link: paths.award,
    active: false,
    open: false,
    children: [
      {
        id: "award.list",
        name: "List",
        link: paths.award_list,
        roles: ["ADMIN", "MANAGER"],
        active: true,
      },
      {
        id: "award.create",
        name: "Create",
        link: paths.award_create,
        roles: ["ADMIN", "MANAGER"],
        active: true,
      },
    ],
  },
  {
    id: "tournament",
    name: "Tournament",
    icon: TournamentIcon,
    roles: ["ADMIN", "MANAGER"],
    link: paths.tournament,
    active: false,
    open: false,
    children: [
      {
        id: "tournament.list",
        name: "List",
        link: paths.tournament_list,
        roles: ["ADMIN", "MANAGER"],
        active: true,
      },
      {
        id: "tournament.create",
        name: "Create",
        link: paths.tournament_create,
        roles: ["ADMIN", "MANAGER"],
        active: true,
      },
    ],
  },
  {
    id: "card",
    name: "Card",
    icon: CardsIcon,
    roles: ["ADMIN", "MANAGER"],
    link: paths.card,
    active: false,
    open: false,
    children: [
      {
        id: "card.list",
        name: "List",
        link: paths.card_list,
        roles: ["ADMIN", "MANAGER"],
        active: true,
      },
      {
        id: "card.create",
        name: "Create",
        link: paths.card_create,
        roles: ["ADMIN", "MANAGER"],
        active: true,
      },
    ],
  },
  {
    id: "card_set",
    name: "Card Sets",
    icon: Cards2Icon,
    roles: ["ADMIN", "MANAGER"],
    link: paths.card_set,
    active: false,
    open: false,
    children: [
      {
        id: "card_set.list",
        name: "List",
        link: paths.card_set_list,
        roles: ["ADMIN", "MANAGER"],
        active: true,
      },
      {
        id: "card_set.create",
        name: "Create",
        link: paths.card_set_create,
        roles: ["ADMIN", "MANAGER"],
        active: true,
      },
    ],
  },
  {
    id: "game_items",
    name: "Game Items",
    icon: GameItemIcon,
    roles: ["ADMIN", "MANAGER"],
    link: "",
    active: false,
    open: false,
    children: [
      {
        id: "game_items.game_item_category",
        name: "Game Item Category",
        icon: CategoryIcon,
        roles: ["ADMIN", "MANAGER"],
        link: paths.game_item_category,
        active: true,
        children: [
          {
            id: "game_items.game_item_category.list",
            name: "List",
            link: paths.game_item_category_list,
            roles: ["ADMIN", "MANAGER"],
            active: true,
          },
          {
            id: "game_items.game_item_category.create",
            name: "Create",
            link: paths.game_item_category_create,
            roles: ["ADMIN", "MANAGER"],
            active: true,
          },
        ],
      },
      {
        id: "game_items.game_items",
        name: "Game Item",
        icon: GameItemIcon3,
        roles: ["ADMIN", "MANAGER"],
        link: paths.game_item,
        active: true,
        children: [
          {
            id: "game_items.game_items.list",
            name: "List",
            link: paths.game_item_list,
            roles: ["ADMIN", "MANAGER"],
            active: true,
          },
          {
            id: "game_items.game_items.create",
            name: "Create",
            link: paths.game_item_create,
            roles: ["ADMIN", "MANAGER"],
            active: true,
          },
        ],
      },
      {
        id: "game_items.item_store",
        name: "Item Stores",
        icon: ItemStoreIcon,
        roles: ["ADMIN", "MANAGER"],
        link: paths.item_store,
        active: true,
        children: [
          {
            id: "game_items.item_store.list",
            name: "List",
            link: paths.item_store_list,
            roles: ["ADMIN", "MANAGER"],
            active: true,
          },
          {
            id: "game_items.item_store.create",
            name: "Create",
            link: paths.item_store_create,
            roles: ["ADMIN", "MANAGER"],
            active: true,
          },
        ],
      },
    ],
  },
  // {
  //   id: "reports",
  //   name: "Reports",
  //   icon: ReportsIcon,
  //   roles: ["ADMIN", "MANAGER"],
  //   link: paths.report,
  //   active: false,
  //   open: false,
  //   children: [
  //     {
  //       id: "reports.daily_reports",
  //       name: "Daily Reports",
  //       icon: DailyIcon,
  //       roles: ["ADMIN", "MANAGER"],
  //       active: true,
  //       children: [
  //         {
  //           id: "reports.daily_reports.detail",
  //           name: "Detail",
  //           link: paths.cashier_report,
  //           roles: ["ADMIN", "MANAGER"],
  //           active: true,
  //         },
  //         {
  //           id: "reports.daily_reports.summary_by_class",
  //           name: "Summart by Class",
  //           link: paths.class_report,
  //           roles: ["ADMIN", "MANAGER"],
  //           active: true,
  //         },
  //       ],
  //     },
  //     {
  //       id: "reports.monthly_reports",
  //       name: "Monthly Reports",
  //       icon: MonthlyIcon,
  //       roles: ["ADMIN", "MANAGER"],
  //       active: true,
  //       children: [
  //         {
  //           id: "reports.monthly_reports.summary_by_cashier",
  //           name: "Summary by Casher",
  //           link: paths.cashier_report,
  //           roles: ["ADMIN", "MANAGER"],
  //           active: true,
  //         },
  //         {
  //           id: "reports.monthly_reports.summary_by_class",
  //           name: "Summart by Class",
  //           link: paths.class_report,
  //           roles: ["ADMIN", "MANAGER"],
  //           active: true,
  //         },
  //       ],
  //     },
  //   ],
  // },
  {
    id: "separator1",
  },
  {
    id: "finance_datas",
    name: "finance Data",
    icon: FinaceIcon,
    roles: ["ADMIN", "MANAGER"],
    link: "",
    active: false,
    open: false,
    children: [
      {
        id: "bank",
        name: "Bank",
        icon: BankIcon,
        roles: ["ADMIN", "MANAGER"],
        link: paths.bank,
        active: true,
        children: [
          {
            id: "bank.list",
            name: "List",
            link: paths.bank_list,
            roles: ["ADMIN", "MANAGER"],
            active: true,
          },
          {
            id: "bank.create",
            name: "Create",
            link: paths.bank_create,
            roles: ["ADMIN", "MANAGER"],
            active: true,
          },
        ],
      },
      {
        id: "topup",
        name: "TopUp List",
        icon: TopupIcon,
        roles: ["ADMIN", "MANAGER"],
        link: paths.topup,
        active: true,
        children: [
          {
            id: "topup.list",
            name: "List",
            link: paths.topup_list,
            roles: ["ADMIN", "MANAGER"],
            active: true,
          },
        ],
      },
      // {
      //   id: "game_items.game_items",
      //   name: "Transaction",
      //   icon: TransactionIcon,
      //   roles: ["ADMIN", "MANAGER"],
      //   link: paths.game_item,
      //   active: true,
      //   children: [
      //     {
      //       id: "game_items.game_items.list",
      //       name: "List",
      //       link: paths.game_item_list,
      //       roles: ["ADMIN", "MANAGER"],
      //       active: true,
      //     },
      //     {
      //       id: "game_items.game_items.create",
      //       name: "Create",
      //       link: paths.game_item_create,
      //       roles: ["ADMIN", "MANAGER"],
      //       active: true,
      //     },
      //   ],
      // },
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

  const assignOnSelectFunction = (menu, id, onSelect) => {
    for (let index = 0; index < menu.length; index++) {
      const menuItem = menu[index];
      if (menuItem.id === id) {
        menuItem.onSelect = onSelect;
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

  const handleLogout = (e) => {
    auth.signOut();
    navigate(paths.home, { replace: true });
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

    assignOnSelectFunction(menuToShow, "logout", handleLogout);

    setActiveMenu(menuToShow);
  };

  useEffect(() => {
    initializeMenu();
  }, []);

  useEffect(() => {
    initializeMenu();
  }, [auth.user]);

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
      <ul className="menu menu-sm lg:menu-md px-4 py-0">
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
