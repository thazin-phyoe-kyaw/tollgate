import React from "react";
import { Route } from "react-router-dom";
import paths from "../../paths";
import ProtectedPage from "../../protected_page";

import UpsertTollFarePage from "../../../pages/toll_fare/upsert_toll_fare_page";
import Layout from "../layout";
import TollFarePage from "../../../pages/toll_fare/toll_fare_page";

const Routes = (
  <Route path={paths.toll_fare} element={<Layout />}>
    <Route index element={<ProtectedPage page={TollFarePage} />} />
    <Route path={paths.toll_fare_edit} element={<UpsertTollFarePage />} />
  </Route>
);

export default Routes;
