import React, { useState, useContext, createContext } from "react";
import { useLocation, Navigate } from "react-router-dom";
import paths from "../routes/paths";
import _ from "lodash";
import useUserStore from "../store/user_store";
import auth from "../helpers/auth";
import useGateStore from "../store/gate_store";

const AuthContext = createContext(null);
let accessToken = "";

export const getAccessToken = () => accessToken;
export const setAccessToken = (token) => {
  accessToken = token;
};

const AuthProvider = ({ children }) => {
  // const [user, setUser] = useState(usr);
  // const [gate, setGate] = useState(gt);

  // get setUser from zustand store
  const userStore = useUserStore();
  const gateStore = useGateStore();

  const setStoreUser = userStore.setUser;
  const setStoreGate = gateStore.setGate;

  const signIn = async (signInUser) => {
    console.log("In SignIn");
    const loginUser = await auth.logIn(signInUser);

    if (loginUser) {
      setStoreUser(loginUser);
      console.log(loginUser);
      if (loginUser.gates.length > 0) {
        setStoreGate(loginUser.gates[0]);
      }
      return loginUser;
    }
    return null;
  };

  const signOut = async () => {
    console.log("In Logout");
    // await authService.logout();
    setStoreUser(null);
    setStoreGate(null);
  };
  const updateUser = (user) => {
    if (user) {
      setStoreUser(user);
    }
  };

  const setCurrentGate = (gate) => {
    console.log("In auth provider", gate);
    if (gate) {
      setStoreGate(gate);
    }
  };

  const value = { user: userStore.user, gate: gateStore.gate, accessToken, updateUser, signIn, signOut, setCurrentGate };

  return <AuthContext.Provider value={value}>{children}</AuthContext.Provider>;
};

export const useAuth = () => {
  return useContext(AuthContext);
};

export const RequireAuth = ({ children }) => {
  let auth = useAuth();
  let location = useLocation();
  console.log(auth, location);

  console.log(auth.user);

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
