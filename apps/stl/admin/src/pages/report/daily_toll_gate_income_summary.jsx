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
import { get_vehicle_classes } from "../../data/graphql/vehicleclass";
import { get_toll_gate_income } from "../../data/graphql/dailytollgateincome";

const DailyTollgateIncome = (props) => {
  let auth = useAuth();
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

  const {
    loading: vehicleLoading,
    data: vehicleClasses,
    vehicleClassesrefetch,
  } = useQuery(get_vehicle_classes, {
    pollInterval: 0,
    fetchPolicy: "network-only",
  });

  const [subLaneId, setSubLaneId] = useState();
  const [sublane, setSubLane] = useState([]);
  const [shiftId, setShiftId] = useState(4);
  const [tollrecords, SetTollRecords] = useState([]);
  const [getTollRecord, { called, recordLoading, data: entityData }] =
    useLazyQuery(get_toll_gate_income);
  const [gridApi, setGridApi] = useState(null);
  const [gridColumnApi, setGridColumnApi] = useState(null);
  let [loading, setLoading] = useState(false);
  const [sdate, setsDate] = useState();
  let [classe, setClass] = useState([]);
  const classes = classe.map((item) => item.Name);
  const shiftNames = tollrecords ? Object.keys(tollrecords) : [];

  const names = shiftNames.shift();

  const shiftData = shiftNames.reduce((acc, shiftName) => {
    console.log(shiftName);
    const tollRecords = tollrecords[shiftName].toll_record;
    console.log(tollRecords);
    const count = tollrecords[shiftName].total;
    const classData = {};
    for (let i = 1; i <= 23; i++) {
      const className = `Class ${i}`;
      classData[className] = {
        UpCount: 0,
        DownCount: 0,
        UpWeight: 0,
        TotalWeight: 0,
        DownWeight: 0,
        AllCount: 0,
        UpTotal: count?.UpTotal,
        DownTotal: count?.DownTotal,
        UpTotalTollFare: count?.UpTotalTollFare,
        DownTotalTollFare: count?.DownTotalTollFare,
      };
    }
    tollRecords?.forEach((record) => {
      const {
        Name,
        UpCount,
        DownCount,
        UpWeight,
        DownWeight,
        AllCount,
        TotalWeight,
      } = record;
      classData[Name] = {
        UpCount,
        DownCount,
        TotalWeight,
        UpWeight,
        DownWeight,
        AllCount,
        UpTotal: count.UpTotal,
        DownTotal: count.DownTotal,
        TotalCount: count.TotalCount,
        UpTotalTollFare: count.UpTotalTollFare,
        DownTotalTollFare: count.DownTotalTollFare,
        TotalTollFare: count.TotalTollFare,
      };
    });
    acc[shiftName] = classData;
    return acc;
  }, {});
  const shifts = Object.keys(shiftData);
  const columnDefs = [
    { headerName: "", field: "shift", rowGroup: true },
    { headerName: "", field: "rowName", rowGroup: true },
    ...classes.flatMap((className) => [
      {
        headerName: className,
        cellClass: "grid-cell-centered",
        children: [
          {
            headerName: "စီးရေ",
            field: `${className}_count`,
            headerClass: "text-center",
          },
          { headerName: "တန်", field: `${className}_weight` },
        ],
      },
    ]),
    {
      headerName: "Total",
      field: "Total",
      valueGetter: (params) => {
        if (params.data.rowName === "အတက်") {
          return params.data.UpTotal;
        } else if (params.data.rowName === "အဆင်း") {
          return params.data.DownTotal;
        } else {
          return params.data.TotalCount;
        }
      },
    },
    {
      headerName: "Total Amount",
      field: "TotalAmount",
      valueGetter: (params) => {
        if (params.data.rowName === "အတက်") {
          return params.data.UpTotalTollFare;
        } else if (params.data.rowName === "အဆင်း") {
          return params.data.DownTotalTollFare;
        } else {
          return params.data.TotalTollFare;
        }
      },
    },
  ];
  const rowData = shifts.flatMap((shift) => {
    const shiftDataClasses = shiftData[shift] || {};

    return [
      
      {
        shift,
        rowName: "အတက်",
        ...classes.reduce(
          (acc, className) => ({
            ...acc,
            [`${className}_count`]: shiftDataClasses[className]?.UpCount || 0,
            [`${className}_weight`]: shiftDataClasses[className]?.UpWeight || 0,
          }),
          {}
        ),
        UpTotal: shiftDataClasses["Class 1"].UpTotal,
        UpTotalTollFare: shiftDataClasses["Class 1"].UpTotalTollFare,
      },
      {
        shift,
        rowName: "အဆင်း",
        ...classes.reduce(
          (acc, className) => ({
            ...acc,
            [`${className}_count`]: shiftDataClasses[className]?.DownCount || 0,
            [`${className}_weight`]:
              shiftDataClasses[className]?.DownWeight || 0,
          }),
          {}
        ),
        DownTotal: shiftDataClasses["Class 1"].DownTotal,
        DownTotalTollFare: shiftDataClasses["Class 1"].DownTotalTollFare,
      },
      {
        shift,
        rowName: "ပေါင်း",
        ...classes.reduce(
          (acc, className) => ({
            ...acc,
            [`${className}_count`]: shiftDataClasses[className]?.AllCount || 0,
            [`${className}_weight`]:
              shiftDataClasses[className]?.TotalWeight || 0,
          }),
          {}
        ),
        TotalCount: shiftDataClasses["Class 1"].TotalCount,
        TotalTollFare: shiftDataClasses["Class 1"].TotalTollFare,
      },
      {},
    ];
  });

  useEffect(() => {
    setLoading(gqlsubLaneLoading);
    if (!gqlsubLaneLoading && sublanes) {
      setSubLane(sublanes.findManySubLanes);
    }
  }, [gqlsubLaneLoading]);
  useEffect(() => {
    setLoading(vehicleLoading);
    if (!vehicleLoading && vehicleClasses) {
      setClass(vehicleClasses.findManyVehicleClasses);
    }
  }, [vehicleLoading]);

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
            sublaneId: subLaneId ? parseInt(subLaneId) : 1,
            gateId: auth?.gate?.Id,
          },
        }).then((res) => {
          let tmp = res?.data?.getDailyTollgateIncomeSummary;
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
        <span className="text-3xl font-semibold capitalize ">
          Daily Tollgate Income Report{" "}
        </span>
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
              autoComplete="off"
            />
          </div>
          <div className="flex flex-nowrap mx-2 mt-2">
            <select
              id="sublane"
              className=" p-2 w-40 h-10 select select-primary select-sm rounded-lg border border-slate-300 bg-transparent  hover:border-slate-400 focus:z-10 focus:border-primary dark:border-navy-450 dark:hover:border-navy-400 dark:focus:border-accent text-left"
              onChange={(e) => setSubLaneId(parseInt(e.target.value))}
            >
              <option value="">Select SubLane</option>
              {sublane &&
                sublane.map((r) => (
                  <option value={r.Id} key={r.Id}>
                    {r.Name}
                  </option>
                ))}
            </select>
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
          rowData={rowData}
          enableCellTextSelection={true}
          onGridReady={onGridReady}
        ></AgGridReact>
      </div>

      <LoadingIndicator loading={loading} color="black" />
    </div>
  );
};

export default DailyTollgateIncome;
