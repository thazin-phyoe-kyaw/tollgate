const paths = {
  //home
  home_base: "/",
  getHomeFullPath: (subPath) => `/${subPath}`,
  home: "/",
  login: "/login",
  gate_detail: "/gate_detail",

  user: "/user",
  user_create: "create",
  user_edit: "edit/:id",
  getUserEdit: (id) => `edit/${id}`,
  user_update_password: "update_password/:id",
  getUserUpdatePassword: (id) => `update_password/${id}`,

  network_monitor: "/network_monitor",

  // reports
  detail_report: "/detail_report",
  daily_shift_summary: "/daily_shift_summary",
  class_report: "/class_report",
  section_report: "/section_report",
  daily_lane_report: "/daily_lane_report",
  daily_free_pass: "/daily_free_pass",
  daily_free_pass_directions: "/daily_free_pass_directions",
  daily_toll_gate_income_summary: "/daily_toll_gate_income_summary",
  section_detail:"/section_detail",
  daily_toll_lane_income_summary: "/daily_toll_lane_income_summary",
  barrier_action: "/barrier_action",
  mobile_user: "/mobile_user",
  data_entry:"/data_entry"
};

paths.combine = (...args) => {
  return args.reduce((final, current) => `${final}/${current}`, paths.home_base);
};

export default paths;
