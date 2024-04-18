import React from "react";
import { Route } from "react-router-dom";
import paths from "../../paths";
import ProtectedPage from "../../protected_page";
import ExtraChargePage from "../../../pages/extracharge/extracharge_page";
// import UpsertUserPage from "../../../pages/user/upsert_user_page";
import Layout from "../layout";

const ExtraChargeRoutes = (
  <Route path={paths.extracharge} element={<Layout />}>
    <Route index element={<ProtectedPage page={ExtraChargePage} />} />
    {/* <Route path={paths.user_create} element={<UpsertUserPage />} />
    <Route path={paths.user_edit} element={<UpsertUserPage />} /> */}
  </Route>
);

export default ExtraChargeRoutes;
