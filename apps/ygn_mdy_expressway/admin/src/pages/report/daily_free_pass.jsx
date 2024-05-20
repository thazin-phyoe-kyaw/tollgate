import React, { useEffect, useMemo, useState } from "react";
import { AgGridReact } from "@ag-grid-community/react";
import { ClientSideRowModelModule } from "@ag-grid-community/client-side-row-model";
import "@ag-grid-community/styles/ag-grid.css";
import "@ag-grid-community/styles/ag-theme-alpine.css";
import { useAuth } from "../../auth/auth_provider";

import DatePicker from "react-datepicker";
import "react-datepicker/dist/react-datepicker.css";

const options = [
  { value: 1, label: "5AM - 1PM" },
  { value: 2, label: "1PM - 9PM" },
  { value: 3, label: "9PM - 5AM" },
];
const DailyFreePassReport = (props) => {
  let auth = useAuth();

  const [subLaneId, setSubLaneId] = useState();
  const [sublane, setSubLane] = useState([]);
  const [shiftId, setShiftId] = useState(4);
  const [tollrecords, SetTollRecords] = useState([]);

  const [tolllanes, setTollLanes] = useState();
  const [laneId, setLaneId] = useState();
  const [gridApi, setGridApi] = useState(null);
  const [gridColumnApi, setGridColumnApi] = useState(null);
  let [loading, setLoading] = useState(false);
  const [sdate, setsDate] = useState();

  const handleGet = () => {
    if (sdate) {
      try {
        setLoading(true);

        let date = new Date(sdate);
        date.setHours(date.getHours() + 6);
        date.setMinutes(date.getMinutes() + 30);
        let datetime = new Date(date);
      } finally {
        setLoading(false);
      }
    }
  };

  const handleExport = () => {
    console.log("export");
  };

  const modules = useMemo(() => [ClientSideRowModelModule], []);
  const defaultColDef = useMemo(
    () => ({
      resizable: true,
      sortable: true,
    }),
    []
  );
  const columnDefs = useMemo(
    () => [
      { headerName: "Id", field: "Id" },
      { headerName: "Free Pass Type", field: "Name" },
      { headerName: "Count", field: "Count" },
    ],
    []
  );

  const onGridReady = (params) => {
    setGridApi(params.api);
    setGridColumnApi(params.columnApi);
  };

  return (
    <div className="relative flex flex-col h-full">
      <div className="w-full flex flex-row  py-0">
        <span className="sm:text-base font-semibold md:text-3xl ">
          Daily Free Pass Report
        </span>
      </div>
      <div className="w-full flex flex-wrap p-1 pb-2">
        <div className="flex flex-wrap">
          <div className="flex flex-nowrap mt-2">
            <DatePicker
              id="Time"
              name="Time"
              className="form-input w-40 peer rounded-lg border border-slate-300 bg-transparent p-2 placeholder:text-slate-400/70 hover:z-10 hover:border-slate-400 focus:z-10 focus:border-primary dark:border-navy-450 dark:hover:border-navy-400 dark:focus:border-accent text-left"
              placeholderText="Select Date"
              dateFormat="dd/MM/yyyy"
              enableCellTextSelection={true}
              onChange={(date) => setsDate(date)}
              selected={sdate}
              maxDate={new Date()}
              autoComplete="off"
            />
          </div>
          {/* <div className="flex flex-nowrap mx-2 mt-2">
            <select
              id="lane"
              className=" p-2 w-40 h-10 select select-primary select-sm rounded-lg border border-slate-300 bg-transparent  hover:border-slate-400 focus:z-10 focus:border-primary dark:border-navy-450 dark:hover:border-navy-400 dark:focus:border-accent text-left"
              onChange={(e) => setLaneId(parseInt(e.target.value))}
            >
              <option value="">Select Lane</option>
              {tolllanes &&
                tolllanes.map((r) => (
                  <option value={r.Id} key={r.Id}>
                    {r.Name}
                  </option>
                ))}
            </select>
          </div>
          <div className="flex flex-nowrap mt-2">
            <select
              id="sublane"
              className=" p-2 w-40 h-10 select select-primary select-sm rounded-lg border border-slate-300 bg-transparent  hover:border-slate-400 focus:z-10 focus:border-primary dark:border-navy-450 dark:hover:border-navy-400 dark:focus:border-accent text-left"
              onChange={(e) => setSubLaneId(parseInt(e.target.value))}
            >
              <option value="">Select SubLane</option>
              {sublane &&
                sublane.map((r) => (
                  <option value={r.Id} key={r.Id}>
                    {r.Name}
                  </option>
                ))}
            </select>
          </div>
          <div className="flex flex-nowrap mx-2 mt-2">
            <select
              id="shift"
              className=" p-2 w-40 h-10 select select-primary select-sm rounded-lg border border-slate-300 bg-transparent  hover:border-slate-400 focus:z-10 focus:border-primary dark:border-navy-450 dark:hover:border-navy-400 dark:focus:border-accent text-left"
              onChange={(e) => setShiftId(parseInt(e.target.value))}
            >
              <option value="4">All Shift</option>
              {options &&
                options.map((r) => (
                  <option value={r.value} key={r.value}>
                    {r.label}
                  </option>
                ))}
            </select>
          </div> */}
          <div className="flex flex-nowrap mx-2 mt-2">
            <button
              onClick={handleGet}
              className="p-2 w-20 btn btn-accent btn-sm"
            >
              Get
            </button>
          </div>
          <div className="flex flex-nowrap mx-2 mt-2">
            <button
              onClick={handleExport}
              className="p-2 w-20 btn btn-accent btn-sm"
            >
              Export
            </button>
          </div>
        </div>
      </div>
      <div className="p-2 w-full h-[calc(100vh-170px)]">
        <AgGridReact
          className="ag-theme-alpine"
          animateRows="true"
          modules={modules}
          columnDefs={columnDefs}
          defaultColDef={defaultColDef}
          rowSelection="single"
          suppressRowClickSelection="true"
          rowData={tollrecords}
          //enableCellTextSelection={true}
          onGridReady={onGridReady}
        ></AgGridReact>
      </div>
    </div>
  );
};

export default DailyFreePassReport;
