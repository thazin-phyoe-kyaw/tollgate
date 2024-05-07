const paths = {
  //home
  home_base: "/",
  getHomeFullPath: (subPath) => `/${subPath}`,
  home: "/",
  login: "/login",

  user: "/user",
  user_create: "create",
  user_edit: "edit/:id",
  getUserEdit: (id) => `edit/${id}`,
  user_update_password: "update_password/:id",
  getUserUpdatePassword: (id) => `update_password/${id}`,

  tollfare: "/tollfare",
  tollfare_create: "create",
  tollfare_edit: "edit/:id",

  daily_tolllane_detail: "/daily_tolllane_detail",
  // daily_tolllane_timerange: "/daily_tolllane_timerange",
  daily_toll_lane_summary :"/daily-toll-lane_summary",
  daily_shift_summary: "/daily_shift_summary",
  daily_free_pass:"/daily-free-pass",
  daily_free_pass_directions:"/daily-free-pass_directions",
  daily_toll_gate_income_summary :"/daily-toll-gate-income_summary",
  daily_toll_lane_income_summary:"/daily_toll_lane_income_summary",
  daily_vehicle_report:"/daily_vehicle_report",
  daily_vehicle_class_change_report:"/daily_vehicle_class_change_report",
  daily_toll_extra_charge :"/daily_toll_extra_charge_report",

  vehicle_db: "/vehicle_db",

  extracharge: "/extracharge",
  extracharge_create: "create",
  extracharge_edit: "edit/:id",
};

paths.combine = (...args) => {
  return args.reduce((final, current) => `${final}/${current}`, paths.home_base);
};

export default paths;
