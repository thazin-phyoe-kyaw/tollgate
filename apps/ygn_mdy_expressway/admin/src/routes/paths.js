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
};

paths.combine = (...args) => {
  return args.reduce((final, current) => `${final}/${current}`, paths.home_base);
};

export default paths;
