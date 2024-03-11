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
  daily_tolllane_timerange: "/daily_tolllane_timerange",
  daily_shift_summary: "/daily_shift_summary",

  vehicle_db: "/vehicle_db",

  extracharge: "/extracharge",
  extracharge_create: "create",
  extracharge_edit: "edit/:id",
};

paths.combine = (...args) => {
  return args.reduce((final, current) => `${final}/${current}`, paths.home_base);
};

export default paths;
