/* eslint-disable react/display-name */
import React from "react";
import useUserStore from "../store/user_store";
import { shallow } from "zustand/shallow";
import useGateStore from "../store/gate_store";

const withUser = (WrappedComponent) => {
  return (props) => {
    const user = useUserStore((state) => state.user, shallow);
    const gate = useGateStore((state) => state.gate, shallow);
    return <WrappedComponent {...props} user={user} gate={gate} />;
  };
};

export default withUser;
