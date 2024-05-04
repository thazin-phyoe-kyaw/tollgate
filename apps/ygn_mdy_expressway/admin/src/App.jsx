import React, { useState, useEffect } from "react";
import { RouterProvider, createBrowserRouter, useLocation } from "react-router-dom";
import AuthProvider from "./auth/auth_provider";
import AppRoutes from "./routes";
import { loadDisplayMode } from "./helpers/display_mode_helpers";

const router = createBrowserRouter([{ path: "*", element: <AppRoutes /> }]);

export const App = (props) => {
  useEffect(() => {
    loadDisplayMode();
  }, []);

  return (
    <AuthProvider>
      <RouterProvider router={router} />
    </AuthProvider>
  );
};

export default App;
