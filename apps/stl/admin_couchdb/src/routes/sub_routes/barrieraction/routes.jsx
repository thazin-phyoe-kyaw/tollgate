import React from "react";
import { Route } from "react-router-dom";
import paths from "../../paths";
import ProtectedPage from "../../protected_page";
import Layout from "../layout";

import BarrierAction from "../../../pages/report/barrier_action";

const BarrierActionRoute = (
  <Route element={<Layout />}>
    <Route path={paths.barrier_action} element={<ProtectedPage page={BarrierAction} />}></Route>
  </Route>
);

export default BarrierActionRoute;
