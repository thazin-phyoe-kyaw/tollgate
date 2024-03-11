import React from "react";
import { Route } from "react-router-dom";
import paths from "../../paths";
import ProtectedPage from "../../protected_page";
import Layout from "../layout";
import FreePassPage from "../../../pages/free_pass/free_pass_page";
import UpsertFreePassPage from "../../../pages/free_pass/upsert_free_pass_page";

const Routes = (
  <Route path={paths.free_pass} element={<Layout />}>
    <Route index element={<ProtectedPage page={FreePassPage} />} />
    <Route path={paths.free_pass_create} element={<UpsertFreePassPage />} />
    <Route path={paths.free_pass_edit} element={<UpsertFreePassPage />} />
  </Route>
);

export default Routes;
