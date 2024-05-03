import React from "react";
import { Route } from "react-router-dom";
import paths from "../../paths";
import ProtectedPage from "../../protected_page";

import HomePage from "../../../pages/home/home_page";
import LoginPage from "../../../pages/login/login_page";
import Layout from "../layout";

const HomeRoutes = (
  <Route path={paths.home} element={<Layout />}>
    <Route index element={<ProtectedPage page={HomePage} />} />
    <Route path={paths.login} element={<LoginPage />} />
  </Route>
);

export default HomeRoutes;
