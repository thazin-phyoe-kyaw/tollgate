import { useEffect } from "react";
import { Route, Routes, useLocation, useNavigate } from "react-router-dom";

import paths from "./paths";
import { useAuth } from "../auth/auth_provider";
import HomeRoutes from "./sub_routes/home/routes";
import UserRoutes from "./sub_routes/user/routes";
import ReportRoutes from "./sub_routes/report/route";
import FreePassRoutes from "./sub_routes/free_pass/routes";
import TollFareRoutes from "./sub_routes/toll_fare/routes";
import TollLaneRoutes from "./sub_routes/toll_lane/routes";
import WorkShiftRoutes from "./sub_routes/work_shift/routes";

export const AppRoutes = (props) => {
  const auth = useAuth();
  const navigate = useNavigate();
  const location = useLocation();

  const role = auth.user?.role;

  useEffect(() => {
    let newLocation = paths.home;
    if (location.pathname === paths.login) return;
  }, [location.pathname]);

  return (
    <Routes>
      {HomeRoutes}
      {UserRoutes}
      {ReportRoutes}
      {FreePassRoutes}
      {TollFareRoutes}
      {TollLaneRoutes}
      {WorkShiftRoutes}
    </Routes>
  );
};

export default AppRoutes;
