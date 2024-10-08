/* eslint-disable react-hooks/exhaustive-deps */
import React, { useEffect, useMemo, useState } from "react";
import { useNavigate } from "react-router-dom";
import { AgGridReact } from "@ag-grid-community/react";
import { ClientSideRowModelModule } from "@ag-grid-community/client-side-row-model";
import "@ag-grid-community/styles/ag-grid.css";
import "@ag-grid-community/styles/ag-theme-alpine.css";
import { useAuth } from "../../auth/auth_provider";
import {
  thousandsSeparator,
} from "../../helpers/ag_grid_helpers";
import DatePicker, { setDefaultLocale } from "react-datepicker";
import "react-datepicker/dist/react-datepicker.css";
import { aggridformatMoney, numberWithCommas } from "../../helpers/number_helper";
import { format, isValid } from "date-fns";
import { ModuleRegistry } from "@ag-grid-community/core";
import "@ag-grid-community/styles/ag-grid.css";
import "@ag-grid-community/styles/ag-theme-quartz.css";
import { CsvExportModule } from "@ag-grid-community/csv-export";
import { useCallback } from "react";
import { GetLanes, GetLanesByGateCode } from "../../data/lanes_couchdb";
import LinkCellRenderer from "../../components/ag_grid/link_cell_renderer";
import { GetUsers, GetVehicleClasses } from "../../data";
import { GetSectionRecordByDate, GetSectionRecordByLane, GetTollRecords } from "../../data/toll_records_couchdb";
import LoadingIndicator from "../../components/loading_indicator";
import { TollRecordBySectionExcelExport } from "../../helpers/excel_helper";
import useUIStateStore from "../../store/ui_state_store";
ModuleRegistry.registerModules([ClientSideRowModelModule, CsvExportModule]);

const SectionDetailPage = (props) => {
  const [users, setUsers] = useState([]);
  const [sdate, setsDate] = useState();
  const [edate, seteDate] = useState();
  const [tollrecord, setTollRecord] = useState([]);
  const [gridApi, setGridApi] = useState(null);
  const [laneId, setLaneId] = useState();
  const [userId, setUserId] = useState();
  const [lane, setLane] = useState([]);
  const [vehicleid, setVehicleId] = useState();
  const [sectionId, setSectionId] = useState(null);
  const [lanesByGate, setLanesByGate] = useState([]);
  const [gridColumnApi, setGridColumnApi] = useState(null);
  const [rowCount, setRowCount] = useState(0);
  const [totalAmount, setTotalAmount] = useState(0);
  let [loading, setLoading] = useState(false);
  const [gate, setGate] = useState("")
  const gateFromEnv = import.meta.env.VITE_GATE_CODE;
  const navigate = useNavigate();
  let auth = useAuth();
  const gates = [
    { name: "3Jun", id: 1 },
    { name: "PHYU", id: 2 },
    { name: "cJun", id: 3 },
    { name: "MTL", id: 4 },
    { name: "SKI", id: 5 },
    { name: "TGT", id: 6 },
  ];

  let gateId;
  switch (gate) {
    case "3Jun":
      gateId = "1";
      break;
    case "PHYU":
      gateId = "2";
      break;
    case "cJun":
      gateId = "3";
      break;
    case "MTL":
      gateId = "4";
      break;
    case "SKI":
      gateId = "5";
      break;
    case "TGT":
      gateId = "6";
      break;
    default:
      gateId = "";
  }
  const displayMode = useUIStateStore((state) => state.displayMode);

  const loadLane = async () => {
    try {
      if (gateFromEnv !== "PORTAL") {
        const allLanes = await GetLanes();
        console.log(allLanes)
        if (allLanes) {
          const sortedData = allLanes.sort((a, b) => parseInt(a.Id, 10) - parseInt(b.Id, 10));
          setLane(sortedData);
        }
      } else {

        if (gate) {
          const lanesByGate = await GetLanesByGateCode(gate);
          setLane(lanesByGate);
        }
      }
    } catch (error) {
      console.error("Error loading lanes:", error);
    }
  };

  const loadUser = async () => {
    const allusers = await GetUsers();
    let cashierUser = allusers.filter((u) => u.role === "CASHIER");
    console.log(cashierUser);
    setUsers(cashierUser);
  };

  useEffect(() => {
    const loadLanesTemp = async () => loadLane();
    const loadUserTemp = async () => loadUser();
    loadLanesTemp();
    loadUserTemp();
    setLoading(false);
  }, [gate]);

  const modules = useMemo(() => [ClientSideRowModelModule], []);

  const columnDefs = useMemo(
    () => [


      { headerName: "Vehicle Class", field: "className", width: 150, cellStyle: { textAlign: "center" } },
      { headerName: "Lane Name", field: "tollLaneName", width: 150, type: "rightAligned" },
      { headerName: "Free Pass Count", field: "freePassCount", width: 150, type: "rightAligned" },
      { headerName: "Pay Count", field: "tollFareCount", width: 150, type: "rightAligned" },
      { headerName: "Total Fare (K)", field: "totalFareAmount", width: 200, valueFormatter: thousandsSeparator, type: "rightAligned" },
    ],
    []
  );

  const defaultColDef = useMemo(
    () => ({
      resizable: true,
      sortable: true,
    }),
    []
  );

  const onGridReady = (params) => {
    setGridApi(params.api);
    setGridColumnApi(params.columnApi);
  };

  console.log(tollrecord)

  const handleGet = async () => {
    setLoading(true);
    setTollRecord([]);  // Reset the state before fetching new data

    try {

      const tollRecords = await GetSectionRecordByLane(gateId, laneId, sectionId);
      const groupByClassWithLaneName = (data) => {
        return data.reduce((acc, record) => {
          const className = `Class ${record.vehicleClassCode}`;

          if (!acc[className]) {
            acc[className] = {
              className,
              totalCount: 0,
              freePassCount: 0,
              tollFareCount: 0,
              totalFareAmount: 0,
              tollLaneName: record.tollLaneName
            };
          }


          acc[className].totalCount += 1;


          if (record.isFreePass) {
            acc[className].freePassCount += 1;
          }


          if (record.tollFare > 0) {
            acc[className].tollFareCount += 1;
            acc[className].totalFareAmount += record.totalFare;
          }

          return acc;
        }, {});
      };

      const groupedData = groupByClassWithLaneName(tollRecords);
      const formattedDataArray = Object.values(groupedData);
      const sortedData = formattedDataArray.sort((a, b) => {
        const classA = parseInt(a.className.split(' ')[1], 10);
        const classB = parseInt(b.className.split(' ')[1], 10);
        return classA - classB; 
      });

      console.log(sortedData)
      setTollRecord(formattedDataArray);
    } catch (err) {
      console.error("Error fetching toll records:", err);
    } finally {
      setLoading(false);
    }
  };


  // const handleGet = async () => {

  //   setLoading(true);
  //   setTollRecord([]);
  //   try {
  //     if (sdate && edate) {
  //       let starttime = new Date(sdate.getTime() + (6 * 60 + 30) * 60000);
  //       let endtime = new Date(edate.getTime() + (6 * 60 + 30) * 60000);
  //       if (gate != "PORTAL") {
  //         let code = "";
  //         if (gate) {
  //           let gatecode = gates.find((g) => g.name == gate);
  //           code = gatecode.id.toString();
  //           console.log(code);
  //         }
  //         const tollrecords = await GetSectionRecordByDate(code, starttime, endtime, laneId, sectionId);
  //         if (tollrecords.length > 0) {
  //           const groupedRecords = tollrecords.reduce((acc, r) => {
  //             const key = r.vehicleClassCode;
  //             const subKey = r.sublaneName;
  //             const fareType = r.isQR === true ? "QR" : r.isFreePass === true ? "Free" : "Cash";

  //             if (!acc[key]) {
  //               acc[key] = {};
  //             }
  //             if (!acc[key][subKey]) {
  //               acc[key][subKey] = {};
  //             }
  //             if (!acc[key][subKey][fareType]) {
  //               acc[key][subKey][fareType] = {
  //                 Count: 0,
  //                 Amount: 0,
  //               };
  //             }

  //             acc[key][subKey][fareType].Count++;
  //             acc[key][subKey][fareType].Amount += r.totalFare;

  //             return acc;
  //           }, {});

  //           const groupedRecordsArray = Object.entries(groupedRecords)
  //             .map(([vehicleClassCode, sublanes]) =>
  //               Object.entries(sublanes)
  //                 .map(([sublaneName, fareTypes]) =>
  //                   Object.entries(fareTypes).map(([tollFareType, values]) => ({
  //                     VehicleClassCode: vehicleClassCode,
  //                     VehicleClassName: `Class (${vehicleClassCode})`,
  //                     SublaneName: sublaneName,
  //                     TollFareType: tollFareType,
  //                     Count: values.Count,
  //                     Amount: values.Amount,
  //                   }))
  //                 )
  //                 .flat()
  //             )
  //             .flat();
  //           groupedRecordsArray.sort((a, b) => parseInt(a.VehicleClassCode, 10) - parseInt(b.VehicleClassCode, 10));
  //           const totalCount = tollrecords.length;
  //           setRowCount(totalCount);
  //           let total = tollrecords.reduce((a, c) => a + c.totalFare, 0);
  //           setTotalAmount(total);
  //           setTollRecord(groupedRecordsArray);
  //         }
  //       }
  //     }
  //   } catch (err) {
  //     console.log(err);
  //   } finally {
  //     setLoading(false);
  //   }
  // };



  const handleExport = () => {
    TollRecordBySectionExcelExport(tollrecord, sdate, edate, laneId, sectionId, rowCount, totalAmount);
  };

  const handleSection = (e) => {
    const value = parseInt(e.target.value, 10);
    setSectionId(value);
  };

  const handleSelectGate = async (selectedGate) => {
    setGate(selectedGate);
    if (selectedGate) {
      try {

        const lanes = await GetLanesByGateCode(selectedGate);
        console.log('Lanes for selected gate:', lanes);

        if (lanes && lanes.length > 0) {
          setLane(lanes); // Only set the lanes related to the selected gate
        } else {
          console.log('No lanes found for the selected gate');
          setLane([]); // Update with empty array if no lanes found
        }
      } catch (error) {
        console.error('Error fetching lanes for gate:', error);
        setLane([]); // Handle error by resetting lanes to an empty array
      }
    }
  };

  return (
    <div className="relative flex flex-col h-full">
      <div className="w-full flex flex-row py-1 place-content-center">
        <span className="text-3xl font-semibold capitalize mb-2">Section Report</span>
      </div>
      <div className="w-full flex flex-wrap p-1 pl-4 pb-2 ml-14">
        <div className="flex flex-wrap">
          {import.meta.env.VITE_GATE_CODE === "PORTAL" ? (
            <div className="mt-2">
              <select
                id="gates"
                className=" p-2 w-40 h-10 select select-primary select-sm rounded-lg border border-slate-300 bg-transparent  hover:border-slate-400 focus:z-10 focus:border-primary dark:border-navy-450 dark:hover:border-navy-400 dark:focus:border-accent text-left"
                onChange={(e) => handleSelectGate(e.target.value)}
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
          <div className="flex flex-nowrap mx-2 mt-2 ">
            <select
              id="lane"
              className=" p-2 w-40 h-10 select select-primary select-sm rounded-lg border border-slate-300 bg-transparent  hover:border-slate-400 focus:z-10 focus:border-primary dark:border-navy-450 dark:hover:border-navy-400 dark:focus:border-accent text-left"
              onChange={(e) => setLaneId(e.target.value)}
            >
              <option value="">Select Lane</option>
              {
                lane?.map((lane) => (
                  <option value={lane?.Name} key={lane.Id}>
                    {lane?.Name}
                  </option>
                ))}
            </select>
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
            <button onClick={handleGet} disabled={loading} className="p-2 h-10 w-20 btn btn-primary btn-sm">
              Get <span className="loading loading-spinner text-info" style={{ display: loading ? "flex" : "none" }}></span>
            </button>
          </div>
          <div className="flex flex-nowrap mt-2">
            <button onClick={handleExport} className="p-2 h-10 w-20 btn btn-primary btn-sm">
              Export
            </button>
          </div>
        </div>
        <div className="flex flex-nowrap mx-2 mt-2">
          <span className="pt-0 px-2 text-lg font-semibold w-38">Count: {rowCount}</span>
          <span className="pt-0 px-2 text-lg font-semibold w-58">Total Fare: {numberWithCommas(totalAmount)} K</span>
        </div>
      </div>
      <div className="p-2 w-full h-[calc(100vh-200px)]">
        <AgGridReact
          className={displayMode == "dark" ? "ag-theme-alpine-auto-dark" : "ag-theme-alpine"}
          animateRows="true"
          modules={modules}
          columnDefs={columnDefs}
          defaultColDef={defaultColDef}
          rowSelection="single"
          suppressRowClickSelection="true"
          rowData={tollrecord}
          enableCellTextSelection={true}
          onGridReady={onGridReady}
        ></AgGridReact>
      </div>
      <LoadingIndicator loading={loading} color="#000099" />
    </div>
  );
};
export default SectionDetailPage;
