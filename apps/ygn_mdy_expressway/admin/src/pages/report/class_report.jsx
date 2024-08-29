import React, { useEffect, useMemo, useState } from "react";
import { useNavigate } from "react-router-dom";
import { AgGridReact } from "@ag-grid-community/react";
import { ClientSideRowModelModule } from "@ag-grid-community/client-side-row-model";
import "@ag-grid-community/styles/ag-grid.css";
import "@ag-grid-community/styles/ag-theme-alpine.css";
import { useAuth } from "../../auth/auth_provider";
import DatePicker from "react-datepicker";
import "react-datepicker/dist/react-datepicker.css";
import { GetClassRecordByDate, GetSublanesbyDirection } from "../../data/toll_records_couchdb";
import { ModuleRegistry } from "@ag-grid-community/core";
import "@ag-grid-community/styles/ag-grid.css";
import "@ag-grid-community/styles/ag-theme-quartz.css";
import { CsvExportModule } from "@ag-grid-community/csv-export";
import { useCallback } from "react";
import { aggridformatMoney } from "../../helpers/number_helper";
import { TollRecordByClassExcelExport } from "../../helpers/excel_helper";
import useUIStateStore from "../../store/ui_state_store";
import { ClimbingBoxLoader } from "react-spinners";
ModuleRegistry.registerModules([ClientSideRowModelModule, CsvExportModule]);

const TollLaneDetailReport = (props) => {
  let auth = useAuth();
  const [tollrecords, setTollRecords] = useState([]);
  const [freeType, setFreeType] = useState("");
  const [sublanes, setSublanes] = useState([]);
  const [sublane, setSublane] = useState("");
  const [totalAmount, setTotalAmount] = useState("0");
  const [gridApi, setGridApi] = useState(null);
  const [gridColumnApi, setGridColumnApi] = useState(null);
  const [rowCount, setRowCount] = useState(0);
  const [count, setCount] = useState(0);
  const [totalprice, setTotalPrice] = useState(0);
  let [loading, setLoading] = useState(false);
console.log(sublane)
  const displayMode = useUIStateStore((state) => state.displayMode);

  const navigate = useNavigate();
  const [directionType, setDirectionType] = useState("");
  const handleTextChange = (e) => {
    //gridApi.setQuickFilter(e.target.value);
    gridApi.updateGridOptions({ quickFilterText: e.target.value });
    const rowCount = gridApi.getModel().getRowCount();
    setRowCount(rowCount);
  };
  const [sdate, setsDate] = useState();
  const [edate, seteDate] = useState();
  const modules = useMemo(() => [ClientSideRowModelModule], []);
  const placeNamesFormatter = (params) => {
    if (params && params.value && params.value.length > 0) {
      return params.value.map((p) => p.name).join(", ");
    }
    return "-";
  };
  console.log(sublane, "SUBLANE");
  console.log(directionType, "DIRECTION TYPE");

  const numberWithCommas = (x) => {
    if (x) return x.toString().replace(/\B(?=(\d{3})+(?!\d))/g, ",");

    return "0";
  };
  const onGridReady = (params) => {
    setGridApi(params.api);
    setGridColumnApi(params.columnApi);
    //params.api.setQuickFilter("");
    params.api.updateGridOptions({ quickFilterText: "" });
  };

  const optionsType = [
    { label: "Pay Car", value: "1" },
    { label: "Free Car", value: "0" },
    { label: "QR", value: "2" },
  ];

  const directionTypes = [
    { name: "Up", value: "UP" },
    { name: "Down", value: "DOWN" },
  ];

  const defaultColDef = useMemo(
    () => ({
      resizable: true,
      sortable: true,
    }),
    []
  );

  const fetchLanes = useCallback(async () => {
    const data = await GetSublanesbyDirection(directionType);
    if (data) {
      setSublanes(data);
    }
  }, [directionType]);

  useEffect(() => {
    fetchLanes().catch(console.error);
  }, [directionType]);

  const handleGet = async () => {
    setLoading(true);
    setTollRecords([]);
    setRowCount(0);
    setTotalAmount(0);
    console.log("FreeType", freeType);
    let starttime = new Date(sdate.getTime() + (6 * 60 + 30) * 60000);
    let endtime = new Date(edate.getTime() + (6 * 60 + 30) * 60000);

    try {
      if (starttime && endtime) {
        const tollrecords = await GetClassRecordByDate(starttime, endtime, freeType, directionType, sublane);
        if (tollrecords.length > 0) {
          setTollRecords(tollrecords);
          const totalCount = tollrecords.reduce((acc, record) => acc + record.count, 0);
          setRowCount(totalCount);
          let total = tollrecords.reduce((a, c) => a + c.totalTollFare, 0);
          setTotalAmount(total);
        }
      }
    } catch (err) {
      console.log(err);
    } finally {
      setLoading(false);
    }
  };

  const handleExport = () => {
    if (tollrecords) {
      TollRecordByClassExcelExport(tollrecords, sdate, edate, optionsType[freeType]?.label, directionType, sublane, rowCount, totalAmount);
    }
  };

  const columnDefs = useMemo(
    () => [
      {
        headerName: "Class",
        field: "className",
        width: 150,
      },
      { headerName: "Count", field: "count", width: 150 },

      {
        headerName: "Fare (K)",
        field: "totalTollFare",
        width: 150,
        valueFormatter: aggridformatMoney,
        cellStyle: { textAlign: "right" },
      },
    ],
    []
  );

  return (
    <div className="relative flex flex-col h-full">
      <div className="w-full flex flex-row px-6 py-0">
        <span className="text-3xl font-semibold capitalize ">Class Report</span>
      </div>
      <div className="w-full flex flex-wrap p-1 pb-2 ml-14">
        <div className="flex flex-wrap items-center">
          <div className="flex flex-nowrap mt-2 mx-2">
            <DatePicker
              id="Time"
              name="Time"
              placeholderText="From Time"
              selected={sdate}
              maxDate={new Date()}
              showTimeSelect
              timeFormat="HH:mm"
              onChange={(date) => setsDate(date)}
              autoComplete="off"
              dateFormat="dd/MM/yyyy HH:mm"
              enableCellTextSelection={true}
              className="form-input w-40 peer rounded-lg border border-slate-300 bg-transparent p-2 "
            />
          </div>
          <div className="flex flex-nowrap  mt-2 mx-2">
            <DatePicker
              id="Time"
              name="Time2"
              placeholderText="To Time"
              selected={edate}
              maxDate={new Date()}
              showTimeSelect
              timeFormat="HH:mm"
              onChange={(date) => seteDate(date)}
              autoComplete="off"
              dateFormat="dd/MM/yyyy HH:mm"
              className="form-input w-40 peer rounded-lg border border-slate-300 bg-transparent p-2 "
            />
          </div>

          <div className="flex flex-nowrap mx-2 mt-2">
            <select
              id="types"
              className=" p-2 w-40 h-10 select select-primary select-sm rounded-lg border border-slate-300 bg-transparent  hover:border-slate-400 focus:z-10 focus:border-primary dark:border-navy-450 dark:hover:border-navy-400 dark:focus:border-accent text-left"
              onChange={(e) => setFreeType(e.target.value)}
            >
              <option value="">Select Type</option>
              {optionsType?.map((tp) => (
                <option value={tp?.value} key={tp.value}>
                  {tp?.label}
                </option>
              ))}
            </select>
          </div>

          <div className="flex flex-nowrap mx-2 mt-2">
            <select
              id="directions"
              className=" p-2 w-40 h-10 select select-primary select-sm rounded-lg border border-slate-300 bg-transparent  hover:border-slate-400 focus:z-10 focus:border-primary dark:border-navy-450 dark:hover:border-navy-400 dark:focus:border-accent text-left"
              onChange={(e) => setDirectionType(e.target.value)}
            >
              <option value="">Select Direction</option>
              {directionTypes?.map((dp) => (
                <option value={dp?.value} key={dp.value}>
                  {dp?.name}
                </option>
              ))}
            </select>
          </div>

          <div className="flex flex-nowrap mx-2 mt-2">
            <select
              id="sublanes"
              className=" p-2 w-40 h-10 select select-primary select-sm rounded-lg border border-slate-300 bg-transparent  hover:border-slate-400 focus:z-10 focus:border-primary dark:border-navy-450 dark:hover:border-navy-400 dark:focus:border-accent text-left"
              onChange={(e) => setSublane(e.target.value)}
            >
              <option value="">Select Sublane</option>
              {sublanes?.map((dp) => (
                <option value={dp?.name} key={dp.id}>
                  {dp?.name}
                </option>
              ))}
            </select>
          </div>
          <div className="flex flex-nowrap mx-2 mt-2">
            <button onClick={handleGet} disabled={loading} className="p-2 w-20 h-10 btn btn-accent btn-sm">
              Get <span className="loading loading-spinner text-info" style={{ display: loading ? "flex" : "none" }}></span>
            </button>
          </div>
          <div className="flex flex-nowrap mx-2 mt-2">
            <button onClick={handleExport} className="p-2 w-20 h-10 btn btn-accent btn-sm">
              Export
            </button>
          </div>
          <div className="flex flex-nowrap mx-2 mt-2">
            <span className="pt-0 px-2 text-lg font-semibold w-38">Count: {rowCount}</span>
            <span className="pt-0 px-2 text-lg font-semibold w-58">{`Total Fare: ${numberWithCommas(totalAmount)} K`}</span>
          </div>
        </div>
      </div>
      <div className="p-2 w-full h-[calc(100vh-170px)] px-5">
        <AgGridReact
          className={displayMode == "dark" ? "ag-theme-alpine-auto-dark" : "ag-theme-alpine"}
          animateRows="true"
          modules={modules}
          columnDefs={columnDefs}
          defaultColDef={defaultColDef}
          rowSelection="single"
          suppressRowClickSelection="true"
          rowData={tollrecords}
          enableCellTextSelection={true}
          onGridReady={onGridReady}
        ></AgGridReact>
      </div>
    </div>
  );
};

export default TollLaneDetailReport;
