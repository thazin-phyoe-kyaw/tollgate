/* eslint-disable react-hooks/exhaustive-deps */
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
import { aggridformatMoney, formatMoney } from "../../helpers/number_helper";
import { get_tolllanes } from "../../data/graphql/tolllane";
import { addMinutes, format, formatISO, parseISO } from "date-fns";
// import { toZonedTime } from "date-fns-tz";

const TollRecordDetailReport = (props) => {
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
  const [tollrecords, SetTollRecords] = useState([]);
  const [numberplate, setNumberPlate] = useState();
  const [getTollRecord, { called, recordLoading, data: entityData }] = useLazyQuery(get_tolls_by_time);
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
    try {
      setLoading(true);
      let startdate = addMinutes(sdate, 390);
      let enddate = addMinutes(edate, 1830);
      let tolllaneId = laneId;
      if (!laneId) {
        let tolllanerecord = tolllanes.find((t) => t.Code == "L1");
        tolllaneId = tolllanerecord.Id;
      }
      getTollRecord({
        variables: {
          where: {
            TollDate: {
              gte: startdate,
              lte: enddate,
            },
            TollgateId: {
              equals: parseInt(auth?.gate?.Id),
            },
            NumberPlate: {
              equals: numberplate,
            },
            TollLaneId: {
              equals: tolllaneId,
            },
          },
        },
      }).then((resp) => {
        console.log(resp);
        let tmp = resp.data.findManyTolls;
        //console.log(tmp);
        SetTollRecords(tmp);
        setCount(tmp.length);
        let total = tmp.reduce((a, c) => a + parseInt(c.TollFare), 0);
        console.log(total);
        let gtotal = formatMoney(total);
        setTotalPrice(gtotal);
        setLoading(false);
      });
    } catch {
      setLoading(false);
    }
  };

  const handleNumberPlate = (e) => {
    console.log(e.target.value);
    setNumberPlate(e.target.value);
  };

  const handleTollLane = (e) => {
    setTollLanes(e.target.value);
  };

  const handleExport = () => {
    console.log("export");
  };

  const columnDefs = useMemo(
    () => [
      { headerName: "No", cellRenderer: (params) => params.node.rowIndex + 1, width: 70 },
      // { headerName: "Vehicle Id", field: "VehicleId" },
      { headerName: "Plate", field: "NumberPlate", width: 100 },
      { headerName: "Date", field: "Time", valueFormatter: dateOnlyFormatter, width: 150 },
      { headerName: "Time", field: "Time", valueFormatter: timeOnlyFormatter, width: 150 },
      { headerName: "Operator", field: "LaneOperatorName", width: 150 },
      { headerName: "Class", field: "VehicleClassId", width: 100 },
      { headerName: "Lane", field: "TollLanes.Name", width: 150 },
      { headerName: "Gate Id", field: "TollgateId", width: 150 },
      { headerName: "Weight", field: "Weight", width: 150 },
      { headerName: "Fare", field: "TollFare", valueFormatter: aggridformatMoney, width: 100 },
      { headerName: "Slip No", field: "SlipNumber" },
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
        <span className="text-3xl font-semibold capitalize ">Toll Record Details</span>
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
              autoComplete="off"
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
              autoComplete="off"
              dateFormat="dd/MM/yyyy"
              className="form-input w-40 peer rounded-lg border border-slate-300 bg-transparent p-2 placeholder:text-slate-400/70 hover:z-10 hover:border-slate-400 focus:z-10 focus:border-primary dark:border-navy-450 dark:hover:border-navy-400 dark:focus:border-accent text-left"
            />
          </div>
          <div className="flex flex-nowrap mx-0 md:mx-2 mt-2">
            <select
              id="lane"
              className=" p-2 w-40 h-10 select select-primary select-sm rounded-lg border border-slate-300 bg-transparent  hover:border-slate-400 focus:z-10 focus:border-primary dark:border-navy-450 dark:hover:border-navy-400 dark:focus:border-accent text-left"
              onChange={(e) => setLaneId(parseInt(e.target.value))}
            >
              {/* <option value="">Select Lane</option> */}
              {tolllanes && tolllanes.map((r) => <option value={r.Id}>{r.Name}</option>)}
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
            <span className="pt-0 px-2 text-lg font-semibold w-38">Count: {count}</span>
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

export default TollRecordDetailReport;
