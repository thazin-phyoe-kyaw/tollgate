/* eslint-disable react-hooks/exhaustive-deps */
import React, { useEffect, useMemo, useState } from "react";
import { useNavigate } from "react-router-dom";
import { ClientSideRowModelModule } from "@ag-grid-community/client-side-row-model";
import { AgGridReact } from "ag-grid-react";
import "ag-grid-community/styles//ag-grid.css";
import "ag-grid-community/styles//ag-theme-alpine.css";
import { useAuth } from "../../auth/auth_provider";
import paths from "../../routes/paths";
import { dateFormatter, dateOnlyFormatter, thousandsSeparator } from "../../helpers/ag_grid_helpers";
import { deleteUser, getUsers } from "../../couchdb/user";
import DatePicker from "react-datepicker";
import DeleteConfirmationBox from "../../components/delete_confirmation_box";
import LoadingIndicator from "../../components/loading_indicator";
import { GetTollRecordByDate, GetTollRecords } from "../../couchdb/report";
import { getLanes } from "../../couchdb/lane";
import { TollRecordBySummaryExcelExport } from "../../helpers/excel_helper";

const SummaryReportPage = (props) => {
  const [users, setUsers] = useState([]);
  const [sdate, setsDate] = useState();
  const [edate, seteDate] = useState();
  const [tollrecord, setTollRecord] = useState([]);
  const [gridApi, setGridApi] = useState(null);
  const [laneId, setLaneId] = useState();
  const [userId, setUserId] = useState();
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
      { headerName: "Date", field: "date", width: 150, valueFormatter: dateOnlyFormatter },
      { headerName: "Fee Collected Count", field: "count", width: 150, type: "rightAligned" },
      { headerName: "Free Count", field: "freecount", width: 150, type: "rightAligned" },
      { headerName: "Total  Amount ", field: "amount", width: 200, valueFormatter: thousandsSeparator, type: "rightAligned" },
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
    setLoading(true);
    try {
      if (sdate && edate) {
        let starttime = new Date(sdate.getTime() + (6 * 60 + 30) * 60000);
        let endtime = new Date(edate.getTime() + (6 * 60 + 30) * 60000);
        const tollrecords = await GetTollRecordByDate(starttime, endtime);
        if (tollrecords.length > 0) {
          let i = 0;
          const reducer = (map, d) => {
            let day = new Date(d.createdAt).getDate();

            if (map[day]) {
              let a = map[day];
              a.date = d.createdAt;
              a.day = day;
              a.count += d.totalFare > 0 ? 1 : 0;
              a.freecount += d.totalFare === 0 ? 1 : 0;
              a.amount += d.totalFare ? d.totalFare : 0;
              // a[i] = d;
              i++;
            } else {
              map[day] = {
                date: d.createdAt,
                day: day,
                count: d.totalFare > 0 ? 1 : 0,
                freecount: d.totalFare === 0 ? 1 : 0,
                amount: d.totalFare ? d.totalFare : 0,
                // 9000001: d,
              };
            }
            return map;
          };

          const obj = tollrecords.reduce(reducer, []);
          const result = Object.values(obj);

          let countsum = 0;
          let amountsum = 0;
          let freecountsum = 0;
          for (var j = 0; j < result.length; j++) {
            countsum += result[j].count;
            freecountsum += result[j].freecount;
            if (result[j].amount) amountsum += result[j].amount;
          }
          setTotalAmount(amountsum.toLocaleString());
          setRowCount(countsum + freecountsum);
          result.push({
            operator: "Total",
            count: countsum,
            freecount: freecountsum,
            amount: amountsum,
          });

          console.log(obj);
          console.log(result);
          setTollRecord(result);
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
    TollRecordBySummaryExcelExport(tollrecord, sdate, edate, vehicleid, rowCount, totalAmount);
  };

  return (
    <div className="relative flex flex-col h-full">
      <div className="w-full flex flex-row py-1 place-content-center">
        <span className="text-3xl font-semibold capitalize mb-2">Daily Summary Report</span>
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
            <select id="room_type" className="select select-primary select-sm" onChange={(e) => setLaneId(e.target.value)}>
              <option value="">Select Lane</option>
              {lane &&
                lane.map((l) => (
                  <option key="" value={l._id}>
                    {l.Name}
                  </option>
                ))}
            </select>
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

export default SummaryReportPage;
