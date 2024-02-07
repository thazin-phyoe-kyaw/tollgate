import React, { useState, useContext, createContext } from "react";
import { useLocation, Navigate } from "react-router-dom";
import paths from "../routes/paths";
import useUserStore from "../store/user_store";
import auth from "../helpers/auth";

const AuthContext = createContext(null);
let accessToken = "";

export const getAccessToken = () => accessToken;
export const setAccessToken = (token) => {
  accessToken = token;
};

const AuthProvider = ({ user: usr, children }) => {
  const [user, setUser] = useState(usr);
  // get setUser from zustand store
  const setStoreUser = useUserStore((state) => state.setUser);

  const signIn = async (signInUser) => {
    console.log("In SignIn");
    const loginUser = await auth.logIn(signInUser);
    if (loginUser) {
      setUser(loginUser);
      setStoreUser(loginUser);
      return loginUser;
    }
    return null;
  };

  const signOut = async () => {
    if (user) {
      console.log("In Logout");
      // await authService.logout();
      setUser(null);
      setStoreUser(null);
    }
  };
  const updateUser = (user) => {
    if (user) {
      setUser(user);
      setStoreUser(user);
    }
  };

  const value = { user, accessToken, updateUser, signIn, signOut };

  return <AuthContext.Provider value={value}>{children}</AuthContext.Provider>;
};

export const useAuth = () => {
  return useContext(AuthContext);
};

export const RequireAuth = ({ children }) => {
  let auth = useAuth();
  let location = useLocation();
  console.log(auth, location);

  //console.log(auth.user);

  //return children;

  if (!auth.user) {
    // Redirect them to the /login page, but save the current location they were
    // trying to go to when they were redirected. This allows us to send them
    // along to that page after they login, which is a nicer user experience
    // than dropping them off on the home page.
    return <Navigate to={paths.login} state={{ from: location }} />;
  } else {
    return children;
  }
};

export default AuthProvider;
