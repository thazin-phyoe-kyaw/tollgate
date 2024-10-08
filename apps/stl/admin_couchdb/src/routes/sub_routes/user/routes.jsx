import React from "react";
import { Route } from "react-router-dom";
import paths from "../../paths";
import ProtectedPage from "../../protected_page";
import UserPage from "../../../pages/user/user_page";
import UpsertUserPage from "../../../pages/user/upsert_user_page";
import Layout from "../layout";

const UserRoutes = (
  <Route path={paths.mobile_user} element={<Layout />}>
    <Route index element={<ProtectedPage page={UserPage} />} />
    <Route path={paths.user_create} element={<UpsertUserPage />} />
    <Route path={paths.user_edit} element={<UpsertUserPage />} />
  </Route>
);

export default UserRoutes;
