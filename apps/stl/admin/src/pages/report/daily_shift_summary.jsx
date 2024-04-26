import React, { useEffect, useMemo, useState } from "react";
import { useNavigate } from "react-router-dom";
import { AgGridReact } from "@ag-grid-community/react";
import { ClientSideRowModelModule } from "@ag-grid-community/client-side-row-model";
import "@ag-grid-community/styles/ag-grid.css";
import "@ag-grid-community/styles/ag-theme-alpine.css";
import { useAuth } from "../../auth/auth_provider";
import paths from "../../routes/paths";
import { dateFormatter, dateOnlyFormatter, timeOnlyFormatter } from "../../helpers/ag_grid_helpers";
import LoadingIndicator from "../../components/loading_indicator";
import { useLazyQuery, useQuery } from "@apollo/client";
import { get_toll_records_detail } from "../../data/graphql/report";
import DatePicker from "react-datepicker";
import "react-datepicker/dist/react-datepicker.css";
import { get_tolls_by_time } from "../../data/graphql/tolls";
import { formatMoney } from "../../helpers/number_helper";
import { get_tolllanes } from "../../data/graphql/tolllane";
import { get_daily_shift_summary, get_daily_shift_summary_report } from "../../data/graphql/dailyshiftsummary";
import { get_sublanes } from "../../data/graphql/sublane";
const options = [
  { value: 1, label: "5AM - 1PM" },
  { value: 2, label: "1PM - 9PM" },
  { value: 3, label: "9PM - 5AM" },
];
const DailyShiftSummaryReport = (props) => {
  let auth = useAuth();
  console.log(auth);

  console.log(auth?.gate?.Id);

  const {
    loading: gqlLaneLoading,
    error,
    data: lanes,
    lanerefetch,
  } = useQuery(get_tolllanes, {
    pollInterval: 0,
    fetchPolicy: "network-only",
    variables: {
      where: {
        TollgateId: {
          equals: auth?.gate?.Id,
        },
      },
    },
  });

  const {
    loading: gqlsubLaneLoading,
    data: sublanes,
    sublanerefetch,
  } = useQuery(get_sublanes, {
    pollInterval: 0,
    fetchPolicy: "network-only",
    variables: {
      where: {
        TollGateId: {
          equals: 2,
        },
      },
    },
  });
  const [tollrecords, SetTollRecords] = useState([]);
  const [numberplate, setNumberPlate] = useState();
  const [subLaneId, setSubLaneId] = useState();
  const [sublane, setSubLane] = useState([]);
  const [shiftId, setShiftId] = useState(4);
  //const [getTollRecord, { called, recordLoading, data: entityData }] = useLazyQuery(get_daily_shift_summary);
  const [getTollRecord, { called, recordLoading, data: entityData }] = useLazyQuery(get_daily_shift_summary_report);
  const [tolllanes, setTollLanes] = useState();
  const [laneId, setLaneId] = useState();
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
  const navigate = useNavigate();

  useEffect(() => {
    setLoading(gqlLaneLoading);
    console.log(lanes);
    if (!gqlLaneLoading && lanes) {
      setTollLanes(lanes.findManyTollLanes);
    }
  }, [gqlLaneLoading]);

  useEffect(() => {
    setLoading(gqlsubLaneLoading);
    console.log("subLane", sublanes);
    if (!gqlsubLaneLoading && sublanes) {
      console.log("subLane In", sublanes);
      setSubLane(sublanes.findManySubLanes);
    }
  }, [gqlsubLaneLoading]);

  const handleTextChange = (e) => {
    console.log(e.target.value);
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

  const defaultColDef = useMemo(
    () => ({
      resizable: true,
      sortable: true,
    }),
    []
  );

  const handleGet = () => {
    if (sdate) {
      try {
        setLoading(true);
        console.log(sdate);
        let date = new Date(sdate);
        date.setHours(date.getHours() + 6);
        date.setMinutes(date.getMinutes() + 30);
        let datetime = new Date(date);
        console.log(shiftId);
        getTollRecord({
          variables: {
            shiftId: parseInt(shiftId),
            laneId: laneId?parseInt(laneId):1,
            sublaneId:subLaneId? parseInt(subLaneId):1,
            date: datetime,
            gateId: auth?.gate?.Id,
          },
        }).then((resp) => {
          console.log(resp);
          let tmp = resp.data.getDailyShiftSummary.record;
          SetTollRecords(tmp);

          let total = tmp.reduce((a, c) => a + parseInt(c.TotalFare), 0);
          let totalCount = tmp.reduce((a, c) => a + parseInt(c.TotalCount), 0);
          console.log(total);
          let gtotal = formatMoney(total);
          console.log("total count", totalCount);
          setCount(totalCount);
          setTotalPrice(gtotal);
        });
      } finally {
        setLoading(false);
      }
    }
  };

  const handleNumberPlate = (e) => {
    console.log(e.target.value);
    setNumberPlate(e.target.value);
  };

  const handleExport = () => {
    console.log("export");
  };

  const columnDefs = useMemo(
    () => [
      { headerName: "Id", cellRenderer: (params) => params.node.rowIndex + 1, width: 70 },
      { headerName: "Shift", field: "Shift" },
      { headerName: "Class", field: "Class", width: 100 },
      { headerName: "Loaded Count", field: "LoadedCount" },
      { headerName: "Unloaded Count", field: "UnLoadedCount" },
      { headerName: "Loaded Fare", field: "LoadedFare", width: 150 },
      { headerName: "Unloaded Fare", field: "UnLoadedFare", width: 100 },
      { headerName: "Total Count", field: "TotalCount", width: 150 },
      { headerName: "Total Fare", field: "TotalFare", width: 150 },
    ],
    []
  );

  const onGridReady = (params) => {
    setGridApi(params.api);
    setGridColumnApi(params.columnApi);
  };

  return (
    <div className="relative flex flex-col h-full">
      <div className="w-full flex flex-row px-6 py-0">
        <span className="text-3xl font-semibold capitalize ">Daily Shift Summary Report</span>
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
              autoComplete='off'
              maxDate={new Date()}
            />
          </div>
          <div className="flex flex-nowrap mx-2 mt-2">
            <select
              id="lane"
              className=" p-2 w-40 h-10 select select-primary select-sm rounded-lg border border-slate-300 bg-transparent  hover:border-slate-400 focus:z-10 focus:border-primary dark:border-navy-450 dark:hover:border-navy-400 dark:focus:border-accent text-left"
              onChange={(e) => setLaneId(parseInt(e.target.value))}
            >
              <option value="">Select Lane</option>
              {tolllanes &&
                tolllanes.map((r) => (
                  <option key={r.Id} value={r.Id}>
                    {r.Name}
                  </option>
                ))}
            </select>
          </div>
          <div className="flex flex-nowrap mx-0 md:mx-2 mt-2">
            <select
              id="sublane"
              className=" p-2 w-40 h-10 select select-primary select-sm rounded-lg border border-slate-300 bg-transparent  hover:border-slate-400 focus:z-10 focus:border-primary dark:border-navy-450 dark:hover:border-navy-400 dark:focus:border-accent text-left"
              onChange={(e) => setSubLaneId(parseInt(e.target.value))}
            >
              <option value="">Select SubLane</option>
              {sublane &&
                sublane.map((r) => (
                  <option key={r.Id} value={r.Id}>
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
                  <option key={r.Id} value={r.value}>
                    {r.label}
                  </option>
                ))}
            </select>
          </div>
          <div className="flex flex-nowrap mx-2 mt-2">
            <button onClick={handleGet} className="p-2 w-20 btn btn-accent btn-sm">
              Get
            </button>
          </div>
          <div className="flex flex-nowrap mx-2 mt-2">
            <button onClick={handleExport} className="p-2 w-20 btn btn-accent btn-sm">
              Export
            </button>
          </div>
          <div className="flex flex-nowrap mx-2 mt-2">
            <span className="pt-0 px-2 text-lg font-semibold w-38">Car Count: {count}</span>
            <span className="pt-0 px-2 text-lg font-semibold w-58">Total Amount: {totalprice}</span>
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
      <LoadingIndicator loading={loading} color="#000099" />
    </div>
  );
};

export default DailyShiftSummaryReport;
