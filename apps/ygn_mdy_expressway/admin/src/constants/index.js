import allConsts from "./constants.js";

// eslint-disable-next-line no-undef
//const env = process.env.NODE_ENV || "development";
//const constants = allConsts[env];
export const loadEnvVariables = () => {
  const dataApiUrl = import.meta.env.VITE_DATA_API;
  const imageBase = import.meta.env.VITE_IMAGE_BASE;
  const username = import.meta.env.VITE_DB_USERNAME;
  const password = import.meta.env.VITE_DB_PASSWORD;

  if (dataApiUrl && imageBase) {
    const constants = {
      DATA_API: dataApiUrl,
      IMAGE_BASE: imageBase,
      USERNAME: username,
      PASSWORD: password,
    };
    window._env_ = constants;
  } else {
    const env = window.location.hostname === "localhost" ? "development" : "production";
    const constants = allConsts[env];
    window._env_ = constants;
  }
  console.log(window._env_);
};

loadEnvVariables();

//import all_constants from "./constants.json";
//const env = process.env.NODE_ENV || "development";
//const constants = require(__dirname + "/constants.json")[env];

export const persistant_store_name = "tgms.admin";

export const axiosConfig = {
  headers: {
    "Content-Type": "application/json",
    charset: "utf8",
    Key: "2488fb9228ce529eb933674d135b561f13cff704",
  },
};

export const captionTypes = {
  D_INACTIVE_MSG: "Inactive Device Message",
  D_EXPIRED_MSG: "Expired Device Message",
  D_UNREG_MSG: "Unregistered Device Message",

  FBTP_CAPTION: "Feedback Type Page Caption",
  FBTP_FOOTER: "Feedback Type Page Footer",
  FBT_LABEL: "Feedback Type Label",

  FBBP_CAPTION: "Feedback Button Page Caption",
  FBBP_FOOTER: "Feedback Button Page Footer",
  FBB_LABEL: "Feedback Button Label",

  RP_MSG: "Response Page Message",
};

export const ROLES = {
  superadmin: "_admin",
  admin: "admin",
  manager: "manager",
  supervisor: "supervisor",
  cashier: "cashier",
  operator: "operator",
  all: "all",
};

export const userRoles = [
  { label: "Admin", value: ROLES.admin, level: 1 },
  { label: "Manager", value: ROLES.manager, level: 2 },
  { label: "Supervisor", value: ROLES.supervisor, level: 3 },
  { label: "Cashier", value: ROLES.cashier, level: 3 },
  { label: "Operator", value: ROLES.operator, level: 3 },
];
