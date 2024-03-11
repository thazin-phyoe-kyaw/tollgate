import React from "react";
import { Route } from "react-router-dom";
import paths from "../../paths";
import ProtectedPage from "../../protected_page";
import TollLaneDetailReport from "../../../pages/report/daily_tolllane_detail";
import DailySummaryReport from "../../../pages/report/daily_shift_summary";
import Layout from "../layout";

const ReportRoute = (
  <Route element={<Layout />}>
    <Route path={paths.daily_tolllane_detail} element={<ProtectedPage page={TollLaneDetailReport} />}></Route>
    <Route path={paths.daily_shift_summary} element={<ProtectedPage page={DailySummaryReport} />}></Route>
  </Route>
);

export default ReportRoute;
