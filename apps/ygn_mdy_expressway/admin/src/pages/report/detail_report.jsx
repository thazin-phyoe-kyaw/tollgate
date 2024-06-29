import React, { useEffect, useMemo, useState } from "react";
import { useNavigate } from "react-router-dom";
import { AgGridReact } from "@ag-grid-community/react";
import { ClientSideRowModelModule } from "@ag-grid-community/client-side-row-model";
import "@ag-grid-community/styles/ag-grid.css";
import "@ag-grid-community/styles/ag-theme-alpine.css";
import { useAuth } from "../../auth/auth_provider";
import { dateFormatter, dateOnlyFormatter, stringChangeFormatter, timeFormatterDetail, vehicleClassFormatter } from "../../helpers/ag_grid_helpers";
import DatePicker from "react-datepicker";
import "react-datepicker/dist/react-datepicker.css";
import { aggridformatMoney } from "../../helpers/number_helper";
import { format, isValid } from "date-fns";
import { GetSublanes, GetTollRecordByDate, GetTollUsers } from "../../data/toll_records_couchdb";
import { ModuleRegistry } from "@ag-grid-community/core";
import "@ag-grid-community/styles/ag-grid.css";
import "@ag-grid-community/styles/ag-theme-quartz.css";
import { CsvExportModule } from "@ag-grid-community/csv-export";
import { useCallback } from "react";
import { GetLanes } from "../../data/lanes_couchdb";
import { GetVehicleClasses } from "../../data";
import { TollRecordDetailExcelExport } from "../../helpers/excel_helper";
import { getDisplayMode } from "../../helpers/display_mode_helpers";
import useUIStateStore from "../../store/ui_state_store";
import VehicleNumberImageCellRenderer from "../../components/ag_grid/vehicle_number_cell_renderer";
import VehicleImageViewer from "../../components/ag_grid/vehicle_image_viewer";

ModuleRegistry.registerModules([ClientSideRowModelModule, CsvExportModule]);

const TollLaneDetailReport = (props) => {
  let auth = useAuth();
  const [tollrecords, setTollRecords] = useState([]);
  const [lanes, setLanes] = useState([]);
  const [numberplate, setNumberPlate] = useState();
  const [tolllanes, setTollLanes] = useState();
  const [laneId, setLaneId] = useState();
  const [totalAmount, setTotalAmount] = useState("");
  const [gridApi, setGridApi] = useState(null);
  const [gridColumnApi, setGridColumnApi] = useState(null);
  const [rowCount, setRowCount] = useState(0);
  const [count, setCount] = useState(0);
  let [loading, setLoading] = useState(false);
  const [sdate, setsDate] = useState();
  const [edate, seteDate] = useState();
  const [classes, setClasses] = useState([]);
  const [classId, setClassId] = useState("");
  const [users, setUsers] = useState([]);
  const [userId, setUserId] = useState("");
  const [vehicleType, setVehicleType] = useState("4");
  const [sublanes, setSublanes] = useState([]);
  const [sublaneId, setSublaneId] = useState("");
  const [sectionId, setSectionId] = useState(null);
  const [gate, setGate] = useState(import.meta.env.VITE_GATE_CODE);
  const [isImageViewerOpen, setIsImageViewerOpen] = useState(false);
  const [currentViewingImage, setCurrentViewingImage] = useState();

  const displayMode = useUIStateStore((state) => state.displayMode);

  const gates = [
    { name: "3Jun", id: 1 },
    { name: "PHYU", id: 2 },
    { name: "CJun", id: 3 },
    { name: "MTL", id: 4 },
    { name: "SKI", id: 5 },
    { name: "TGT", id: 6 },
  ];

  const numberWithCommas = (x) => {
    if (x) return x.toString().replace(/\B(?=(\d{3})+(?!\d))/g, ",");

    return "0";
  };

  const navigate = useNavigate();

  const handleTextChange = (e) => {
    //gridApi.setQuickFilter(e.target.value);
    gridApi.updateGridOptions({ quickFilterText: e.target.value });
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
    //params.api.setQuickFilter("");
    params.api.updateGridOptions({ quickFilterText: "" });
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

    if (data) {
      const sortedData = data.sort((a, b) => parseInt(a.Id, 10) - parseInt(b.Id, 10));
      setLanes(sortedData);
    }
  }, []);

  useEffect(() => {
    fetchLanes().catch(console.error);
  }, []);

  const fetchSublanes = useCallback(async () => {
    const data = await GetSublanes();
    if (data) {
      setSublanes(data);
    }
  }, []);

  useEffect(() => {
    fetchSublanes().catch(console.error);
  }, []);

  const fetchUsers = useCallback(async () => {
    const data = await GetTollUsers();
    setUsers(data);
  }, []);

  useEffect(() => {
    fetchUsers().catch(console.error);
  }, []);

  const fetchClasses = useCallback(async () => {
    const data = await GetVehicleClasses();
    if (data) {
      const sortedData = data.sort((a, b) => parseInt(a.Id, 10) - parseInt(b.Id, 10));
      setClasses(sortedData);
    }
  }, []);

  useEffect(() => {
    fetchClasses().catch(console.error);
  }, []);

  const handleNumberPlate = (e) => {
    setNumberPlate(e.target.value);
  };

  const handleSection = (e) => {
    const value = parseInt(e.target.value, 10);
    setSectionId(value);
  };
  const VehicleType = [
    { label: "Pay Car", value: 1 },
    { label: "Free Car", value: 0 },
    { label: "QR", value: 2 },
  ];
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
  const handleGet = async () => {
    setTollRecords([]);
    setRowCount(0);
    setTotalAmount(0);
    setLoading(true);

    let starttime = new Date(sdate?.getTime() + 6.5 * 60 * 60 * 1000);
    let endtime = new Date(edate?.getTime() + 6.5 * 60 * 60 * 1000);

    try {
      if (starttime && endtime) {
        const tollrecords = await GetTollRecordByDate(gate, starttime, endtime, laneId, userId, numberplate, vehicleType, sublaneId, classId, sectionId);
        if (tollrecords.length > 0) {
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

    console.log("handleGet");
  };

  const handleTollLane = (e) => {
    setTollLanes(e.target.value);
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
    const imageUrl = `${window._env_.IMAGE_BASE}/${value.imagePath}`;
    var imageInfo = {
      url: imageUrl,
      ...value,
    };
    setCurrentViewingImage(imageInfo);
    setIsImageViewerOpen(true);
    //alert(`Button clicked in row with value: ${value}`);
  }, []);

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
        width: 150,
        cellRenderer: VehicleNumberImageCellRenderer,
        cellRendererParams: {
          onButtonClick: onCellRendererViewImageClick,
        },
      },
      {
        headerName: "Class",
        field: "vehicleClassCode",
        valueFormatter: vehicleClassFormatter,
        width: 100,
      },
      {
        headerName: "Date",
        field: "createdAt",
        valueFormatter: dateFormatter,
        width: 150,
      },
      {
        headerName: "Section",
        field: "section",
        width: 80,
      },
      { headerName: "Sublane", field: "sublaneName", width: 120 },
      { headerName: "Lane", field: "tollLaneName", width: 120 },
      {
        headerName: "Gate Id",
        field: "tollGateId",
        valueFormatter: stringChangeFormatter,
        width: 100,
      },
      { headerName: "Weight", field: "weight", width: 100 },
      {
        headerName: "Fare",
        field: "tollFare",
        valueFormatter: aggridformatMoney,
        width: 100,
        cellStyle: { textAlign: "right" },
      },
      { headerName: "From", field: "fromGateCode", width: 100 },
      { headerName: "To", field: "toGateCode", width: 100 },
      { headerName: "Slip No", field: "slipNumber", width: 100 },
    ],
    [starttime, endtime]
  );

  const getRowHeight = (params) => {
    return 100;
    //return params.data.imagePath?.toUpperCase() === "MANUAL" ? 50 : 150; // Default height
  };

  const cellClicked = (params) => {
    params.node.setSelected(true);
  };

  const handleImageViewrClose = () => {
    setIsImageViewerOpen(false);
  };

  return (
    <div className="relative flex flex-col h-full">
      <div className="w-full flex flex-row px-6 py-0">
        <span className="text-3xl font-semibold capitalize ">Detail Report</span>
      </div>
      <div className="w-full flex flex-wrap p-1 pb-2 pl-4">
        <div className="flex flex-wrap">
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
              className="form-input w-40 peer  rounded-lg border border-slate-300 bg-transparent p-2  "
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
              className="form-input w-40 peer rounded-lg border border-slate-300 bg-transparent p-2 "
            />
          </div>
          <div className="flex flex-nowrap mx-2 mt-2">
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
          </div>
          <div className="flex flex-nowrap mx-2 mt-2 ">
            <select
              id="lane"
              className=" p-2 w-40 h-10 select select-primary select-sm rounded-lg border border-slate-300 bg-transparent  hover:border-slate-400 focus:z-10 focus:border-primary dark:border-navy-450 dark:hover:border-navy-400 dark:focus:border-accent text-left"
              onChange={(e) => setLaneId(e.target.value)}
            >
              <option value="" key="select_lane">
                Select Lane
              </option>
              {lanes?.map((lane) => (
                <option value={lane?.Name} key={lane.Id}>
                  {lane?.Name}
                </option>
              ))}
            </select>
          </div>

          <div className="flex flex-nowrap mx-2 mt-2">
            <select
              id="sublanes"
              className=" p-2 w-40 h-10 select select-primary select-sm rounded-lg border border-slate-300 bg-transparent  hover:border-slate-400 focus:z-10 focus:border-primary dark:border-navy-450 dark:hover:border-navy-400 dark:focus:border-accent text-left"
              onChange={(e) => setSublaneId(e.target.value)}
            >
              <option value="" key="select_sl">
                Select Sublane
              </option>
              {sublanes?.map((dp) => (
                <option value={dp?.name} key={dp.id}>
                  {dp?.name}
                </option>
              ))}
            </select>
          </div>

          <div className="flex flex-nowrap mx-2 mt-2">
            <select
              id="classes"
              className=" p-2 w-40 h-10 select select-primary select-sm rounded-lg border border-slate-300 bg-transparent  hover:border-slate-400 focus:z-10 focus:border-primary dark:border-navy-450 dark:hover:border-navy-400 dark:focus:border-accent text-left"
              onChange={(e) => setClassId(e.target.value)}
            >
              <option value="" key="select_class">
                Select Class
              </option>
              {classes?.map((dp) => (
                <option value={dp?.Id} key={dp.Id}>
                  {dp?.Name}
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
            <input
              type="number"
              className="form-input w-40 peer rounded-lg border border-slate-300 bg-transparent p-2 placeholder:text-slate-400/70 hover:z-10 hover:border-slate-400 focus:z-10 focus:border-primary dark:border-navy-450 dark:hover:border-navy-400 dark:focus:border-accent text-left"
              placeholder="Section"
              onChange={handleSection}
            ></input>
          </div>
          {import.meta.env.VITE_GATE_CODE === "PORTAL" ? (
            <div>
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

          <div className="flex flex-nowrap mx-2 mt-2">
            <button onClick={handleGet} className="p-2 w-20 h-10 btn btn-accent btn-sm">
              Get
            </button>
          </div>
          <div className="flex flex-nowrap mx-2 mt-2">
            <button onClick={handleExport} className="p-2 w-20 h-10 btn btn-accent btn-sm">
              Export
            </button>
          </div>
          <div className="flex flex-nowrap mx-2 mt-2">
            <span className="pt-0 px-2 text-lg font-semibold w-38">Count: {rowCount}</span>
            <span className="pt-0 px-2 text-lg font-semibold w-58">{`Total Amount: ${numberWithCommas(totalAmount)}`}</span>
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
          //suppressRowClickSelection="true"
          rowData={tollrecords}
          enableCellTextSelection={true}
          onGridReady={onGridReady}
          getRowHeight={getRowHeight}
          //onCellClicked={cellClicked}
        ></AgGridReact>
      </div>
      <div id="custom-lightbox-container" className="relative">
        {isImageViewerOpen && currentViewingImage && (
          <VehicleImageViewer data={currentViewingImage} isOpen={isImageViewerOpen} onClose={handleImageViewrClose} />
        )}
      </div>
    </div>
  );
};

export default TollLaneDetailReport;
