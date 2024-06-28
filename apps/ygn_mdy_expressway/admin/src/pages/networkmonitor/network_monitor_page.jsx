/* eslint-disable react-hooks/exhaustive-deps */
import React, { useCallback, useEffect, useMemo, useState } from "react";
import { useNavigate } from "react-router-dom";
import { AgGridReact } from "@ag-grid-community/react";
import { ClientSideRowModelModule } from "@ag-grid-community/client-side-row-model";
import "@ag-grid-community/styles/ag-grid.css";
import "@ag-grid-community/styles/ag-theme-alpine.css";
import { useAuth } from "../../auth/auth_provider";
import paths from "../../routes/paths";
import { dateFormatter, dateOnlyFormatter } from "../../helpers/ag_grid_helpers";
import { DeleteUser, GetDevices, GetUsers } from "../../data";
import { AddUserIcon, BarrierIcon, CameraIcon, DeleteUserIcon, EditUserIcon, PCIcon } from "../../assets/icons/svg_icons";
import DeleteConfirmationBox from "../../components/delete_confirmation_box";
import LoadingIndicator from "../../components/loading_indicator";
import withUser from "../../hocs/with_user";

const NetworkMonitorPage = (props) => {
  let auth = useAuth();
  const [devices, setDevices] = useState([]);
  const [deleteId, setDeleteId] = useState();
  const [gridApi, setGridApi] = useState(null);
  const [gridColumnApi, setGridColumnApi] = useState(null);
  const [rowCount, setRowCount] = useState(0);
  let [loading, setLoading] = useState(true);
  const navigate = useNavigate();

  const fetchData = useCallback(async () => {
    const data = await GetDevices();
    setDevices(data);
  }, []);

  useEffect(() => {
    fetchData().catch(console.error);
    const intervalId = setInterval(fetchData, 10000); // Fetch data every 10 seconds

    return () => clearInterval(intervalId); // Clear interval on component unmount
  }, [fetchData]);

  const handleCreate = () => {
    console.log("create");
    navigate(paths.user_create);
  };

  const handleEdit = (id) => {
    console.log("edit", id);
    navigate(paths.getUserEdit(id));
  };

  const handleDelete = async (id, name) => {
    console.log("delete", id, name);
    if (name === "admin" || name === auth.user.name) {
      return;
    }
    setDeleteId(id);
  };

  const handleDeleteConfirmPopupClose = async (confirm) => {
    console.log(confirm);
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

  const handleTextChange = (e) => {
    console.log(e.target.value);
    //gridApi.setQuickFilter(e.target.value);
    gridApi.updateGridOptions({ quickFilterText: e.target.value });
    const rowCount = gridApi.getModel().getRowCount();
    setRowCount(rowCount);
  };

  const rowActionsRenderer = (props) => {
    console.log("Row render", props.data);
    return (
      <div className="flex flex-row">
        <div className="grid-btn-primary my-1 cursor-default" onClick={() => handleEdit(props.value)}>
          <EditUserIcon className="w-8 h-8" />
        </div>
        <label htmlFor="delete-confirm" className="grid-btn-important mx-2 my-1 modal-button" onClick={() => handleDelete(props.value, props.data.name)}>
          <DeleteUserIcon className="w-8 h-8" disabled={true} />
        </label>
      </div>
    );
  };

  const statusCellRenderer = (params) => {
    const status = params.value;
    const color = status === "Alive" ? "green" : "red";
    return (
      <span style={{ display: "flex", alignItems: "center" }}>
        <span style={{ height: "10px", width: "10px", backgroundColor: color, borderRadius: "50%", display: "inline-block", marginRight: "5px" }}></span>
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

  return (
    <div className="relative flex flex-col h-full">
      <div className="w-full flex flex-row px-6 py-0 lg:hidden place-content-center">
        <span className="text-3xl font-semibold capitalize ">Network Monitor</span>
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
        <DeleteConfirmationBox id="delete-confirm" onClose={handleDeleteConfirmPopupClose} />
      </div>
      {/* <LoadingIndicator loading={loading} color="#000099" /> */}
    </div>
  );
};

export default withUser(NetworkMonitorPage);
