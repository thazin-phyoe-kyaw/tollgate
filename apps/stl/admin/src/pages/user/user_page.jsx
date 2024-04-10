/* eslint-disable react-hooks/exhaustive-deps */
import React, { useEffect, useMemo, useState } from "react";
import { useNavigate } from "react-router-dom";
import { AgGridReact } from "@ag-grid-community/react";
import { ClientSideRowModelModule } from "@ag-grid-community/client-side-row-model";
import "@ag-grid-community/styles/ag-grid.css";
import "@ag-grid-community/styles/ag-theme-alpine.css";
import { useAuth } from "../../auth/auth_provider";
import paths from "../../routes/paths";
import { dateFormatter, dateOnlyFormatter } from "../../helpers/ag_grid_helpers";
import { DeleteUser, GetUsers } from "../../data/user";
import { AddUserIcon, DeleteUserIcon, EditUserIcon } from "../../assets/icons/svg_icons";
import DeleteConfirmationBox from "../../components/delete_confirmation_box";
import LoadingIndicator from "../../components/loading_indicator";
import { get_toll_fare } from "../../data/graphql/tollfare";
import { useLazyQuery } from "@apollo/client";
import { get_opertaors_by_gate } from "../../data/graphql/lane_operator";
import withUser from "../../hocs/with_user";

const OperatorPage = (props) => {
  let auth = useAuth();
  console.log(auth);
  console.log(auth.gate.Id);
  const [loadOperator, { loading: operatorLoading, data: allOperatorFare, refetch }] = useLazyQuery(get_opertaors_by_gate, {
    variables: {
      where: {
        TollgateId: {
          equals: auth?.gate?.Id,
        },
      },
    },
  });
  const [operators, setOperators] = useState([]);
  const [deleteId, setDeleteId] = useState();
  const [gridApi, setGridApi] = useState(null);
  const [gridColumnApi, setGridColumnApi] = useState(null);
  const [rowCount, setRowCount] = useState(0);
  let [loading, setLoading] = useState(true);
  const navigate = useNavigate();

  //console.log(auth.user);

  useEffect(() => {
    loadOperator();
  }, []);

  useEffect(() => {
    if (!operatorLoading && allOperatorFare) {
      let record = allOperatorFare.findManyLaneOperators;
      console.log(record);
      setOperators(record);
      setRowCount(record.length);
      setLoading(false);
    }
  }, [operatorLoading]);

  const handleCreate = () => {
    console.log("create");
    //navigate(paths.user_create);
  };

  const handleEdit = (id) => {
    console.log("edit", id);
    navigate(paths.getUserEdit(id));
  };

  const handleUserDelete = async (id, name) => {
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
        const user = users.find((u) => u.id === deleteId);
        if (user) {
          await DeleteUser(user);
          await loadUsers();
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
        <label htmlFor="delete-confirm" className="grid-btn-important mx-2 my-1 modal-button" onClick={() => handleUserDelete(props.value, props.data.name)}>
          <DeleteUserIcon className="w-8 h-8" disabled={true} />
        </label>
      </div>
    );
  };

  const modules = useMemo(() => [ClientSideRowModelModule], []);

  const placeNamesFormatter = (params) => {
    if (params && params.value && params.value.length > 0) {
      return params.value.map((p) => p.name).join(", ");
    }
    return "-";
  };
  const columnDefs = useMemo(
    () => [
      { headerName: "No", cellRenderer: (params) => params.node.rowIndex + 1, width: 70 },
      { headerName: "Name", field: "Name" },
      { headerName: "Tollgate", field: "Tollgates.Name", width: 180 },
      { headerName: "OperatorCode", field: "OperatorCode", width: 180 },
      { headerName: "OperatorType", field: "OperatorType", width: 180 },
      { headerName: "DOB", field: "DOB", valueFormatter: dateOnlyFormatter, width: 150 },
      { headerName: "JoinDate", field: "JoinDate", valueFormatter: dateOnlyFormatter },

      // { headerName: "Actions", width: 150, autoHeight: true, field: "_id", cellRenderer: rowActionsRenderer },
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
        <span className="text-3xl font-semibold capitalize ">Toll Fare</span>
      </div>
      <div className="w-full grid lg:grid-cols-3 md:grid-cols-2  grid-cols-1 justify-between">
        <div className="flex flex-row">
          <div className="btn btn-circle my-2" onClick={handleCreate}>
            <AddUserIcon className="w-8 h-8" />
          </div>
          <div className="w-full flex flex-row py-2">
            <span className="pt-2 px-2 md:text-lg label">Filter</span>
            <input className="input input-primary lg:w-40  xl:w-60" type="text" onChange={handleTextChange} />
          </div>
        </div>
        <div className=" py-2 hidden lg:flex place-content-center">
          <span className="px-2 text-3xl font-semibold capitalize ">Toll Fare</span>
        </div>
        <div className="w-full flex flex-row py-1 lg:place-content-center place-content-end">
          <span className="pt-2 pr-2 text-lg">Count :</span>
          <span className="pt-2 pr-2 text-lg font-semibold">{rowCount}</span>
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
          rowData={operators}
          enableCellTextSelection={true}
          onGridReady={onGridReady}
        ></AgGridReact>
        <DeleteConfirmationBox id="delete-confirm" onClose={handleDeleteConfirmPopupClose} />
      </div>
      <LoadingIndicator loading={loading} color="#000099" />
    </div>
  );
};

export default withUser(OperatorPage);
