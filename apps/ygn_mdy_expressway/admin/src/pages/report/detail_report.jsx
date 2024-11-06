// import React, { useEffect, useMemo, useState } from "react";
// import { useNavigate } from "react-router-dom";
// import { AgGridReact } from "@ag-grid-community/react";
// import { ClientSideRowModelModule } from "@ag-grid-community/client-side-row-model";
// //import { InfiniteRowModelModule } from "@ag-grid-community/infinite-row-model";
// import "@ag-grid-community/styles/ag-grid.css";
// import "@ag-grid-community/styles/ag-theme-alpine.css";
// // import { produce } from "immer";
// import { useAuth } from "../../auth/auth_provider";
// import { dateFormatter, dateOnlyFormatter, stringChangeFormatter, timeFormatterDetail, vehicleClassFormatter } from "../../helpers/ag_grid_helpers";
// import DatePicker from "react-datepicker";
// import "react-datepicker/dist/react-datepicker.css";
// import { aggridformatMoney } from "../../helpers/number_helper";
// import { format, isValid } from "date-fns";
// import { GetSublanes, GetTollRecordByDate, GetTollUsers } from "../../data/toll_records_couchdb";
// import { ModuleRegistry } from "@ag-grid-community/core";
// import "@ag-grid-community/styles/ag-grid.css";
// import "@ag-grid-community/styles/ag-theme-quartz.css";
// import { CsvExportModule } from "@ag-grid-community/csv-export";
// import { useCallback } from "react";
// import { GetLanes, GetLanesByGateCode } from "../../data/lanes_couchdb";
// import { GetVehicleClasses } from "../../data";
// import { TollRecordDetailExcelExport } from "../../helpers/excel_helper";
// import { getDisplayMode } from "../../helpers/display_mode_helpers";
// import useUIStateStore from "../../store/ui_state_store";
// import VehicleNumberImageCellRenderer from "../../components/ag_grid/vehicle_number_cell_renderer";
// import VehicleImageViewer from "../../components/ag_grid/vehicle_image_viewer";
// import { ClimbingBoxLoader } from "react-spinners";

// ModuleRegistry.registerModules([ClientSideRowModelModule, CsvExportModule]);

// const TollLaneDetailReport = (props) => {
//   let auth = useAuth();
//   const [tollrecords, setTollRecords] = useState([]);
//   const [allTollRecordsFetched, setAllTollRecordsFetched] = useState(false);
//   const [lanes, setLanes] = useState([]);
//   const [numberplate, setNumberPlate] = useState();
//   const [tolllanes, setTollLanes] = useState();
//   const [laneId, setLaneId] = useState();
//   const [totalAmount, setTotalAmount] = useState(0);
//   const [gridApi, setGridApi] = useState(null);
//   const [gridColumnApi, setGridColumnApi] = useState(null);
//   const [rowCount, setRowCount] = useState(0);
//   const [count, setCount] = useState(0);
//   const [loading, setLoading] = useState(false);
//   const [sdate, setsDate] = useState();
//   const [edate, seteDate] = useState();
//   const [classes, setClasses] = useState([]);
//   const [classId, setClassId] = useState("");
//   const [users, setUsers] = useState([]);
//   const [userId, setUserId] = useState("");
//   const [vehicleType, setVehicleType] = useState("4");
//   const [sublanes, setSublanes] = useState([]);
//   const [sublaneId, setSublaneId] = useState("");
//   const [sectionId, setSectionId] = useState(null);
//   const [gate, setGate] = useState(import.meta.env.VITE_GATE_CODE);
//   const [isImageViewerOpen, setIsImageViewerOpen] = useState(false);
//   const [currentViewingImage, setCurrentViewingImage] = useState();
//   const [lanesByGate, setLanesByGate] = useState([]);
//   const displayMode = useUIStateStore((state) => state.displayMode);
//   console.log(gate);
//   const gates = [
//     { name: "3Jun", id: 1 },
//     { name: "PHYU", id: 2 },
//     { name: "CJun", id: 3 },
//     { name: "MTL", id: 4 },
//     { name: "SKI", id: 5 },
//     { name: "TGT", id: 6 },
//   ];

//   const VehicleType = [
//     { label: "Pay Car", value: 1 },
//     { label: "Free Car", value: 0 },
//     { label: "QR", value: 2 },
//   ];

//   const numberWithCommas = (x) => {
//     if (x) return x.toString().replace(/\B(?=(\d{3})+(?!\d))/g, ",");

//     return "0";
//   };

//   const navigate = useNavigate();

//   const handleTextChange = (e) => {
//     //gridApi.setQuickFilter(e.target.value);
//     gridApi.updateGridOptions({ quickFilterText: e.target.value });
//     const rowCount = gridApi.getModel().getRowCount();
//     setRowCount(rowCount);
//   };

//   const modules = useMemo(() => [ClientSideRowModelModule], []);

//   const placeNamesFormatter = (params) => {
//     if (params && params.value && params.value.length > 0) {
//       return params.value.map((p) => p.name).join(", ");
//     }
//     return "-";
//   };

//   const defaultColDef = useMemo(
//     () => ({
//       resizable: true,
//       sortable: true,
//     }),
//     []
//   );

//   const fetchLanes = useCallback(async () => {
//     const data = await GetLanes();

//     if (data) {
//       const sortedData = data.sort((a, b) => parseInt(a.Id, 10) - parseInt(b.Id, 10));
//       setLanes(sortedData);
//     }
//   }, []);

//   const fetchSublanes = useCallback(async () => {
//     const data = await GetSublanes();
//     if (data) {
//       setSublanes(data);
//     }
//   }, []);

//   const fetchUsers = useCallback(async () => {

//     const data = await GetTollUsers();
//     setUsers(data);
//   }, []);

//   const fetchClasses = useCallback(async () => {
//     const data = await GetVehicleClasses();
//     if (data) {
//       const sortedData = data.sort((a, b) => parseInt(a.Id, 10) - parseInt(b.Id, 10));
//       setClasses(sortedData);
//     }
//   }, []);
//   const fetchLanesByGate = useCallback(async () => {
//     try {
//       const data = await GetLanesByGateCode(gate);
//       console.log("Fetched lanes:", data);
//       if (data) {
//         const sortedData = data.sort((a, b) => parseInt(a.Id, 10) - parseInt(b.Id, 10));
//         setLanesByGate(sortedData);
//       }
//     } catch (error) {
//       console.error("Error fetching lanes by gate:", error);
//     }
//   }, [gate]);

//   useEffect(() => {
//     fetchLanes().catch(console.error);
//     fetchSublanes().catch(console.error);
//     fetchUsers().catch(console.error);
//     fetchClasses().catch(console.error);
//     fetchLanesByGate().catch(console.error);
//   }, []);

//   useEffect(() => {
//     fetchLanesByGate().catch(console.error);
//   }, [gate]);
//   console.log(lanesByGate);
//   useEffect(() => {
//     if (gridApi) {
//       //gridApi.setRowData(tollrecords); // deprecated
//       //gridApi.setGridOption("rowData", tollrecords);
//       gridApi.updateGridOptions({ rowData: tollrecords });
//     }
//   }, [tollrecords, gridApi]);

//   const handleNumberPlate = (e) => {
//     setNumberPlate(e.target.value);
//   };

//   const handleSection = (e) => {
//     const value = parseInt(e.target.value, 10);
//     setSectionId(value);
//   };

//   const parseDate = (date) => {
//     if (date instanceof Date) {
//       return date;
//     }
//     const parsedDate = new Date(date?.toString());
//     return isValid(parsedDate) ? parsedDate : null;
//   };

//   const sd = parseDate(sdate);
//   const ed = parseDate(edate);

//   let SDate = "";
//   let EDate = "";

//   if (sd) {
//     SDate = format(sd, "dd-MM-yy h:m a");
//   }

//   if (ed) {
//     EDate = format(ed, "dd-MM-yy h:m a");
//   }

//   let starttime = sd || null;
//   let endtime = ed || null;

//   const handleGet = async () => {
//     setTollRecords([]);
//     setRowCount(0);
//     setTotalAmount(0);
//     setLoading(true);

//     let starttime = new Date(sdate?.getTime() + 6.5 * 60 * 60 * 1000);
//     let endtime = new Date(edate?.getTime() + 6.5 * 60 * 60 * 1000);

//     try {
//       if (import.meta.env.VITE_GATE_CODE === "PORTAL") {
//         if (starttime && endtime && gate != "PORTAL") {
//           const tollrecords = await GetTollRecordByDate(gate, starttime, endtime, laneId, userId, numberplate, vehicleType, sublaneId, classId, sectionId);
//           if (tollrecords.length > 0) {
//             setTollRecords(tollrecords);
//             setRowCount(tollrecords.length);
//             let total = tollrecords.reduce((a, c) => a + c.totalFare, 0);
//             setTotalAmount(total);
//           }
//         }
//       } else {
//         if (starttime && endtime) {
//           const tollrecords = await GetTollRecordByDate(gate, starttime, endtime, laneId, userId, numberplate, vehicleType, sublaneId, classId, sectionId);
//           if (tollrecords.length > 0) {
//             setTollRecords(tollrecords);
//             setRowCount(tollrecords.length);
//             let total = tollrecords.reduce((a, c) => a + c.totalFare, 0);
//             setTotalAmount(total);
//           }
//         }
//       }
//       setLoading(false);
//     } catch {
//       setLoading(false);
//     }

//     console.log("handleGet");
//   };

//   const handleGet2 = async () => {
//     if (gate != "PORTAL") {
//       setLoading(true);
//       const initialChunkSize = 50; // Size of the first chunk
//       const initialRows = await fetchData(0, initialChunkSize);
//       setTollRecords(initialRows);

//       // Start fetching the remaining data in the background
//       fetchAllDataInBackground(initialChunkSize);
//       // if (gridApi) {
//       //   gridApi.setDatasource(dataSource);
//       // }
//     }
//   };

//   const fetchData = async (startRow, endRow) => {
//     let starttime = new Date(sdate?.getTime() + 6.5 * 60 * 60 * 1000);
//     let endtime = new Date(edate?.getTime() + 6.5 * 60 * 60 * 1000);

//     const limit = endRow - startRow;
//     const skip = startRow;
//     console.log("gate", typeof(gate));
//     // PORTAL,3Jun,CJun from select box
//     // 1 from env file
//     let code = "";
//     if (gate !== "1" && gate !== "2" && gate !== "3" && gate !== "4" && gate !== "5" && gate !== "6") {
//       let gatecode = gates.find((g) => g.name == gate);
//       console.log(gatecode);
//       code = gatecode.id.toString();
//       console.log(typeof(code));
//     } else {
//       code = gate;
//     }
//     const rows = await GetTollRecordByDate(code, starttime, endtime, laneId, userId, numberplate, vehicleType, sublaneId, classId, sectionId, skip, limit);
//     if (rows && rows.length > 0) {
//       //const rows = response.data.rows.map((row) => row.doc); // Adjust based on your data structure
//       for (let i = 0; i < rows.length; i++) {
//         rows[i].imagePath = `${window._env_.IMAGE_BASE}/${gate}/${rows[i].imagePath}`;
//       }

//       // Update row count and total price incrementally
//       const total = rows.reduce((sum, row) => sum + (row.totalFare || 0), 0);

//       if (startRow === 0) {
//         setRowCount(rows.length);
//         setTotalAmount(total);
//       } else {
//         setRowCount((prevCount) => prevCount + rows.length);
//         setTotalAmount((prevTotal) => prevTotal + total);
//       }
//       return rows;
//     }
//     return [];
//   };

//   const fetchAllDataInBackground = async (startRow) => {
//     const chunkSize = 500; // Adjust the chunk size as needed
//     let moreData = true;
//     try {
//       while (moreData) {
//         const rows = await fetchData(startRow, startRow + chunkSize);
//         // setTollRecords(
//         //   produce((draft) => {
//         //     draft.push(rows);
//         //   })
//         // );
//         setTollRecords((prevData) => [...prevData, ...rows]);
//         if (rows.length < chunkSize) {
//           moreData = false;
//           setAllTollRecordsFetched(true);
//         }
//         startRow += chunkSize;
//       }
//     } finally {
//       setLoading(false);
//     }
//   };

//   const dataSource = {
//     rowCount: null, // Return null if the number of rows is unknown
//     getRows: async (params) => {
//       const startRow = params.startRow;
//       const endRow = params.endRow;

//       try {
//         const rows = await fetchData(startRow, endRow);
//         const lastRow = rows.length < endRow - startRow ? startRow + rows.length : -1;
//         params.successCallback(rows, lastRow);
//       } catch (error) {
//         params.failCallback();
//       }
//     },
//   };

//   const handleTollLane = (e) => {
//     setTollLanes(e.target.value);
//   };
//   const handleExport = () => {
//     if (tollrecords) {
//       TollRecordDetailExcelExport(
//         tollrecords,
//         sdate,
//         edate,
//         VehicleType[vehicleType]?.label,
//         laneId,
//         sublaneId,
//         classId,
//         numberplate,
//         sectionId,
//         rowCount,
//         totalAmount
//       );
//     }
//   };

//   const onCellRendererViewImageClick = useCallback((value) => {
//     console.log(value);
//     setCurrentViewingImage(value);
//     setIsImageViewerOpen(true);
//     //alert(`Button clicked in row with value: ${value}`);
//   }, []);

//   const columnDefs = useMemo(
//     () => [
//       {
//         headerName: "No",
//         field: "rowIndex",
//         valueGetter: (params) => String(params.node.rowIndex + 1),
//         valueFormatter: stringChangeFormatter,
//         width: 70,
//       },
//       {
//         headerName: "Plate",
//         field: "vehicleId",
//         width: 150,
//         cellRenderer: VehicleNumberImageCellRenderer,
//         cellRendererParams: {
//           onButtonClick: onCellRendererViewImageClick,
//         },
//       },
//       {
//         headerName: "Class",
//         field: "vehicleClassCode",
//         valueFormatter: vehicleClassFormatter,
//         width: 100,
//       },
//       {
//         headerName: "Date",
//         field: "createdAt",
//         valueFormatter: dateFormatter,
//         width: 150,
//       },
//       {
//         headerName: "Section",
//         field: "section",
//         width: 80,
//       },
//       { headerName: "Sublane", field: "sublaneName", width: 120 },
//       { headerName: "Lane", field: "tollLaneName", width: 120 },
//       {
//         headerName: "Gate Id",
//         field: "tollGateId",
//         valueFormatter: stringChangeFormatter,
//         width: 100,
//       },
//       { headerName: "Weight", field: "weight", width: 100 },
//       {
//         headerName: "Fare",
//         field: "tollFare",
//         valueFormatter: aggridformatMoney,
//         width: 100,
//         cellStyle: { textAlign: "right" },
//       },
//       { headerName: "From", field: "fromGateCode", width: 100 },
//       { headerName: "To", field: "toGateCode", width: 100 },
//       { headerName: "Slip No", field: "slipNumber", width: 100 },
//     ],
//     [starttime, endtime]
//   );

//   const getRowHeight = (params) => {
//     return 100;
//     //return params.data.imagePath?.toUpperCase() === "MANUAL" ? 50 : 150; // Default height
//   };

//   const cellClicked = (params) => {
//     params.node.setSelected(true);
//   };

//   const handleImageViewrClose = () => {
//     setIsImageViewerOpen(false);
//   };

//   const onGridReady = (params) => {
//     setGridApi(params.api);
//     setGridColumnApi(params.columnApi);
//     //params.api.setQuickFilter("");
//     params.api.updateGridOptions({ quickFilterText: "" });
//     //params.api.setDatasource(dataSource);
//   };

//   return (
//     <div className="relative flex flex-col h-full">
//       <div className="w-full flex flex-row px-6 py-0 justify-center">
//         <span className="text-3xl font-semibold capitalize">Detail Report</span>
//       </div>
//       <div className="w-full flex flex-wrap p-1 pb-2 pl-4">
//         <div className="flex flex-wrap ml-14">
//           <div className="flex flex-nowrap mx-2 mt-2 ">
//             <DatePicker
//               id="Time"
//               name="Time"
//               placeholderText="From Time"
//               selected={sdate}
//               maxDate={new Date()}
//               showTimeSelect
//               timeFormat="HH:mm"
//               onChange={(date) => setsDate(date)}
//               autoComplete="off"
//               dateFormat="dd/MM/yyyy HH:mm"
//               enableCellTextSelection={true}
//               className="form-input w-40 peer  rounded-lg border border-slate-300 bg-transparent p-2  "
//               style={{ marginLeft: "100px !important" }}
//             />
//           </div>
//           <div className="flex flex-nowrap mx-2 mt-2">
//             <DatePicker
//               id="Time"
//               name="Time2"
//               placeholderText="To Time"
//               selected={edate}
//               maxDate={new Date()}
//               showTimeSelect
//               timeFormat="HH:mm"
//               onChange={(date) => seteDate(date)}
//               autoComplete="off"
//               dateFormat="dd/MM/yyyy HH:mm"
//               className="form-input w-40 peer rounded-lg border border-slate-300 bg-transparent p-2 "
//             />
//           </div>
//           {import.meta.env.VITE_GATE_CODE === "PORTAL" ? (
//             <div>
//               <select
//                 id="gates"
//                 className=" p-2 my-2 w-40 h-10 select select-primary select-sm rounded-lg border border-slate-300 bg-transparent  hover:border-slate-400 focus:z-10 focus:border-primary dark:border-navy-450 dark:hover:border-navy-400 dark:focus:border-accent text-left"
//                 onChange={(e) => setGate(e.target.value)}
//               >
//                 <option value="" key="select_gate">
//                   Select Gate
//                 </option>
//                 {gates?.map((dp) => (
//                   <option value={dp?.name} key={dp.id}>
//                     {dp?.name}
//                   </option>
//                 ))}
//               </select>
//             </div>
//           ) : (
//             ""
//           )}
//           <div className="flex flex-nowrap mx-2 mt-2">
//             <select
//               id="lane"
//               className=" p-2 w-40 h-10 select select-primary select-sm rounded-lg border border-slate-300 bg-transparent  hover:border-slate-400 focus:z-10 focus:border-primary dark:border-navy-450 dark:hover:border-navy-400 dark:focus:border-accent text-left"
//               onChange={(e) => setVehicleType(parseInt(e.target.value))}
//             >
//               <option value="4" key="select_vt">
//                 Select Vehicle Type
//               </option>
//               {VehicleType?.map((lane) => (
//                 <option value={lane?.value} key={lane.value}>
//                   {lane?.label}
//                 </option>
//               ))}
//             </select>
//           </div>
//           {import.meta.env.VITE_GATE_CODE === "PORTAL" ? (
//             <div className="flex flex-nowrap mx-2 mt-2">
//               <select
//                 id="lane"
//                 className="p-2 w-40 h-10 select select-primary select-sm rounded-lg border border-slate-300 bg-transparent hover:border-slate-400 focus:z-10 focus:border-primary dark:border-navy-450 dark:hover:border-navy-400 dark:focus:border-accent text-left"
//                 onChange={(e) => setLaneId(e.target.value)}
//               >
//                 <option value="" key="select_lane">
//                   Select Lane
//                 </option>
//                 {lanesByGate?.map((lane) => (
//                   <option value={lane?.Name} key={lane.Id}>
//                     {lane?.Name}
//                   </option>
//                 ))}
//               </select>
//             </div>
//           ) : (
//             <div className="flex flex-nowrap mx-2 mt-2">
//               <select
//                 id="lane"
//                 className="p-2 w-40 h-10 select select-primary select-sm rounded-lg border border-slate-300 bg-transparent hover:border-slate-400 focus:z-10 focus:border-primary dark:border-navy-450 dark:hover:border-navy-400 dark:focus:border-accent text-left"
//                 onChange={(e) => setLaneId(e.target.value)}
//               >
//                 <option value="" key="select_lane">
//                   Select Lane
//                 </option>
//                 {lanes?.map((lane) => (
//                   <option value={lane?.Name} key={lane.Id}>
//                     {lane?.Name}
//                   </option>
//                 ))}
//               </select>
//             </div>
//           )}

//           {import.meta.env.VITE_GATE_CODE === "PORTAL" ? null : (
//             <div className="flex flex-nowrap mx-2 mt-2">
//               <select
//                 id="sublanes"
//                 className=" p-2 w-40 h-10 select select-primary select-sm rounded-lg border border-slate-300 bg-transparent  hover:border-slate-400 focus:z-10 focus:border-primary dark:border-navy-450 dark:hover:border-navy-400 dark:focus:border-accent text-left"
//                 onChange={(e) => setSublaneId(e.target.value)}
//               >
//                 <option value="" key="select_sl">
//                   Select Sublane
//                 </option>
//                 {sublanes?.map((dp) => (
//                   <option value={dp?.name} key={dp.id}>
//                     {dp?.name}
//                   </option>
//                 ))}
//               </select>
//             </div>
//           )}

//           <div className="flex flex-nowrap mx-2 mt-2">
//             <select
//               id="classes"
//               className=" p-2 w-40 h-10 select select-primary select-sm rounded-lg border border-slate-300 bg-transparent  hover:border-slate-400 focus:z-10 focus:border-primary dark:border-navy-450 dark:hover:border-navy-400 dark:focus:border-accent text-left"
//               onChange={(e) => setClassId(e.target.value)}
//             >
//               <option value="" key="select_class">
//                 Select Class
//               </option>
//               {classes?.map((dp) => (
//                 <option value={dp?.Id} key={dp.Id}>
//                   {dp?.Name}
//                 </option>
//               ))}
//             </select>
//           </div>
//           <div className="flex flex-nowrap mx-2 mt-2">
//             <input
//               type="text"
//               className="form-input w-40 peer rounded-lg border border-slate-300 bg-transparent p-2 placeholder:text-slate-400/70 hover:z-10 hover:border-slate-400 focus:z-10 focus:border-primary dark:border-navy-450 dark:hover:border-navy-400 dark:focus:border-accent text-left"
//               placeholder="NumberPlate"
//               onChange={handleNumberPlate}
//             ></input>
//           </div>
//           <div className="flex flex-nowrap mx-2 mt-2">
//             <input
//               type="number"
//               className="form-input w-40 peer rounded-lg border border-slate-300 bg-transparent p-2 placeholder:text-slate-400/70 hover:z-10 hover:border-slate-400 focus:z-10 focus:border-primary dark:border-navy-450 dark:hover:border-navy-400 dark:focus:border-accent text-left"
//               placeholder="Section"
//               onChange={handleSection}
//             ></input>
//           </div>
//           <div className="flex flex-nowrap mx-2 mt-2">
//             <button onClick={handleGet2} disabled={loading} className="p-2 w-20 h-10 btn btn-accent btn-sm">
//               Get <span className="loading loading-spinner text-info" style={{ display: loading ? "flex" : "none" }}></span>
//             </button>
//           </div>
//           <div className="flex flex-nowrap mx-2 mt-2">
//             <button onClick={handleExport} className="p-2 w-20 h-10 btn btn-accent btn-sm">
//               Export
//             </button>
//           </div>
//           <div className="flex flex-nowrap mx-2 mt-2">
//             <span className="pt-0 px-2 text-lg font-semibold w-38">Count: {rowCount}</span>
//             <span className="pt-0 px-2 text-lg font-semibold w-58">Total Fare: {numberWithCommas(totalAmount)} K</span>
//           </div>
//         </div>
//       </div>
//       <div className="p-2 w-full h-[calc(100vh-160px)] mx-2">
//         <AgGridReact
//           className={displayMode == "dark" ? "ag-theme-alpine-auto-dark" : "ag-theme-alpine"}
//           animateRows="true"
//           modules={modules}
//           columnDefs={columnDefs}
//           defaultColDef={defaultColDef}
//           rowSelection={"single"}
//           //suppressRowClickSelection="true"
//           rowData={tollrecords}
//           enableCellTextSelection={true}
//           onGridReady={onGridReady}
//           getRowHeight={getRowHeight}
//           //onCellClicked={cellClicked}
//           rowModelType="clientSide"
//           paginationPageSize={100}
//           //cacheBlockSize={100}
//         ></AgGridReact>
//       </div>
//       <div id="custom-lightbox-container" className="relative">
//         {isImageViewerOpen && currentViewingImage && (
//           <VehicleImageViewer data={currentViewingImage} gate={gate} isOpen={isImageViewerOpen} onClose={handleImageViewrClose} />
//         )}
//       </div>
//     </div>
//   );
// };

// export default TollLaneDetailReport;

import React, { useEffect, useMemo, useState } from "react";
import { useNavigate } from "react-router-dom";
import { AgGridReact } from "@ag-grid-community/react";
import { ClientSideRowModelModule } from "@ag-grid-community/client-side-row-model";
//import { InfiniteRowModelModule } from "@ag-grid-community/infinite-row-model";
import "@ag-grid-community/styles/ag-grid.css";
import "@ag-grid-community/styles/ag-theme-alpine.css";
// import { produce } from "immer";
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
import { GetLanes, GetLanesByGateCode } from "../../data/lanes_couchdb";
import { GetVehicleClasses } from "../../data";
import { TollRecordDetailExcelExport } from "../../helpers/excel_helper";
import { getDisplayMode } from "../../helpers/display_mode_helpers";
import useUIStateStore from "../../store/ui_state_store";
import VehicleNumberImageCellRenderer from "../../components/ag_grid/vehicle_number_cell_renderer";
import VehicleImageViewer from "../../components/ag_grid/vehicle_image_viewer";
import { ClimbingBoxLoader } from "react-spinners";

ModuleRegistry.registerModules([ClientSideRowModelModule, CsvExportModule]);

const TollLaneDetailReport = (props) => {
  let auth = useAuth();
  const [tollrecords, setTollRecords] = useState([]);
  const [allTollRecordsFetched, setAllTollRecordsFetched] = useState(false);
  const [lanes, setLanes] = useState([]);
  const [numberplate, setNumberPlate] = useState();
  const [tolllanes, setTollLanes] = useState();
  const [laneId, setLaneId] = useState();
  const [totalAmount, setTotalAmount] = useState(0);
  const [gridApi, setGridApi] = useState(null);
  const [gridColumnApi, setGridColumnApi] = useState(null);
  const [rowCount, setRowCount] = useState(0);
  const [count, setCount] = useState(0);
  const [loading, setLoading] = useState(false);
  const [sdate, setsDate] = useState();
  const [edate, seteDate] = useState();
  // const [classes, setClasses] = useState([]);
  const [classId, setClassId] = useState("");
  const [users, setUsers] = useState([]);
  const [userId, setUserId] = useState("");
  const [vehicleType, setVehicleType] = useState("4");
  const [sublanes, setSublanes] = useState([]);
  const [sublaneId, setSublaneId] = useState("");
  const [sectionId, setSectionId] = useState(null);
  const [gate, setGate] = useState(null);
  const gateFromEnv = import.meta.env.VITE_GATE_CODE;
  const [isImageViewerOpen, setIsImageViewerOpen] = useState(false);
  const [currentViewingImage, setCurrentViewingImage] = useState();
  const [lanesByGate, setLanesByGate] = useState([]);
  const displayMode = useUIStateStore((state) => state.displayMode);

  const gates = [
    { name: "3Jun", id: 1 },
    { name: "PHYU", id: 2 },
    { name: "CJun", id: 3 },
    { name: "MTL", id: 4 },
    { name: "SKI", id: 5 },
    { name: "TGT", id: 6 },
  ];

  const classes = [
    { Name: "Class 1", Id: "1" },
    { Name: "Class 2", Id: "2" },
    { Name: "Class 3", Id: "3" },
    { Name: "Class 4", Id: "4" },
    { Name: "Class 5", Id: "5" },
    { Name: "Class 6", Id: "6" },
    { Name: "Class 7", Id: "7" },
    { Name: "Class 8", Id: "8" },
    { Name: "Class 9", Id: "9" },
    { Name: "Class 10", Id: "10" },
    { Name: "Class 11", Id: "11" },
    { Name: "Class 12", Id: "12" },
    { Name: "Class 13", Id: "13" },
    { Name: "Class 14", Id: "14" },
    { Name: "Class 15", Id: "15" },
    { Name: "Class 16", Id: "16" },
    { Name: "Class 17", Id: "17" },
    { Name: "Class 18", Id: "18" },
    { Name: "Class 19", Id: "19" },
    { Name: "Class 20", Id: "20" },
    { Name: "Class 21", Id: "21" },
    { Name: "Class 22", Id: "22" },
  ];

  const VehicleType = [
    { label: "Pay Car", value: 1 },
    { label: "Free Car", value: 0 },
    { label: "QR", value: 2 },
    { label: "Handwriting", value: 0 },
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

  const fetchSublanes = useCallback(async () => {
    const data = await GetSublanes();
    if (data) {
      setSublanes(data);
    }
  }, []);

  const fetchUsers = useCallback(async () => {
    const data = await GetTollUsers();
    setUsers(data);
  }, []);
  console.log(classes);
  // const fetchClasses = useCallback(async () => {
  //   const data = await GetVehicleClasses();
  //   if (data) {
  //     const sortedData = data.sort((a, b) => parseInt(a.Id, 10) - parseInt(b.Id, 10));
  //     setClasses(sortedData);
  //   }
  // }, []);
  const fetchLanesByGate = useCallback(async () => {
    try {
      const data = await GetLanesByGateCode(gate);
      console.log("Fetched lanes:", data);
      if (data) {
        const sortedData = data.sort((a, b) => parseInt(a.Id, 10) - parseInt(b.Id, 10));
        setLanesByGate(sortedData);
      }
    } catch (error) {
      console.error("Error fetching lanes by gate:", error);
    }
  }, [gate]);

  useEffect(() => {
    fetchLanes().catch(console.error);
    fetchSublanes().catch(console.error);
    fetchUsers().catch(console.error);
    // fetchClasses().catch(console.error);
    fetchLanesByGate().catch(console.error);
  }, []);

  useEffect(() => {
    fetchLanesByGate().catch(console.error);
  }, [gate]);
  console.log(lanesByGate);
  useEffect(() => {
    if (gridApi) {
      //gridApi.setRowData(tollrecords); // deprecated
      //gridApi.setGridOption("rowData", tollrecords);
      gridApi.updateGridOptions({ rowData: tollrecords });
    }
  }, [tollrecords, gridApi]);

  const handleNumberPlate = (e) => {
    setNumberPlate(e.target.value);
  };

  const handleSection = (e) => {
    const value = parseInt(e.target.value, 10);
    setSectionId(value);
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

  const handleGet = async () => {
    setTollRecords([]);
    setRowCount(0);
    setTotalAmount(0);
    setLoading(true);

    let starttime = new Date(sdate?.getTime() + 6.5 * 60 * 60 * 1000);
    let endtime = new Date(edate?.getTime() + 6.5 * 60 * 60 * 1000);

    try {
      if (import.meta.env.VITE_GATE_CODE === "PORTAL") {
        if (starttime && endtime && gate != "PORTAL") {
          const tollrecords = await GetTollRecordByDate(gate, starttime, endtime, laneId, userId, numberplate, vehicleType, sublaneId, classId, sectionId);
          if (tollrecords.length > 0) {
            setTollRecords(tollrecords);
            setRowCount(tollrecords.length);
            let total = tollrecords.reduce((a, c) => a + c.totalFare, 0);
            setTotalAmount(total);
          }
        }
      } else {
        if (starttime && endtime) {
          const tollrecords = await GetTollRecordByDate(gate, starttime, endtime, laneId, userId, numberplate, vehicleType, sublaneId, classId, sectionId);
          if (tollrecords.length > 0) {
            setTollRecords(tollrecords);
            setRowCount(tollrecords.length);
            let total = tollrecords.reduce((a, c) => a + c.totalFare, 0);
            setTotalAmount(total);
          }
        }
      }
      setLoading(false);
    } catch {
      setLoading(false);
    }

    console.log("handleGet");
  };

  const handleGet2 = async () => {
    if (gate != "PORTAL") {
      setLoading(true);
      const initialChunkSize = 50; // Size of the first chunk
      const initialRows = await fetchData(0, initialChunkSize);
      setTollRecords(initialRows);

      // Start fetching the remaining data in the background
      fetchAllDataInBackground(initialChunkSize);
      // if (gridApi) {
      //   gridApi.setDatasource(dataSource);
      // }
    }
  };

  // const fetchData = async (startRow, endRow) => {
  //   let starttime = new Date(sdate?.getTime() + 6.5 * 60 * 60 * 1000);
  //   let endtime = new Date(edate?.getTime() + 6.5 * 60 * 60 * 1000);

  //   const limit = endRow - startRow;
  //   const skip = startRow;
  //   console.log("gate", typeof (gate));
  //   // PORTAL,3Jun,CJun from select box
  //   // 1 from env file
  //   let code = "";
  //   if (gate !== "1" && gate !== "2" && gate !== "3" && gate !== "4" && gate !== "5" && gate !== "6") {
  //     let gatecode = gates.find((g) => g.name == gate);
  //     console.log(gatecode);
  //     code = gatecode.id.toString();
  //     console.log(typeof (code));
  //   } else {
  //     code = gate;
  //   }
  //   const rows = await GetTollRecordByDate(code, starttime, endtime, laneId, userId, numberplate, vehicleType, sublaneId, classId, sectionId, skip, limit);
  //   if (rows && rows.length > 0) {
  //     //const rows = response.data.rows.map((row) => row.doc); // Adjust based on your data structure
  //     for (let i = 0; i < rows.length; i++) {
  //       rows[i].imagePath = `${window._env_.IMAGE_BASE}/${gate}/${rows[i].imagePath}`;
  //     }

  //     // Update row count and total price incrementally
  //     const total = rows.reduce((sum, row) => sum + (row.totalFare || 0), 0);

  //     if (startRow === 0) {
  //       setRowCount(rows.length);
  //       setTotalAmount(total);
  //     } else {
  //       setRowCount((prevCount) => prevCount + rows.length);
  //       setTotalAmount((prevTotal) => prevTotal + total);
  //     }
  //     return rows;
  //   }
  //   return [];
  // };

  const fetchData = async (startRow, endRow) => {
    let starttime = new Date(sdate?.getTime() + 6.5 * 60 * 60 * 1000);
    let endtime = new Date(edate?.getTime() + 6.5 * 60 * 60 * 1000);

    const limit = endRow - startRow;
    const skip = startRow;

    let code = "";
    if (gateFromEnv !== "1" && gateFromEnv !== "2" && gateFromEnv !== "3" && gateFromEnv !== "4" && gateFromEnv !== "5" && gateFromEnv !== "6") {
      let gatecode = gates.find((g) => g.name == gate);
      code = gatecode?.id.toString();
      console.log(code);
    } else {
      code = gateFromEnv;
    }

    const rows = await GetTollRecordByDate(code, starttime, endtime, laneId, userId, numberplate, vehicleType, sublaneId, classId, sectionId, skip, limit);

    if (rows && rows.length > 0) {
      for (let i = 0; i < rows.length; i++) {
        if (import.meta.env.VITE_GATE_CODE == "PORTAL") {
          rows[i].imagePath = `${window._env_.IMAGE_BASE}/${gate}/${rows[i].imagePath}`;
        } else {
          rows[i].imagePath = `${window._env_.IMAGE_BASE}/${rows[i].imagePath}`;
        }
      }

      const total = rows.reduce((sum, row) => sum + (row.totalFare || 0), 0);

      if (startRow === 0) {
        setRowCount(rows.length);
        setTotalAmount(total);
      } else {
        setRowCount((prevCount) => prevCount + rows.length);
        setTotalAmount((prevTotal) => prevTotal + total);
      }

      return rows;
    }

    return [];
  };

  const fetchAllDataInBackground = async (startRow) => {
    const chunkSize = 500; // Adjust the chunk size as needed
    let moreData = true;
    try {
      while (moreData) {
        const rows = await fetchData(startRow, startRow + chunkSize);
        // setTollRecords(
        //   produce((draft) => {
        //     draft.push(rows);
        //   })
        // );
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

  const dataSource = {
    rowCount: null, // Return null if the number of rows is unknown
    getRows: async (params) => {
      const startRow = params.startRow;
      const endRow = params.endRow;

      try {
        const rows = await fetchData(startRow, endRow);
        const lastRow = rows.length < endRow - startRow ? startRow + rows.length : -1;
        params.successCallback(rows, lastRow);
      } catch (error) {
        params.failCallback();
      }
    },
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
    console.log(value);
    setCurrentViewingImage(value);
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

  const onGridReady = (params) => {
    setGridApi(params.api);
    setGridColumnApi(params.columnApi);
    //params.api.setQuickFilter("");
    params.api.updateGridOptions({ quickFilterText: "" });
    //params.api.setDatasource(dataSource);
  };

  return (
    <div className="relative flex flex-col h-full">
      <div className="w-full flex flex-row px-6 py-0 justify-center">
        <span className="text-3xl font-semibold capitalize">Detail Report</span>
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
          {import.meta.env.VITE_GATE_CODE === "PORTAL" ? (
            <div>
              <select
                id="gates"
                className=" p-2 my-2 w-40 h-10 select select-primary select-sm rounded-lg border border-slate-300 bg-transparent  hover:border-slate-400 focus:z-10 focus:border-primary dark:border-navy-450 dark:hover:border-navy-400 dark:focus:border-accent text-left"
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
          {import.meta.env.VITE_GATE_CODE === "PORTAL" ? (
            <div className="flex flex-nowrap mx-2 mt-2">
              <select
                id="lane"
                className="p-2 w-40 h-10 select select-primary select-sm rounded-lg border border-slate-300 bg-transparent hover:border-slate-400 focus:z-10 focus:border-primary dark:border-navy-450 dark:hover:border-navy-400 dark:focus:border-accent text-left"
                onChange={(e) => setLaneId(e.target.value)}
              >
                <option value="" key="select_lane">
                  Select Lane
                </option>
                {lanesByGate?.map((lane) => (
                  <option value={lane?.Name} key={lane.Id}>
                    {lane?.Name}
                  </option>
                ))}
              </select>
            </div>
          ) : (
            <div className="flex flex-nowrap mx-2 mt-2">
              <select
                id="lane"
                className="p-2 w-40 h-10 select select-primary select-sm rounded-lg border border-slate-300 bg-transparent hover:border-slate-400 focus:z-10 focus:border-primary dark:border-navy-450 dark:hover:border-navy-400 dark:focus:border-accent text-left"
                onChange={(e) => setLaneId(e.target.value)}
              >
                <option value="" key="select_lane">
                  Select Lane
                </option>
                {lanes?.map((lane) => (
                  <option value={lane?.Name} key={lane.ip}>
                    {lane?.Name}
                  </option>
                ))}
              </select>
            </div>
          )}

          {import.meta.env.VITE_GATE_CODE === "PORTAL" ? null : (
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
          )}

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
          <div className="flex flex-nowrap mx-2 mt-2">
            <button onClick={handleGet2} disabled={loading} className="p-2 w-20 h-10 btn btn-accent btn-sm">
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
            <span className="pt-0 px-2 text-lg font-semibold w-58">Total Fare: {numberWithCommas(totalAmount)} K</span>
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
          rowModelType="clientSide"
          paginationPageSize={100}
          //cacheBlockSize={100}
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
