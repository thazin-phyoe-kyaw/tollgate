/* eslint-disable react-hooks/exhaustive-deps */
import React, { useEffect, useMemo, useState } from "react";
import { useNavigate } from "react-router-dom";
import { ClientSideRowModelModule } from "@ag-grid-community/client-side-row-model";
import { AgGridReact } from "ag-grid-react";
import "ag-grid-community/styles//ag-grid.css";
import "ag-grid-community/styles//ag-theme-alpine.css";
import { useAuth } from "../../auth/auth_provider";
import paths from "../../routes/paths";
import { dateFormatter, thousandsSeparator } from "../../helpers/ag_grid_helpers";
import { deleteUser, getUsers } from "../../couchdb/user";
import DatePicker from "react-datepicker";
import DeleteConfirmationBox from "../../components/delete_confirmation_box";
import LoadingIndicator from "../../components/loading_indicator";
import { GetTollRecordByDate, GetTollRecords } from "../../couchdb/report";
import { getLanes } from "../../couchdb/lane";
import { TollRecordDetailExcelExport } from "../../helpers/excel_helper";
import LinkCellRenderer from "../../components/ag_grid/link_cell_renderer";

const DetailReportPage = (props) => {
  const [users, setUsers] = useState([]);
  const [sdate, setsDate] = useState();
  const [edate, seteDate] = useState();
  const [tollrecord, setTollRecord] = useState([]);
  const [gridApi, setGridApi] = useState(null);
  const [laneId, setLaneId] = useState();
  const [userId, setUserId] = useState();
  const [vehicleType, setVehicleTypeId] = useState();
  const [lane, setLane] = useState([]);
  const [vehicleid, setVehicleId] = useState();

  const [gridColumnApi, setGridColumnApi] = useState(null);
  const [rowCount, setRowCount] = useState(0);
  const [totalAmount, setTotalAmount] = useState(0);
  let [loading, setLoading] = useState(false);
  const navigate = useNavigate();
  let auth = useAuth();
  //console.log(auth.user);

  const loadLane = async () => {
    const allLanes = await getLanes();
    console.log(allLanes);
    setLane(allLanes);
  };

  const loadUser = async () => {
    const allusers = await getUsers();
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
  }, []);

  const modules = useMemo(() => [ClientSideRowModelModule], []);

  const placeNamesFormatter = (params) => {
    if (params && params.value && params.value.length > 0) {
      return params.value.map((p) => p.name).join(", ");
    }
    return "-";
  };

  const columnDefs = useMemo(
    () => [
      { field: "vehicleId", width: 150, cellRenderer: LinkCellRenderer },
      { field: "vehicleClass", width: 150 },
      { headerName: "Total Amount", field: "totalFare", width: 200, valueFormatter: thousandsSeparator },
      { headerName: "Toll Lane", field: "tollLaneName" },
      { headerName: "Cashier", field: "cashier" },
      { headerName: "Create Time", field: "createdAt", width: 180, valueFormatter: dateFormatter },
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

  const handleGet = async () => {
    setTollRecord([]);
    setRowCount(0);
    setTotalAmount(0);
    setLoading(true);
    let starttime = new Date(sdate.getTime() + (6 * 60 + 30) * 60000);
    let endtime = new Date(edate.getTime() + (6 * 60 + 30) * 60000);
    try {
      if (starttime && endtime) {
        const tollrecords = await GetTollRecordByDate(starttime, endtime, laneId, userId, vehicleid, vehicleType);
        //const tollrecords = await GetTollRecords();
        console.log(tollrecords);
        if (tollrecords.length > 0) {
          console.log(tollrecords);
          setTollRecord(tollrecords);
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

  const handleVehicleId = (e) => {
    let vId = e.target.value.toUpperCase();
    setVehicleId(vId);
  };

  const handleExport = () => {
    if (tollrecord) {
      TollRecordDetailExcelExport(tollrecord, sdate, edate, vehicleid, rowCount, totalAmount);
    }
  };

  return (
    <div className="relative flex flex-col h-full">
      <div className="w-full flex flex-row py-1 place-content-center">
        <span className="text-3xl font-semibold capitalize mb-2">Details Report</span>
      </div>
      <div className="w-full flex flex-wrap p-1 pb-2">
        <div className="flex flex-wrap">
          <div className="flex flex-nowrap mx-2 mt-2">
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
              className="input input-primary input-sm px-2 w-36"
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
              className="input input-primary input-sm w-36"
            />
          </div>
          <div className="flex flex-nowrap mx-2 mt-2">
            <select id="room_type" className="select select-primary select-sm" onChange={(e) => setVehicleTypeId(e.target.value)}>
              <option value="">Select Vehicle Type</option>
              {TollType &&
                TollType.map((l) => (
                  <option key="" value={l.value}>
                    {l.label}
                  </option>
                ))}
            </select>
          </div>
          <div className="flex flex-nowrap mx-2 mt-2">
            <select id="room_type" className="select select-primary select-sm" onChange={(e) => setLaneId(e.target.value)}>
              <option value="">Select Lane</option>
              {lane &&
                lane.map((l) => (
                  <option key="" value={l.Name}>
                    {l.Name}
                  </option>
                ))}
            </select>
          </div>
          <div className="flex flex-nowrap mx-2 mt-2">
            <select id="room_type" className="select select-primary select-sm" onChange={(e) => setUserId(e.target.value)}>
              <option value="">Select User</option>
              {users &&
                users.map((l) => (
                  <option key="" value={l.name}>
                    {l.name}
                  </option>
                ))}
            </select>
          </div>
          <div className="flex flex-nowrap mx-2 mt-2">
            <input className="input input-primary input-sm w-24" type="text" placeholder="Vehicle Id" onChange={handleVehicleId} />
          </div>
          <div className="flex flex-nowrap mx-2 mt-2">
            <button onClick={handleGet} className="p-2 w-20 btn btn-primary btn-sm">
              Get
            </button>
          </div>
          <div className="flex flex-nowrap mt-2">
            <button onClick={handleExport} className="p-2 w-20 btn btn-accent btn-sm">
              Export
            </button>
          </div>
        </div>
        <div className="flex flex-nowrap mx-2 mt-2">
          <span className="pt-0 px-2 text-lg font-semibold w-38">Count: {rowCount}</span>
          <span className="pt-0 px-2 text-lg font-semibold w-58">Total Cash Amount: {totalAmount}</span>
        </div>
      </div>
      <div className="p-2 w-full h-[calc(100vh-200px)]">
        <AgGridReact
          className="ag-theme-alpine"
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
const TollType = [
  { label: "Fee Collected", value: 0 },
  { label: "Free Pass", value: 1 },
];

export default DetailReportPage;


export const GetTollRecordByDate = async (sdate, edate, lane, cashier, vehicleId, vehicleType) => {
    let arr = [];
    if (sdate && edate) {
      arr.push(
        {createdAt: { $gte: sdate } }, 
        {createdAt: { $lte: edate } });
    }
    if (lane) {
      arr.push({ tollLaneName: { $eq: lane } });
    }
    if (cashier) {
      arr.push({ cashier: { $eq: cashier } });
    }
    if (vehicleId) {
      arr.push({ vehicleId: { $eq: vehicleId } });
    }
    if (vehicleType == 1) {
      arr.push({ totalFare: { $eq: 0 } });
    }
    if (vehicleType == 0) {
      arr.push({ totalFare: { $ne: 0 } });
    }
  
    const docs = await getDocsBySelector("toll_records", {
      selector: {
        $and: arr,
      },
      limit: 1000000,
    });
    if (docs.length === 0) {
      return null;
    }
    return docs;
  };