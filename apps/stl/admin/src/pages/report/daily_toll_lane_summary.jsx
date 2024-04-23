import React, { useEffect, useMemo, useState } from "react";
import { ClientSideRowModelModule } from "@ag-grid-community/client-side-row-model";
import { AgGridReact } from "@ag-grid-community/react";
import "@ag-grid-community/styles/ag-grid.css";
import "@ag-grid-community/styles/ag-theme-alpine.css";
import { useAuth } from "../../auth/auth_provider";
import LoadingIndicator from "../../components/loading_indicator";
import { useLazyQuery, useQuery } from "@apollo/client";
import DatePicker from "react-datepicker";
import "react-datepicker/dist/react-datepicker.css";
import { get_sublanes } from "../../data/graphql/sublane";

import { get_daily_toll_lane_summary_report } from "../../data/graphql/tolllanesummary";

const DailyTollLaneSummary = (props) => {
  let auth = useAuth();
  console.log(auth?.gate?.Id)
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
          equals: auth?.gate?.Id,
        },
      },
    },
  });
  console.log(sublanes)
  const [subLaneId, setSubLaneId] = useState();
  const [sublane, setSubLane] = useState([]);
  const [shiftId, setShiftId] = useState(4);
  const [tollrecords, SetTollRecords] = useState([]);
  const [getTollRecord, { called, recordLoading, data: entityData }] = useLazyQuery(get_daily_toll_lane_summary_report)
  const [gridApi, setGridApi] = useState(null);
  const [gridColumnApi, setGridColumnApi] = useState(null);
  let [loading, setLoading] = useState(false);
  const [sdate, setsDate] = useState();
const columnDefs = [
    { headerName: 'Shift', field: 'Name' },
    // { headerName: 'Lane', field: 'Lane' },
    { headerName: 'Count', field: 'Count' },
    { headerName: 'Amount', field: 'Fare' },
    { headerName: 'FreePass Count', field: 'FreePassCount' },
    { headerName: 'Operator Name', field: 'operatorName' },
    
  ];
  console.log(tollrecords)
  const shiftNames = tollrecords ? Object.keys(tollrecords) : [];
  const names = shiftNames.shift()
  console.log(shiftNames)
  const generateRowData = (tollrecords) => {
    let rowData = [];
    let shiftCounts = {};
    shiftNames?.forEach((shiftName) => {
      console.log(shiftName)
      tollrecords[shiftName].toll_record?.sort((a, b) => {
        return a.Name.localeCompare(b.Name, undefined, { numeric: true });
      }).forEach((record) => {
        if (!shiftCounts[shiftName]) {
          shiftCounts[shiftName] = 1;
        }
        
        rowData.push({
          Shift: shiftCounts[shiftName] === 1 ? shiftName : "",
          Lane: record.Name,
          Count: record.Count,
          Amount: record.Fare,
          FreePassCount: record.FreePassCount,
          OperatorName: record.operatorName,
        });
  
        shiftCounts[shiftName]++;
      });
      rowData.push({});
    });
  
    return rowData;
  };

  const shiftData = shiftNames.reduce((acc, shiftName) => {
    console.log(shiftName)
    const tollRecords = tollrecords[shiftName].toll_record;
    console.log(tollRecords)
    tollRecords?.forEach((record) => {
      const { Name,Count,Fare,FreePassCount,operatorName } = record;
      acc[shiftName] = {
      Name,
      Count,Fare,FreePassCount,operatorName
      };
    });
    
    return acc;
  }, []);
  console.log(shiftData)
  const rowData = generateRowData(tollrecords);

  useEffect(() => {
    setLoading(gqlsubLaneLoading);
    if (!gqlsubLaneLoading && sublanes) {
      setSubLane(sublanes.findManySubLanes);
    }
  }, [gqlsubLaneLoading]);

  const handleGet = () => {
    if (sdate) {
      try {
        setLoading(true);
        let date = new Date(sdate);
        date.setHours(date.getHours() + 6);
        date.setMinutes(date.getMinutes() + 30);
        let datetime = new Date(date);
    
        getTollRecord({
          variables: {
            date: datetime,
            sublaneId: parseInt(subLaneId),
            gateId: auth?.gate?.Id,
          },
        }).then((res) => {
          let tmp = res?.data?.getDailyTollgateWithLaneSummary
          SetTollRecords(tmp);

        });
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
  const onGridReady = (params) => {
    setGridApi(params.api);
    setGridColumnApi(params.columnApi);
  };

  return (
    <div className="relative flex flex-col h-full">
      <div className="w-full flex flex-row px-6 py-0">
        <span className="text-3xl font-semibold capitalize ">Daily Lane Report </span>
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
            />
          </div>
          <div className="flex flex-nowrap mx-2 mt-2">
            <select
              id="sublane"
              className=" p-2 w-40 h-10 select select-primary select-sm rounded-lg border border-slate-300 bg-transparent  hover:border-slate-400 focus:z-10 focus:border-primary dark:border-navy-450 dark:hover:border-navy-400 dark:focus:border-accent text-left"
              onChange={(e) => setSubLaneId(parseInt(e.target.value))}
            >
              <option value="">Select SubLane</option>
              {sublane && sublane.map((r) => <option value={r.Id} key={r.Id}>{r.Name}</option>)}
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
          rowData={shiftData}
          enableCellTextSelection={true}
          onGridReady={onGridReady}
        ></AgGridReact>
      </div>
    
      <LoadingIndicator loading={loading} color="black" /> 
    </div>
  );
};

export default DailyTollLaneSummary;
