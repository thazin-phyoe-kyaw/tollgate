/* eslint-disable react-hooks/exhaustive-deps */
import React, { useEffect, useMemo, useState } from "react";
import { useNavigate } from "react-router-dom";
import { ClientSideRowModelModule } from "@ag-grid-community/client-side-row-model";
import { AgGridReact } from "ag-grid-react";
import "ag-grid-community/styles//ag-grid.css";
import "ag-grid-community/styles//ag-theme-alpine.css";
import { useAuth } from "../../auth/auth_provider";
import paths from "../../routes/paths";

const ReportPage = (props) => {
  let [loading, setLoading] = useState(true);
  const navigate = useNavigate();
  let auth = useAuth();
  //console.log(auth.user);
  const handleDetailReport = () => {
    navigate(paths.detail_report);
  };

  const handleClassReport = () => {
    navigate(paths.class_report);
  };

  const handleLaneReport = () => {
    navigate(paths.lane_report);
  };

  const handleCashierReport = () => {
    navigate(paths.cashier_report);
  };

  const handleSummaryReport = () => {
    navigate(paths.summary_report);
  };

  const handleFreePassReport = () => {
    navigate(paths.free_pass_report);
  };

  return (
    <div className="relative flex flex-col h-full place-content-start">
      <div className="w-full flex flex-row px-6  lg:hidden place-content-center">
        <span className="text-3xl font-semibold capitalize ">Reports</span>
      </div>
      <div className="w-full grid lg:grid-cols-4 grid-cols-1 mt-10 px-4 py-2  place-content-center justify-between">
        <button className=" btn btn-primary p-2 m-2" onClick={handleDetailReport}>
          Detail Report
        </button>
        <button className=" btn btn-primary p-2 m-2" onClick={handleClassReport}>
          {" "}
          Class Report
        </button>
        <button className=" btn btn-primary p-2 m-2" onClick={handleFreePassReport}>
          {" "}
          Free Pass Report
        </button>
        <button className=" btn btn-primary p-2 m-2" onClick={handleLaneReport}>
          {" "}
          Lane Report
        </button>
        <button className=" btn btn-primary p-2 m-2" onClick={handleCashierReport}>
          {" "}
          Cashier Report
        </button>
        <button className=" btn btn-primary p-2 m-2" onClick={handleSummaryReport}>
          {" "}
          Daily Summary Report
        </button>
      </div>
    </div>
  );
};

export default ReportPage;
