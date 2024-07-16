import React from "react";
import { Route } from "react-router-dom";
import paths from "../../paths";
import ProtectedPage from "../../protected_page";

import Layout from "../layout";
import DataEntry from "../../../pages/dataentry/data_entry";

const DataEntryRoutes = (
  <Route path={paths.data_entry} element={<Layout />}>
    <Route index element={<ProtectedPage page={DataEntry} />} />
  </Route>
);

export default DataEntryRoutes;
