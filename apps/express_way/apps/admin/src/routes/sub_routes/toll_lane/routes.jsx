import React from "react";
import { Route } from "react-router-dom";
import paths from "../../paths";
import ProtectedPage from "../../protected_page";

import Layout from "../layout";
import TollLanePage from "../../../pages/toll_lane/toll_lane_page";

const Routes = (
  <Route path={paths.toll_lane} element={<Layout />}>
    <Route index element={<ProtectedPage page={TollLanePage} />} />
  </Route>
);

export default Routes;
