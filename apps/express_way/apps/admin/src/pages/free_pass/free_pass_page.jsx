/* eslint-disable react-hooks/exhaustive-deps */
import React, { useEffect, useMemo, useState } from "react";
import { useNavigate } from "react-router-dom";
import { ClientSideRowModelModule } from "@ag-grid-community/client-side-row-model";
import { AgGridReact } from "ag-grid-react";
import "ag-grid-community/styles//ag-grid.css";
import "ag-grid-community/styles//ag-theme-alpine.css";
import { useAuth } from "../../auth/auth_provider";
import paths from "../../routes/paths";
import { dateFormatter } from "../../helpers/ag_grid_helpers";
import { AddUserIcon, DeleteUserIcon, EditUserIcon, MoneyOffIcon } from "../../assets/icons/svg_icons";
import DeleteConfirmationBox from "../../components/delete_confirmation_box";
import LoadingIndicator from "../../components/loading_indicator";
import { deleteFreePass, getFreePasses } from "../../couchdb/free_pass";

const FreePassPage = (props) => {
  const [freepasses, setFreePasses] = useState([]);
  const [deleteId, setDeleteId] = useState();
  const [gridApi, setGridApi] = useState(null);
  const [gridColumnApi, setGridColumnApi] = useState(null);
  const [rowCount, setRowCount] = useState(0);
  let [loading, setLoading] = useState(true);
  const navigate = useNavigate();
  let auth = useAuth();
  //console.log(auth.user);

  const loadFreePasses = async () => {
    const allFreePasses = await getFreePasses();
    console.log(allFreePasses);
    setFreePasses(allFreePasses);
    setRowCount(allFreePasses.length);
  };

  useEffect(() => {
    const loadFreePassTemp = async () => loadFreePasses();
    loadFreePassTemp();
    setLoading(false);
  }, []);

  const handleCreate = () => {
    console.log("create");
    navigate(paths.free_pass_create);
  };

  const handleEdit = (id) => {
    console.log("edit", id);
    navigate(paths.getFreePassEdit(id));
  };

  const handleFreePassDelete = async (id) => {
    console.log("delete", id);
    setDeleteId(id);
  };

  const handleDeleteConfirmPopupClose = async (confirm) => {
    console.log(confirm);
    try {
      if (confirm) {
        const freepass = freepasses.find((u) => u.id === deleteId);
        if (freepass) {
          await deleteFreePass(freepass);
          await loadFreePasses();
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
    gridApi.setQuickFilter(e.target.value);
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
        <label
          htmlFor="delete-confirm"
          className="grid-btn-important mx-2 my-1 modal-button"
          onClick={() => handleFreePassDelete(props.value, props.data.name)}
        >
          <DeleteUserIcon className="w-8 h-8" disabled={true} />
        </label>
      </div>
    );
  };

  const modules = useMemo(() => [ClientSideRowModelModule], []);

  const columnDefs = useMemo(
    () => [
      { field: "Name" },
      { field: "Active", width: 150 },
      // { headerName: "Create Time", field: "CreatedAt", width: 180, valueFormatter: dateFormatter },
      { headerName: "Actions", width: 150, autoHeight: true, field: "_id", cellRenderer: rowActionsRenderer },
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
        <span className="text-3xl font-semibold capitalize ">Free Pass</span>
      </div>
      <div className="w-full grid lg:grid-cols-3 grid-cols-1 px-4 py-2 justify-between">
        <div className="flex flex-row">
          <div className="btn btn-circle my-2" onClick={handleCreate}>
            <MoneyOffIcon className="w-8 h-8" />
          </div>
          <div className="w-full flex flex-row px-6 py-2">
            <span className="pt-2 px-2 text-lg label">Filter</span>
            <input className="input input-primary" type="text" onChange={handleTextChange} />
          </div>
        </div>
        <div className="px-6 py-2 hidden lg:flex place-content-center">
          <span className="px-2 text-3xl font-semibold capitalize ">Free Pass</span>
        </div>
        <div className="w-full flex flex-row py-1 lg:place-content-center place-content-end">
          <span className="pt-2 pr-2 text-lg">Count :</span>
          <span className="pt-2 pr-2 text-lg font-semibold">{rowCount}</span>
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
          rowData={freepasses}
          enableCellTextSelection={true}
          onGridReady={onGridReady}
        ></AgGridReact>
        <DeleteConfirmationBox id="delete-confirm" onClose={handleDeleteConfirmPopupClose} />
      </div>
      <LoadingIndicator loading={loading} color="#000099" />
    </div>
  );
};

export default FreePassPage;
