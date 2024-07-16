import { useEffect } from "react";
import { Route, Routes, useLocation, useNavigate } from "react-router-dom";

import paths from "./paths";
import { useAuth } from "../auth/auth_provider";
import HomeRoutes from "./sub_routes/home/routes";
import UserRoutes from "./sub_routes/user/routes";
import ReportRoute from "./sub_routes/report/routes";
import GateRoute from "./sub_routes/gatedetail/routes";
import NeworkMonitorRoutes from "./sub_routes/networkmonitor/routes";
import BarrierActionRoute from "./sub_routes/barrieraction/routes";
import DataEntryRoutes from "./sub_routes/dataentry/routes";

export const AppRoutes = (props) => {
  const auth = useAuth();
  const location = useLocation();

  useEffect(() => {
    //let newLocation = paths.home;
    if (location.pathname === paths.login) return;
  }, [location.pathname]);

  return (
    <Routes>
      {HomeRoutes}
      {UserRoutes}
      {ReportRoute}
      {GateRoute}
      {NeworkMonitorRoutes}
      {BarrierActionRoute}
      {DataEntryRoutes}
    </Routes>
  );
};

export default AppRoutes;
