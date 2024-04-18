import React from "react";
import { Route, Navigate } from "react-router-dom";
import { RequireAuth } from "../auth/auth_provider";

const ProtectedPage = ({ page: Page, path }) => {
  return <RequireAuth path={path}>{<Page />}</RequireAuth>;
};

export default ProtectedPage;
