/* eslint-disable react-hooks/exhaustive-deps */
import React, { useCallback, useEffect, useMemo, useState } from "react";
import { useNavigate } from "react-router-dom";
import { AgGridReact } from "@ag-grid-community/react";
import { ClientSideRowModelModule } from "@ag-grid-community/client-side-row-model";
import "@ag-grid-community/styles/ag-grid.css";
import "@ag-grid-community/styles/ag-theme-alpine.css";
import { useAuth } from "../../auth/auth_provider";
import {
  dateFormatter,
  dateOnlyFormatter,
} from "../../helpers/ag_grid_helpers";
import { DeleteUser, GetDevices, GetDevicesByGateName } from "../../data";
import {
  PCIcon,
  CameraIcon,
  BarrierIcon,
} from "../../assets/icons/svg_icons";
import DeleteConfirmationBox from "../../components/delete_confirmation_box";
import withUser from "../../hocs/with_user";

const NetworkMonitorPage = (props) => {
  let auth = useAuth();
  const [devices, setDevices] = useState([]);
  const [deleteId, setDeleteId] = useState();
  const [gridApi, setGridApi] = useState(null);
  const [gridColumnApi, setGridColumnApi] = useState(null);
  const [rowCount, setRowCount] = useState(0);
  const [loading, setLoading] = useState(true);
  const [gate, setGate] = useState("");
  const gateFromEnv = import.meta.env.VITE_GATE_CODE;
  const navigate = useNavigate();
  const gates = [
    { name: "3Jun", id: 1 },
    { name: "PHYU", id: 2 },
    { name: "CJun", id: 3 },
    { name: "MTL", id: 4 },
    { name: "SKI", id: 5 },
    { name: "TGT", id: 6 },
  ];
  const fetchData = useCallback(async () => {
    try {
      let data;
      if (gateFromEnv === "PORTAL" && gate) {
        data = await GetDevicesByGateName(gate); 
      } else if (gateFromEnv !== "PORTAL") {
        data = await GetDevices();
      }
      setDevices(data || []);
    } catch (error) {
      console.error("Error fetching data", error);
    }
  }, [gate, gateFromEnv]);

  useEffect(() => {
    fetchData().catch(console.error);
    const intervalId = setInterval(() => {
      fetchData().catch(console.error);
    }, 10000);
    return () => clearInterval(intervalId);
  }, [fetchData]);



  const handleDeleteConfirmPopupClose = async (confirm) => {
    try {
      if (confirm) {
        const user = devices?.find((u) => u?._id === deleteId);
        if (user) {
          await DeleteUser(user);
          fetchData().catch(console.error);
        }
      }
    } catch (err) {
      console.log(err);
    } finally {
      setDeleteId(null);
    }
  };

  const statusCellRenderer = (params) => {
    const status = params.value;
    const color = status === "Alive" ? "green" : "red";
    return (
      <span style={{ display: "flex", alignItems: "center" }}>
        <span
          style={{
            height: "10px",
            width: "10px",
            backgroundColor: color,
            borderRadius: "50%",
            display: "inline-block",
            marginRight: "5px",
          }}
        ></span>
        {status}
      </span>
    );
  };

  const nameCellRenderer = (params) => {
    const { name, type } = params.data;
    return (
      <span style={{ display: "flex", alignItems: "center" }}>
        {type === "PC" && <PCIcon className="w-6 h-6" />}
        {type === "Anpr" && <CameraIcon className="w-6 h-6" />}
        {type === "Barrier" && <BarrierIcon className="w-6 h-6" />}
        {name}
      </span>
    );
  };
  const getServerIP = () => {
    switch (gateFromEnv) {
      case "1":
        return "192.168.8.150";
      case "2":
        return "192.168.0.200";
      case "3":
        return "192.168.100.200";
      case "4":
        return "192.168.1.160";
      case "5":
        return "192.168.1.160";
      case "6":
        return "192.168.1.160";
      default:
        return "Invalid gate"; 
    }
  };
  
  const modules = useMemo(() => [ClientSideRowModelModule], []);

  const columnDefs = useMemo(
    () => [
      {
        headerName: "No",
        cellRenderer: (params) => params.node.rowIndex + 1,
        width: 70,
      },
      { headerName: "Lane", field: "tollLaneName" },
      {
        headerName: "Name",
        field: "name",
        cellRenderer: nameCellRenderer,
      },
      {
        headerName: "Status",
        field: "status",
        cellRenderer: statusCellRenderer,
      },
      {
        headerName: "StatusStartTime",
        field: "statusStartTime",
        valueFormatter: dateFormatter,
        width: 150,
      },
      {
        headerName: "lastChecked",
        field: "lastChecked",
        valueFormatter: dateFormatter,
        width: 150,
      },
      {
        headerName: "Server Ip",
        field: "",
        valueFormatter: getServerIP,
        width: 150,
      },
      {
        headerName: "Lane Ip",
        field: "ip",
        width: 150,
      },
    ],
    []
  );
  console.log(devices)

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
      <div className="w-full flex flex-row px-6 py-0 lg:hidden place-content-center">
        <span className="text-3xl font-semibold capitalize ">
          Network Monitor
        </span>
      </div>
      <div>
        {gateFromEnv === "PORTAL" ? (
          <>
            <div>
              <select
                id="gates"
                className="p-2 my-2 w-40 h-10 select select-primary select-sm rounded-lg border border-slate-300 bg-transparent hover:border-slate-400 focus:z-10 focus:border-primary dark:border-navy-450 dark:hover:border-navy-400 dark:focus:border-accent text-left"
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
        
          </>
        ) : null}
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
          rowData={devices}
          enableCellTextSelection={true}
          onGridReady={onGridReady}
        ></AgGridReact>
        <DeleteConfirmationBox
          id="delete-confirm"
          onClose={handleDeleteConfirmPopupClose}
        />
      </div>
    </div>
  );
};

export default withUser(NetworkMonitorPage);
