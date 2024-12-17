import React, { useEffect, useMemo, useState } from "react";
import { AgGridReact } from "@ag-grid-community/react";
import { ClientSideRowModelModule } from "@ag-grid-community/client-side-row-model";
import "@ag-grid-community/styles/ag-grid.css";
import "@ag-grid-community/styles/ag-theme-alpine.css";
import { dateFormatter, stringChangeFormatter, tollGateNameFormatter, vehicleClassFormatter } from "../../helpers/ag_grid_helpers";
import DatePicker from "react-datepicker";
import "react-datepicker/dist/react-datepicker.css";
import { aggridformatMoney, numberWithCommas } from "../../helpers/number_helper";
import { format, isValid } from "date-fns";
import { GetClassChangeByGate, GetSublanesByGateId, GetTollRecordByGate } from "../../data/toll_records_couchdb";
import { ModuleRegistry } from "@ag-grid-community/core";
import "@ag-grid-community/styles/ag-grid.css";
import "@ag-grid-community/styles/ag-theme-quartz.css";
import { CsvExportModule } from "@ag-grid-community/csv-export";
import { useCallback } from "react";
import { GetLanes, GetLanesByGateCode } from "../../data/lanes_couchdb";
import { GetGates, GetLaneOperators } from "../../data";
import { TollRecordDetailExcelExport } from "../../helpers/excel_helper";
import useUIStateStore from "../../store/ui_state_store";
import VehicleNumberImageCellRenderer from "../../components/ag_grid/vehicle_number_cell_renderer";
import VehicleImageViewer from "../../components/ag_grid/vehicle_image_viewer";
import { ClimbingBoxLoader } from "react-spinners";
import { classes, getDBName, getIdFromGateCode, getUserLog, VehicleType } from "../../data/helpers";

ModuleRegistry.registerModules([ClientSideRowModelModule, CsvExportModule]);
const TollLaneDetailReport = (props) => {
  const [tollrecords, setTollRecords] = useState([]);
  const [allTollRecordsFetched, setAllTollRecordsFetched] = useState(false);
  const [numberplate, setNumberPlate] = useState();
  const [laneId, setLaneId] = useState();
  const [totalAmount, setTotalAmount] = useState(0);
  const [gridApi, setGridApi] = useState(null);
  const [gridColumnApi, setGridColumnApi] = useState(null);
  const [rowCount, setRowCount] = useState(0);
  const [loading, setLoading] = useState(false);
  const [sdate, setsDate] = useState();
  const [edate, seteDate] = useState();
  const [classId, setClassId] = useState("");
  const [userId, setUserId] = useState("");
  const [vehicleType, setVehicleType] = useState("4");
  const [sublanes, setSublanes] = useState([]);
  const [sublaneId, setSublaneId] = useState("");
  const [sectionId, setSectionId] = useState(null);
  const [gate, setGate] = useState(null);
  const [isImageViewerOpen, setIsImageViewerOpen] = useState(false);
  const [currentViewingImage, setCurrentViewingImage] = useState();
  const [lanesByGate, setLanesByGate] = useState([]);
  const displayMode = useUIStateStore((state) => state.displayMode);
  const [gates, setGates] = useState([]);
  const [lanes, setLanes] = useState([]);
  const [laneOperators, setLaneOperators] = useState([]);
  const modules = useMemo(() => [ClientSideRowModelModule], []);
  const isButtonDisabled = !sdate || !edate || loading;
  const defaultColDef = useMemo(
    () => ({
      resizable: true,
      sortable: true,
    }),
    []
  );

  const fetchGates = async () => {
    try {
      const tollGates = await GetGates();
      setGates(tollGates);
    } catch (err) {
      console.log(err);
    }
  };

  const fetchLanes = async () => {
    try {
      const tollGates = await GetLanes();
      setLanes(tollGates);
    } catch (err) {
      console.log(err);
    }
  };
  const fetchSublanesByGateId = useCallback(async (gateId) => {
    const data = await GetSublanesByGateId(gateId);
    if (data) {
      setSublanes(data);
    }
  }, []);

  const dbName = getUserLog(gate);

  const fetchLanesByGate = useCallback(
    async (gate) => {
      try {
        const gateId = getIdFromGateCode(gate);
        const data = await GetLanesByGateCode(+gateId);
        if (data) {
          const sortedData = data.sort((a, b) => parseInt(a.Id, 10) - parseInt(b.Id, 10));
          setLanesByGate(sortedData);
        }
      } catch (error) {
        console.error("Error fetching lanes by gate:", error);
      }
    },
    [gate]
  );

  useEffect(() => {
    const gateId = getIdFromGateCode(gate);
    fetchGates().catch(console.error);
    fetchLanes().catch(console.error);
    fetchLaneOperator().catch(console.error);
    fetchLanesByGate(gate).catch(console.error);
    fetchSublanesByGateId(gateId).catch(console.error);
  }, [gate]);

  useEffect(() => {
    if (gridApi) {
      gridApi.updateGridOptions({ rowData: tollrecords });
    }
  }, [tollrecords, gridApi]);

  const fetchLaneOperator = async () => {
    try {
      const Operators = await GetLaneOperators();
      setLaneOperators(Operators);
    } catch (err) {
      console.log(err);
    }
  };

  const handleNumberPlate = (e) => {
    setNumberPlate(e.target.value);
  };

  const parseDate = (date) => {
    if (date instanceof Date) {
      return date;
    }
    const parsedDate = new Date(date?.toString());
    return isValid(parsedDate) ? parsedDate : null;
  };

  const sd = parseDate(sdate);
  const ed = parseDate(edate);

  let SDate = "";
  let EDate = "";

  if (sd) {
    SDate = format(sd, "dd-MM-yy h:m a");
  }

  if (ed) {
    EDate = format(ed, "dd-MM-yy h:m a");
  }
  let starttime = sd || null;
  let endtime = ed || null;

  const handleGet2 = async () => {
    setLoading(true);
    const initialChunkSize = 100000;
    fetchData().catch(console.error);
  };

  const GetNumberPlateForClassChange = (note) => {
    let Number = note.split(",");
    let NoPlate = Number[0].toString();
    return NoPlate;
  };

  const GetFromClass = (note) => {
    let parts = note.split(",");
    let classChangePart = parts[2].split("->");
    let fromClass = classChangePart[0].trim();
    return fromClass;
  };

  const GetToClass = (note) => {
    let parts = note.split(",");
    let classChangePart = parts[2].split("->");
    let toClass = classChangePart[1].trim();
    return toClass;
  };

  const operatorNameDict = (operatorId) => {
    if (laneOperators) {
      let laneOperator = laneOperators.find((l) => l.Id === operatorId);
      if (laneOperator) {
        return laneOperator.Name;
      } else {
        return "";
      }
    } else {
      return "";
    }
  };

  const fetchData = async () => {
    let rows = [];

    let allRows = [];
    if (dbName) {
      let starttime = new Date(sdate?.getTime() + 6.5 * 60 * 60 * 1000);
      let endtime = new Date(edate?.getTime() + 6.5 * 60 * 60 * 1000);

      let activity = 3;
      let LaneId = Number(laneId);
      let NumberPlate = numberplate;
      rows = await GetClassChangeByGate(dbName, sdate, edate, activity, LaneId, userId, 0, 100000);

      if (rows && rows.length > 0) {
        for (let i = 0; i < rows.length; i++) {
          rows[i].NoPlate = GetNumberPlateForClassChange(rows[i].Note);
          rows[i].FromClass = GetFromClass(rows[i].Note);
          rows[i].ToClass = GetToClass(rows[i].Note);
          rows[i].LaneOperatorName = operatorNameDict(rows[i].LaneOperatorId);
        }
      }
      if (NumberPlate) {
        const searchPlate = NumberPlate.toLowerCase();
        rows = rows.filter((r) => r.NoPlate?.toLowerCase().includes(searchPlate));
      }
      console.log("All Rows", rows);
      rows.sort((a, b) => new Date(a.Time) - new Date(b.Time));
      console.log("Sorted Rows", rows);
      // const total = rows.reduce((sum, row) => sum + (row.TollFare || 0), 0);

      setRowCount(rows.length);

      // setTotalAmount(total);

      //setTotalAmount((prevTotal) => prevTotal + total);
      console.log(rows);
      setLoading(false);
      setTollRecords(rows);
    } else {
      let dbNames = ["pyg_userlogs", "yt_userlogs", "ttt_userlogs", "kp_userlogs", "kk_userlogs", "tpk_userlogs"];

      // let starttime = new Date(sdate?.getTime() + 6.5 * 60 * 60 * 1000);
      // // let endtime = new Date(edate?.getTime() + 6.5 * 60 * 60 * 1000);
      // const limit = endRow - startRow;
      // const skip = startRow;

      let activity = 3;
      let LaneId = Number(laneId);
      let NumberPlate = numberplate;

      // Fetch data from all databases and combine
      for (const name of dbNames) {
        let rows = await GetClassChangeByGate(name, sdate, edate, activity, LaneId, userId, 0, 100000);
        if (rows && rows.length > 0) {
          for (let i = 0; i < rows.length; i++) {
            rows[i].NoPlate = GetNumberPlateForClassChange(rows[i].Note);
            rows[i].FromClass = GetFromClass(rows[i].Note);
            rows[i].ToClass = GetToClass(rows[i].Note);
            rows[i].LaneOperatorName = operatorNameDict(rows[i].LaneOperatorId);
          }
          allRows = allRows.concat(rows);
        }
      }

      if (NumberPlate) {
        const searchPlate = NumberPlate.toLowerCase();
        allRows = allRows.filter((r) => r.NoPlate?.toLowerCase().includes(searchPlate));
      }

      console.log("All Combined Rows", allRows);
      allRows.sort((a, b) => new Date(a.Time) - new Date(b.Time));

      setRowCount(allRows.length);
      setTollRecords(allRows);
      setLoading(false);
    }
  };

  const fetchAllDataInBackground = async (startRow) => {
    const chunkSize = 500;
    let moreData = true;
    try {
      while (moreData) {
        const rows = await fetchData(startRow, startRow + chunkSize);
        setTollRecords((prevData) => [...prevData, ...rows]);
        if (rows.length < chunkSize) {
          moreData = false;
          setAllTollRecordsFetched(true);
        }
        startRow += chunkSize;
      }
    } finally {
      setLoading(false);
    }
  };

  const handleExport = () => {
    if (tollrecords) {
      TollRecordDetailExcelExport(
        tollrecords,
        sdate,
        edate,
        VehicleType[vehicleType]?.label,
        laneId,
        sublaneId,
        classId,
        numberplate,
        sectionId,
        rowCount,
        totalAmount
      );
    }
  };

  const onCellRendererViewImageClick = useCallback((value) => {
    setCurrentViewingImage(value);
    setIsImageViewerOpen(true);
  }, []);

  const laneNameFormatter = (params) => {
    if (params.value) {
      const d = lanes.find((lane) => lane.Id == params.value);
      return d?.Name;
    }

    return " ";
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
      { headerName: "Operator Name", field: "LaneOperatorName", width: 150 },
      {
        headerName: "Plate",
        field: "NoPlate",
        width: 100,
      },
      {
        headerName: "From Class",
        field: "FromClass",
        width: 150,
      },
      {
        headerName: "To Class",
        field: "ToClass",
        width: 150,
      },
      {
        headerName: "Date",
        field: "Time",
        valueFormatter: dateFormatter,
        width: 200,
      },
      {
        headerName: "Lane",
        field: "LaneId",
        valueFormatter: laneNameFormatter,
        width: 120,
      },
      {
        headerName: "TollGate Name",
        field: "TollgateId",
        valueFormatter: tollGateNameFormatter,
        width: 150,
      },
    ],
    [starttime, endtime]
  );

  const getRowHeight = (params) => {
    return 50;
  };

  const handleImageViewrClose = () => {
    setIsImageViewerOpen(false);
  };

  const onGridReady = (params) => {
    setGridApi(params.api);
    setGridColumnApi(params.columnApi);
    params.api.updateGridOptions({ quickFilterText: "" });
  };

  return (
    <div className="relative flex flex-col h-full">
      <div className="w-full flex flex-row px-6 py-0 justify-center">
        <span className="text-3xl font-semibold capitalize">Vehicle Class Change Report</span>
      </div>

      <div className="w-full flex flex-wrap p-1 pb-2 pl-4">
        <div className="flex flex-wrap ml-14">
          <div className="flex flex-nowrap mx-2 mt-2 ">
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
              className="form-input h-14  w-40 peer  rounded-lg border  border-slate-300 bg-transparent p-2"
              style={{ marginLeft: "100px !important" }}
            />
          </div>
          <div className="flex flex-nowrap mx-2 mt-2">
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
              className="form-input h-14  w-40 peer rounded-lg border border-slate-300 bg-transparent p-2"
            />
          </div>
          <div>
            <select
              id="gates"
              className=" p-2 my-2 w-40 h-14  select select-primary select-sm rounded-lg border border-slate-300 bg-transparent  hover:border-slate-400 focus:z-10 focus:border-primary dark:border-navy-450 dark:hover:border-navy-400 dark:focus:border-accent text-left"
              onChange={(e) => setGate(e.target.value)}
            >
              <option value="" key="select_gate">
                Select Gate
              </option>
              {gates?.map((gate) => (
                <option value={gate?.Code} key={gate?.Id}>
                  {gate?.Name}
                </option>
              ))}
            </select>
          </div>
          <div className="flex flex-nowrap mx-2 mt-2">
            <select
              id="lane"
              className="p-2 w-40 h-14 select select-primary select-sm rounded-lg border border-slate-300 bg-transparent hover:border-slate-400 focus:z-10 focus:border-primary dark:border-navy-450 dark:hover:border-navy-400 dark:focus:border-accent text-left"
              onChange={(e) => setLaneId(e.target.value)}
            >
              <option value="" key="select_lane">
                Select Lane
              </option>
              {lanesByGate?.map((lane) => (
                <option value={lane?.Id} key={lane.Id}>
                  {lane?.Name}
                </option>
              ))}
            </select>
          </div>
          {/* <div className="flex flex-nowrap mx-2 mt-2">
            <select
              id="lane"
              className=" p-2 w-40 h-10 select select-primary select-sm rounded-lg border border-slate-300 bg-transparent  hover:border-slate-400 focus:z-10 focus:border-primary dark:border-navy-450 dark:hover:border-navy-400 dark:focus:border-accent text-left"
              onChange={(e) => setVehicleType(parseInt(e.target.value))}
            >
              <option value="4" key="select_vt">
                Select Vehicle Type
              </option>
              {VehicleType?.map((lane) => (
                <option value={lane?.value} key={lane.value}>
                  {lane?.label}
                </option>
              ))}
            </select>
          </div> */}
          <div className="flex flex-nowrap mx-2 mt-2">
            <input
              type="text"
              className="form-input w-40 h-14  peer rounded-lg border border-slate-300 bg-transparent p-2 placeholder:text-slate-400/70 hover:z-10 hover:border-slate-400 focus:z-10 focus:border-primary dark:border-navy-450 dark:hover:border-navy-400 dark:focus:border-accent text-left"
              placeholder="NumberPlate"
              onChange={handleNumberPlate}
            ></input>
          </div>
          <div className="flex flex-nowrap mx-2 mt-2">
            <button
              onClick={handleGet2}
              // disabled={loading}
              disabled={isButtonDisabled}
              className="p-2 w-20 h-14 btn btn-accent btn-sm"
            >
              Get <span className="loading loading-spinner text-info" style={{ display: loading ? "flex" : "none" }}></span>
            </button>
          </div>
          <div className="flex flex-nowrap mx-2 mt-2">
            <button onClick={handleExport} className="p-2 w-20 h-14 btn btn-accent btn-sm">
              Export
            </button>
          </div>
          <div className="flex flex-nowrap mx-2 mt-2">
            <span className="pt-0 px-2 text-lg font-semibold w-38">Count: {rowCount}</span>
            {/*    */}
          </div>
        </div>
      </div>

      <div className="p-2 w-full h-[calc(100vh-160px)] mx-2">
        <AgGridReact
          className={displayMode == "dark" ? "ag-theme-alpine-auto-dark" : "ag-theme-alpine"}
          animateRows="true"
          modules={modules}
          columnDefs={columnDefs}
          defaultColDef={defaultColDef}
          rowSelection={"single"}
          rowData={tollrecords}
          enableCellTextSelection={true}
          onGridReady={onGridReady}
          getRowHeight={getRowHeight}
          rowModelType="clientSide"
          paginationPageSize={100}
        ></AgGridReact>
      </div>
      <div id="custom-lightbox-container" className="relative">
        {isImageViewerOpen && currentViewingImage && (
          <VehicleImageViewer data={currentViewingImage} gate={gate} isOpen={isImageViewerOpen} onClose={handleImageViewrClose} />
        )}
      </div>
    </div>
  );
};

export default TollLaneDetailReport;
