import React from "react";
import { Route } from "react-router-dom";
import paths from "../../paths";
import ProtectedPage from "../../protected_page";
import Layout from "../layout";
import TollLaneDetailReport from "../../../pages/report/detail_report";
import DailyTollLaneSummary from "../../../pages/report/class_report";
import SectionReport from "../../../pages/report/section_report";
import DailyLaneReport from "../../../pages/report/daily_lane_report";
import SectionDetailPage from "../../../pages/report/section_detail";

const ReportRoute = (
  <Route element={<Layout />}>
    <Route path={paths.detail_report} element={<ProtectedPage page={TollLaneDetailReport} />}></Route>
    {/* <Route
      path={paths.daily_shift_summary}
      element={<ProtectedPage page={DailyShiftSummaryReport} />}
    ></Route> */}
    <Route path={paths.class_report} element={<ProtectedPage page={DailyTollLaneSummary} />}></Route>
    <Route path={paths.section_report} element={<ProtectedPage page={SectionReport} />}></Route>
    <Route path={paths.daily_lane_report} element={<ProtectedPage page={DailyLaneReport} />}></Route>
    <Route path={paths.section_detail} element={<ProtectedPage page={SectionDetailPage} />}></Route>
    {/* <Route
      path={paths.daily_free_pass}
      element={<ProtectedPage page={DailyFreePassReport} />}
    ></Route>
    <Route
      path={paths.daily_free_pass_directions}
      element={<ProtectedPage page={DailyFreePassDirectionsReport} />}
    ></Route>

    <Route
      path={paths.daily_toll_gate_income_summary}
      element={<ProtectedPage page={DailyTollgateIncome} />}
    ></Route>

    <Route
      path={paths.daily_toll_lane_income_summary}
      element={<ProtectedPage page={DailyTollLaneSummary} />}
    ></Route> */}
  </Route>
);

export default ReportRoute;
