import React from "react";
import { Route } from "react-router-dom";
import paths from "../../paths";
import ProtectedPage from "../../protected_page";
import NetworkMonitorPage from "../../../pages/networkmonitor/network_monitor_page";
import Layout from "../layout";

const NeworkMonitorRoutes = (

  <Route path={paths.network_monitor} element={<Layout />}>
    <Route index element={<ProtectedPage page={NetworkMonitorPage} />} />
  </Route>
);

export default NeworkMonitorRoutes;
