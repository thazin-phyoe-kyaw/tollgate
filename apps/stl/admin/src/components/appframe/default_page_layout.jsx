import _ from "lodash";
import React from "react";
import { Outlet, useLocation } from "react-router-dom";
import paths from "../../routes/paths";
import { useAuth } from "../../auth/auth_provider";
import EmptyLayout from "./empty_layout";
import FullLayout from "./full_layout";

const barePages = [paths.getHomeFullPath(paths.login)];

const DefaultPageLayout = () => {
  const location = useLocation();

  const auth = useAuth();

  const isEmptyLayout = () => {
    //console.log(location.pathname, auth.user);

    if (_.isEmpty(auth.user)) {
      return true;
    }

    for (let i = 0; i < barePages.length; i++) {
      //console.log(location.pathname, barePages[i]);
      if (location.pathname.startsWith(barePages[i])) {
        console.log("bare page");
        return true;
      }
    }
    return false;
  };

  if (isEmptyLayout()) {
    console.log("empty layout");
    return (
      <EmptyLayout>
        <Outlet />
      </EmptyLayout>
    );
  } else {
    console.log("full layout");
    return (
      <FullLayout>
        <Outlet />
      </FullLayout>
    );
  }
};

export default DefaultPageLayout;
