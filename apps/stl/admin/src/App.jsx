import React, { useState, useEffect } from "react";
import { useLocation } from "react-router-dom";
import AuthProvider from "./auth/auth_provider";
import withUser from "./hocs/with_user";
import AppRoutes from "./routes";
import { loadDisplayMode } from "./helpers/display_mode_helpers";

export const App = (props) => {
  console.log(props);

  useEffect(() => {
    loadDisplayMode();
  }, []);

  return (
    <AuthProvider user={props.user} place={props.place}>
      <AppRoutes />
    </AuthProvider>
  );
};

export default withUser(App);
