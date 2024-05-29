import React from "react";
import { Route } from "react-router-dom";
import paths from "../../paths";
import ProtectedPage from "../../protected_page";
import Layout from "../layout";

import GateDetail from "../../../pages/gatedetail/gatedetail";

const GateRoute = (
  <Route element={<Layout />}>
    <Route
      path={paths.gate_detail}
      element={<ProtectedPage page={GateDetail} />}
    ></Route>
  </Route>
);

export default GateRoute;
