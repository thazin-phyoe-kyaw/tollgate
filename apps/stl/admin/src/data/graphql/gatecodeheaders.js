import useGateStore from "../../store/gate_store";

const getGateCode = () => {
  const currentGate = useGateStore.getState().gate;
  console.log("Current Gate : ", currentGate);
  return currentGate?.GateCode;
};

const getGateCodeHeaders = () => {
  // Retrieve the token from Zustand store
  const gateCode = getGateCode();
  return {
    gatecode: gateCode,
    //"x-dynamic-header": "dynamic-value", // Additional headers can be added here
  };
};

export default getGateCodeHeaders;
