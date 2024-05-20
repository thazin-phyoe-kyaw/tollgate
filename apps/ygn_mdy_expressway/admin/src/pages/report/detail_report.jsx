import React, { useEffect, useMemo, useState } from "react";
import { useNavigate } from "react-router-dom";
import { AgGridReact } from "@ag-grid-community/react";
import { ClientSideRowModelModule } from "@ag-grid-community/client-side-row-model";
import "@ag-grid-community/styles/ag-grid.css";
import "@ag-grid-community/styles/ag-theme-alpine.css";
import { useAuth } from "../../auth/auth_provider";
import {
  dateOnlyFormatter,
  stringChangeFormatter,
  timeOnlyFormatter,
} from "../../helpers/ag_grid_helpers";
import DatePicker from "react-datepicker";
import "react-datepicker/dist/react-datepicker.css";
import { aggridformatMoney, formatMoney } from "../../helpers/number_helper";
import { addMinutes, format, formatISO, parseISO } from "date-fns";
import {
  GetTollRecordByDate,
  GetTollRecords,
  GetTollUsers,
} from "../../data/toll_records_couchdb";
import { ModuleRegistry } from "@ag-grid-community/core";
import { ExcelExportModule } from "@ag-grid-enterprise/excel-export";
import "@ag-grid-community/styles/ag-grid.css";
import "@ag-grid-community/styles/ag-theme-quartz.css";
import { CsvExportModule } from "@ag-grid-community/csv-export";
import { MenuModule } from "@ag-grid-enterprise/menu";
import { useCallback } from "react";
import { GetLanes } from "../../data/lanes_couchdb";
import LinkCellRenderer from "../../components/ag_grid/link_cell_renderer";
ModuleRegistry.registerModules([
  ClientSideRowModelModule,
  CsvExportModule,
  ExcelExportModule,
  MenuModule,
]);

const TollLaneDetailReport = (props) => {
  let auth = useAuth();
  const [tollrecords, setTollRecords] = useState([]);
  const [lanes, setLanes] = useState([]);
  const [numberplate, setNumberPlate] = useState();
  const [tolllanes, setTollLanes] = useState();
  const [laneId, setLaneId] = useState();
  const [totalAmount, setTotalAmount] = useState("");
  const [deleteId, setDeleteId] = useState();
  const [gridApi, setGridApi] = useState(null);
  const [gridColumnApi, setGridColumnApi] = useState(null);
  const [rowCount, setRowCount] = useState(0);
  const [count, setCount] = useState(0);
  const [totalprice, setTotalPrice] = useState(0);
  let [loading, setLoading] = useState(false);
  const [sdate, setsDate] = useState();
  const [edate, seteDate] = useState();
  const [classes, setClasses] = useState();
  const [users, setUsers] = useState([]);
  const [userId, setUserId] = useState("");
  const [vehicleType, setVehicleType] = useState("");
  const navigate = useNavigate();
  const handleTextChange = (e) => {
    gridApi.setQuickFilter(e.target.value);
    const rowCount = gridApi.getModel().getRowCount();
    setRowCount(rowCount);
  };
  const modules = useMemo(() => [ClientSideRowModelModule], []);

  const placeNamesFormatter = (params) => {
    if (params && params.value && params.value.length > 0) {
      return params.value.map((p) => p.name).join(", ");
    }
    return "-";
  };
  const onGridReady = (params) => {
    setGridApi(params.api);
    setGridColumnApi(params.columnApi);
    params.api.setQuickFilter("");
  };
  const defaultColDef = useMemo(
    () => ({
      resizable: true,
      sortable: true,
    }),
    []
  );

  const fetchLanes = useCallback(async () => {
    const data = await GetLanes();
    setLanes(data);
  }, []);

  useEffect(() => {
    fetchLanes().catch(console.error);
  }, []);

  const fetchUsers = useCallback(async () => {
    const data = await GetTollUsers();
    setUsers(data);
  }, []);

  useEffect(() => {
    fetchUsers().catch(console.error);
  }, []);

  const handleNumberPlate = (e) => {
    setNumberPlate(e.target.value);
  };

  const VehicleType = [
    { label: "Fee Collected", value: 0 },
    { label: "Free Pass", value: 1 },
    { label: "QR", value: 2 },
  ];
  const handleGet = async () => {
    setTollRecords([]);
    setRowCount(0);
    setTotalAmount(0);
    setLoading(true);
    let starttime = new Date(sdate?.getTime() + (6 * 60 + 30) * 60000);
    let endtime = new Date(edate?.getTime() + (6 * 60 + 30) * 60000);
    try {
      if (starttime && endtime) {
        const tollrecords = await GetTollRecordByDate(
          starttime,
          endtime,
          laneId,
          userId,
          numberplate,
          vehicleType
        );
        if (tollrecords.length > 0) {
          console.log(tollrecords);
          setTollRecords(tollrecords);
          setRowCount(tollrecords.length);
          let total = tollrecords.reduce((a, c) => a + c.totalFare, 0);
          setTotalAmount(total);
        }
      }
      setLoading(false);
    } catch {
      setLoading(false);
    }
  };

  const handleTollLane = (e) => {
    setTollLanes(e.target.value);
  };
  const handleExport = () => {
    if (!gridApi || !gridApi.exportDataAsExcel || !tollrecords.length) {
      console.log("No data to export");
      return;
    }

    gridApi.exportDataAsExcel({
      fileName: "toll_records.xlsx",
    });
  };
  const columnDefs = useMemo(
    () => [
      {
        headerName: "No",
        field: "rowIndex",
        valueGetter: (params) => String(params.node.rowIndex + 1),
        valueFormatter: stringChangeFormatter,
        width: 70,
      },
      {
        headerName: "Plate",
        field: "vehicleId",
        width: 100,
        cellRenderer: LinkCellRenderer,
      },
      {
        headerName: "Date",
        field: "createdAt",
        valueFormatter: dateOnlyFormatter,
        width: 150,
      },
      {
        headerName: "Time",
        field: "createdAt",
        valueFormatter: timeOnlyFormatter,
        width: 150,
      },
      { headerName: "Operator", field: "cashier", width: 150 },
      {
        headerName: "Class",
        field: "vehicleClass",
        valueFormatter: stringChangeFormatter,
        width: 100,
      },
      { headerName: "Lane", field: "tollLaneName", width: 150 },
      {
        headerName: "Gate Id",
        field: "tollGateId",
        valueFormatter: stringChangeFormatter,
        width: 150,
      },
      { headerName: "Weight", field: "weight", width: 150 },
      {
        headerName: "Fare",
        field: "tollFare",
        valueFormatter: aggridformatMoney,
        width: 100,
      },
      { headerName: "Slip No", field: "slipNumber" },
    ],
    []
  );

  return (
    <div className="relative flex flex-col h-full">
      <div className="w-full flex flex-row px-6 py-0">
        <span className="text-3xl font-semibold capitalize ">
          Detail Report
        </span>
      </div>
      <div className="w-full flex flex-wrap p-1 pb-2">
        <div className="flex flex-wrap">
          <div className="flex flex-nowrap mt-2">
            <DatePicker
              id="Time"
              name="Time"
              className="form-input w-40 peer rounded-lg border border-slate-300 bg-transparent p-2 placeholder:text-slate-400/70 hover:z-10 hover:border-slate-400 focus:z-10 focus:border-primary dark:border-navy-450 dark:hover:border-navy-400 dark:focus:border-accent text-left"
              placeholderText="From Time"
              dateFormat="dd/MM/yyyy"
              onChange={(date) => setsDate(date)}
              selected={sdate}
              // autoComplete="off"
              maxDate={new Date()}
            />
          </div>
          <div className="flex flex-nowrap mx-2 mt-2">
            <DatePicker
              id="Time"
              name="Time2"
              placeholderText="To Time"
              selected={edate}
              maxDate={new Date()}
              onChange={(date) => seteDate(date)}
              // autoComplete="off"
              dateFormat="dd/MM/yyyy"
              className="form-input w-40 peer rounded-lg border border-slate-300 bg-transparent p-2 placeholder:text-slate-400/70 hover:z-10 hover:border-slate-400 focus:z-10 focus:border-primary dark:border-navy-450 dark:hover:border-navy-400 dark:focus:border-accent text-left"
            />
          </div>
          <div className="flex flex-nowrap mx-0 md:mx-2 mt-2">
            <select
              id="lane"
              className=" p-2 w-40 h-10 select select-primary select-sm rounded-lg border border-slate-300 bg-transparent  hover:border-slate-400 focus:z-10 focus:border-primary dark:border-navy-450 dark:hover:border-navy-400 dark:focus:border-accent text-left"
              onChange={(e) => setVehicleType(parseInt(e.target.value))}
            >
              <option value="">Select Vehicle Type</option>
              {VehicleType?.map((lane) => (
                <option value={lane?.value} key={lane.value}>
                  {lane?.label}
                </option>
              ))}
            </select>
          </div>
          <div className="flex flex-nowrap mx-0 md:mx-2 mt-2">
            <select
              id="lane"
              className=" p-2 w-40 h-10 select select-primary select-sm rounded-lg border border-slate-300 bg-transparent  hover:border-slate-400 focus:z-10 focus:border-primary dark:border-navy-450 dark:hover:border-navy-400 dark:focus:border-accent text-left"
              onChange={(e) => setLaneId(e.target.value)}
            >
              <option value="">Select Lane</option>
              {lanes?.map((lane) => (
                <option value={lane?.Name} key={lane.Id}>
                  {lane?.Name}
                </option>
              ))}
            </select>
          </div>
          <div className="flex flex-nowrap mx-0 md:mx-2 mt-2">
            <select
              id="lane"
              className=" p-2 w-40 h-10 select select-primary select-sm rounded-lg border border-slate-300 bg-transparent  hover:border-slate-400 focus:z-10 focus:border-primary dark:border-navy-450 dark:hover:border-navy-400 dark:focus:border-accent text-left"
              onChange={(e) => setUserId(e.target.value)}
            >
              <option value="">Select Users</option>
              {users?.map((user) => (
                <option value={user?.name} key={user._id}>
                  {user?.name}
                </option>
              ))}
            </select>
          </div>
          <div className="flex flex-nowrap mx-2 mt-2">
            <input
              type="text"
              className="form-input w-40 peer rounded-lg border border-slate-300 bg-transparent p-2 placeholder:text-slate-400/70 hover:z-10 hover:border-slate-400 focus:z-10 focus:border-primary dark:border-navy-450 dark:hover:border-navy-400 dark:focus:border-accent text-left"
              placeholder="NumberPlate"
              onChange={handleNumberPlate}
            ></input>
          </div>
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
          <div className="flex flex-nowrap mx-2 mt-2">
            <span className="pt-0 px-2 text-lg font-semibold w-38">
              Count: {rowCount}
            </span>
            {/* <span className="pt-0 px-2 text-lg font-semibold w-58">
              Total Amount: {totalprice}
            </span> */}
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
          enableCellTextSelection={true}
          onGridReady={onGridReady}
        ></AgGridReact>
      </div>
    </div>
  );
};

export default TollLaneDetailReport;
