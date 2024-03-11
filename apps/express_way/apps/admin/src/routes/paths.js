const paths = {
  //home
  home: "/",
  getHomeFullPath: (subPath) => `/${subPath}`,
  login: "login",

  user: "/user",
  user_create: "create",
  user_edit: "edit/:id",
  getUserEdit: (id) => `edit/${id}`,
  user_update_password: "update_password/:id",
  getUserUpdatePassword: (id) => `update_password/${id}`,

  tollfare: "/tollfare",

  free_pass: "/freepass",
  free_pass_create: "create",
  free_pass_edit: "edit/:id",
  getFreePassEdit: (id) => `edit/${id}`,

  report: "/report",
  detail_report: "detail",
  class_report: "class",
  lane_report: "lane",
  cashier_report: "cashier",
  summary_report: "summary_report",
  free_pass_report: "free_pass_report",

  toll_fare: "/tollfare",
  toll_fare_edit: "edit/:id",
  getTollFareEdit: (id) => `edit/${id}`,

  toll_lane: "/tolllane",

  work_shift: "/workshift",
};

export default paths;
