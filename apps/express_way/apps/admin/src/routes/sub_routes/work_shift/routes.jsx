import React from "react";
import { Route } from "react-router-dom";
import paths from "../../paths";
import ProtectedPage from "../../protected_page";

import Layout from "../layout";
import WorkShiftPage from "../../../pages/work_shift/work_shift_page";

const Routes = (
  <Route path={paths.work_shift} element={<Layout />}>
    <Route index element={<ProtectedPage page={WorkShiftPage} />} />
  </Route>
);

export default Routes;
