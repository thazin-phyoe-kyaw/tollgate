import React from "react";
import { Route } from "react-router-dom";
import paths from "../../paths";
import ProtectedPage from "../../protected_page";
import Layout from "../layout";
import DetailReportPage from "../../../pages/report/detail_report";
import ReportPage from "../../../pages/report/report";
import ClassReportPage from "../../../pages/report/class_report";
import LaneReportPage from "../../../pages/report/lane_report";
import CashierReportPage from "../../../pages/report/cashier_report";
import SummaryReportPage from "../../../pages/report/summary_report";
import FreePassReportPage from "../../../pages/report/free_pass_report";

ImageBitmapRenderingContext;

const ReportRoutes = (
  <Route path={paths.report} element={<Layout />}>
    <Route index element={<ProtectedPage page={ReportPage} />} />
    <Route path={paths.detail_report} element={<DetailReportPage />} />
    <Route path={paths.class_report} element={<ClassReportPage />} />
    <Route path={paths.lane_report} element={<LaneReportPage />} />
    <Route path={paths.cashier_report} element={<CashierReportPage />} />
    <Route path={paths.summary_report} element={<SummaryReportPage />} />
    <Route path={paths.free_pass_report} element={<FreePassReportPage />} />
  </Route>
);

export default ReportRoutes;
