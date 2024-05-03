import React from "react";
import { Route } from "react-router-dom";
import paths from "../../paths";
import ProtectedPage from "../../protected_page";
import TollFarePage from "../../../pages/tollfare/tollfare_page";
// import UpsertUserPage from "../../../pages/user/upsert_user_page";
import Layout from "../layout";

const TollFareRoutes = (
  <Route path={paths.tollfare} element={<Layout />}>
    <Route index element={<ProtectedPage page={TollFarePage} />} />
    {/* <Route path={paths.user_create} element={<UpsertUserPage />} />
    <Route path={paths.user_edit} element={<UpsertUserPage />} /> */}
  </Route>
);

export default TollFareRoutes;
