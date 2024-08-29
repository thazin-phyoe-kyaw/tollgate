import React, { useMemo, useState } from "react";
import { useNavigate } from "react-router-dom";
import { AgGridReact } from "@ag-grid-community/react";
import { ClientSideRowModelModule } from "@ag-grid-community/client-side-row-model";
import "@ag-grid-community/styles/ag-grid.css";
import "@ag-grid-community/styles/ag-theme-alpine.css";
import { useAuth } from "../../auth/auth_provider";
import DatePicker from "react-datepicker";
import "react-datepicker/dist/react-datepicker.css";
import { ModuleRegistry } from "@ag-grid-community/core";
import { CsvExportModule } from "@ag-grid-community/csv-export";
import useUIStateStore from "../../store/ui_state_store";
import { GetLaneRecordByDate } from "../../data/toll_records_couchdb";
ModuleRegistry.registerModules([ClientSideRowModelModule, CsvExportModule]);
const DailyLaneReport = (props) => {
  let auth = useAuth();
  const [tollrecords, setTollRecords] = useState([]);
  const [lanes, setLanes] = useState([]);
  const [loading, setLoading] = useState(false);
  const [sdate, setsDate] = useState(null);
  const [edate, seteDate] = useState(null);
  const [users, setUsers] = useState([]);
  const [laneId, setLaneId] = useState("");
  const [totalAmount, setTotalAmount] = useState(0);
  const [gridApi, setGridApi] = useState(null);
  const [gridColumnApi, setGridColumnApi] = useState(null);
  const [rowCount, setRowCount] = useState(0);
  const [tolllanes, setTollLanes] = useState(null);
  const [userId, setUserId] = useState("");
  const [gate, setGate] = useState(import.meta.env.VITE_GATE_CODE);
  const displayMode = useUIStateStore((state) => state.displayMode);
  const navigate = useNavigate();
  const handleGet = async () => {
    setTollRecords([]);
    setRowCount(0);
    setTotalAmount(0);
    setLoading(true);
    let starttime = new Date(sdate?.getTime() + 6.5 * 60 * 60 * 1000);
    let endtime = new Date(starttime.getTime() + 24 * 60 * 60 * 1000);
    try {
      if (starttime && endtime && gate != "PORTAL") {
        const tollrecords = await GetLaneRecordByDate(gate, starttime, endtime);
        console.log(tollrecords, "FEKSLDJ");
        if (tollrecords.length > 0) {
          setTollRecords(tollrecords);
          setRowCount(tollrecords.length);
          let total = tollrecords.reduce((a, c) => a + c.totalAmount, 0);
          setTotalAmount(total);
        }
      }
      setLoading(false);
    } catch {
      setLoading(false);
    }
  };

  const handleExport = () => {};

  const onGridReady = (params) => {
    setGridApi(params.api);
    setGridColumnApi(params.columnApi);
  };

  const gates = [
    { name: "3Jun", id: 1 },
    { name: "PHYU", id: 2 },
    { name: "CJun", id: 3 },
    { name: "MTL", id: 4 },
    { name: "SKI", id: 5 },
    { name: "TGT", id: 6 },
  ];

  const columnDefs = useMemo(
    () => [
      {
        headerName: "No",
        field: "rowIndex",
        valueGetter: (params) => String(params.node.rowIndex + 1),
        width: 70,
      },
      {
        headerName: "Name",
        field: "laneName",
        width: 150,
      },
      {
        headerName: "Count",
        field: "count",
        width: 150,
      },
      {
        headerName: "Amount",
        field: "totalAmount",
        width: 100,
      },
    ],
    []
  );

  const getRowHeight = (params) => {
    return 100;
  };

  return (
    <div className="relative flex flex-col h-full">
      <div className="w-full flex flex-row px-6 py-0 justify-center">
        <span className="text-3xl font-semibold capitalize">Daily Lane Report</span>
      </div>
      <div className="w-full flex flex-wrap p-1 pb-2 pl-4">
        <div className="flex flex-wrap ml-14">
          <div className="flex flex-nowrap mx-2 mt-2 ">
            <DatePicker
              id="Time"
              name="Time"
              placeholderText="Pick a Date"
              selected={sdate}
              maxDate={new Date()}
              showTimeSelect
              timeFormat="HH:mm"
              onChange={(date) => setsDate(date)}
              autoComplete="off"
              dateFormat="dd/MM/yyyy HH:mm"
              className="form-input w-40 peer rounded-lg border border-slate-300 bg-transparent p-2"
            />
          </div>
          {import.meta.env.VITE_GATE_CODE === "PORTAL" ? (
            <div className="mt-2">
              <select
                id="gates"
                className=" p-2 w-40 h-10 select select-primary select-sm rounded-lg border border-slate-300 bg-transparent  hover:border-slate-400 focus:z-10 focus:border-primary dark:border-navy-450 dark:hover:border-navy-400 dark:focus:border-accent text-left"
                onChange={(e) => setGate(e.target.value)}
              >
                <option value="" key="select_gate">
                  Select Gate
                </option>
                {gates?.map((dp) => (
                  <option value={dp?.name} key={dp.id}>
                    {dp?.name}
                  </option>
                ))}
              </select>
            </div>
          ) : (
            ""
          )}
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

          <span className="pt-0 px-2 text-lg font-semibold w-58">Total Fare: {totalAmount} K</span>
        </div>
      </div>
      <div className="p-2 w-full h-[calc(100vh-160px)] mx-14">
        <AgGridReact
          className={displayMode === "dark" ? "ag-theme-alpine-auto-dark" : "ag-theme-alpine"}
          modules={[ClientSideRowModelModule]}
          columnDefs={columnDefs}
          defaultColDef={{ resizable: true, sortable: true }}
          rowData={tollrecords}
          rowSelection="single"
          enableCellTextSelection={true}
          onGridReady={onGridReady}
          getRowHeight={getRowHeight}
          rowModelType="clientSide"
          paginationPageSize={100}
        />
      </div>
    </div>
  );
};

export default DailyLaneReport;
