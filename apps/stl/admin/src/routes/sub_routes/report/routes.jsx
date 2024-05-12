import React from "react";
import { Route } from "react-router-dom";
import paths from "../../paths";
import ProtectedPage from "../../protected_page";
import TollLaneDetailReport from "../../../pages/report/daily_tolllane_detail";
import DailySummaryReport from "../../../pages/report/daily_shift_summary";
import Layout from "../layout";
import DailyFreePass from "../../../pages/report/daily_free_pass";
import DailyFreePassDirectionsReport from "../../../pages/report/daily_free_pass_directions";
import DailyTollgateIncome from "../../../pages/report/daily_toll_gate_income_summary";
import DailyTollLaneSummary from "../../../pages/report/daily_toll_lane_summary";
import DailyLaneIncome from "../../../pages/report/daily_lane_income";
import DailyVehicleReport from "../../../pages/report/daily_vehicle_report";
import DailyVehicleClassChangeReport from "../../../pages/report/daily_vehicle_class_change_report";
import DailyTollExtraChargeReport from "../../../pages/report/daily_toll_extra_charge_report";

const ReportRoute = (
  <Route element={<Layout />}>
    <Route
      path={paths.daily_tolllane_detail}
      element={<ProtectedPage page={TollLaneDetailReport} />}
    ></Route>
    <Route
      path={paths.daily_shift_summary}
      element={<ProtectedPage page={DailySummaryReport} />}
    ></Route>
    <Route
      path={paths.daily_free_pass}
      element={<ProtectedPage page={DailyFreePass} />}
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
      path={paths.daily_toll_lane_summary}
      element={<ProtectedPage page={DailyTollLaneSummary} />}
    ></Route>
    <Route
      path={paths.daily_toll_lane_income_summary}
      element={<ProtectedPage page={DailyLaneIncome} />}
    ></Route>
    <Route
      path={paths.daily_vehicle_report}
      element={<ProtectedPage page={DailyVehicleReport} />}
    ></Route>
    <Route
      path={paths.daily_vehicle_class_change_report}
      element={<ProtectedPage page={DailyVehicleClassChangeReport} />}
    ></Route>
    <Route
      path={paths.daily_vehicle_class_change_report}
      element={<ProtectedPage page={DailyVehicleClassChangeReport} />}
    ></Route>
    <Route
      path={paths.daily_toll_extra_charge}
      element={<ProtectedPage page={DailyTollExtraChargeReport} />}
    ></Route>
  </Route>
);

export default ReportRoute;
