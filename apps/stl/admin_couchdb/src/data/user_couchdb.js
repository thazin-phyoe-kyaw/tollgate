import { addDocument, getDocsBySelector, getDocumentById, getDocuments, login, logout, removeDocument, updateDocument } from "./couchdb/couchdb_helper";
import { getOperators } from "./helpers";

export const logIn = async (user) => {
  const response = await login(user.name, user.pwd);
  return response;
};

export const logOut = async () => {
  const response = await logout();
  return response;
};

export const GetUsers = async () => {
  try {
    const response = await getDocuments("mobile_users");
    console.log(response, "User REsponse");
    return response;
  } catch (error) {
    console.error("Error fetching data", error);
  }
};

export const GetDevices = async () => {
  try {
    const response = await getDocuments("devices");
    return response;
  } catch (error) {
    console.error("Error fetching data", error);
  }
};

export const GetDevicesByGateName = async (gate) => {
  let arr = [];
  if (gate) {
    arr.push({ tollGateCode: { $eq: gate } });
  }
  const docs = await getDocsBySelector("devices", {
    selector: {
      $and: arr,
    },
  });
  if (docs.length === 0) {
    return null;
  }
  console.log(docs, "DOC in get Devices");
  return docs;
};

export const GetUserById = async (id) => {
  try {
    const response = await getDocumentById("mobile_users", id);
    return response;
  } catch (error) {
    console.error("Error fetching data", error);
  }
};

export const CreateUser = async (user) => {
  try {
    const response = await addDocument(user, "mobile_users");
    return response;
  } catch (error) {
    console.error("Error fetching data", error);
  }
};

export const UpdateUser = async (user) => {
  console.log(user);
  try {
    const response = await updateDocument("mobile_users", user);
    return response;
  } catch (error) {
    console.error("Error fetching data", error);
  }
};

export const DeleteUser = async (id) => {
  try {
    const response = await removeDocument(id._id, null, "mobile_users");
    return response;
  } catch (error) {
    console.error("Error fetching data", error);
  }
};

export const GetVehicleClasses = async () => {
  try {
    const response = await getDocuments("vehicleclasses");
    return response;
  } catch (error) {
    console.error("Error fetching data", error);
  }
};

export const GetGates = async () => {
  try {
    const response = await getDocuments("gates");
    return response;
  } catch (error) {
    console.error("Error fetching data", error);
  }
};

export const GetLaneOperators = async (gate) => {
  try {
    let dbName = getOperators(gate);
    const response = await getDocuments("pyg_laneoperators");
    return response;
  } catch (error) {
    console.error("Error fetching data", error);
  }
};

export const GetTollFares = async () => {
  try {
    const response = await getDocuments("tollfares");
    return response;
  } catch (error) {
    console.error("Error fetching data", error);
  }
};


export const GetTests = async () => {
  try {
    const response = await getDocuments("tztesting");
    return response;
  } catch (error) {
    console.error("Error fetching data", error);
  }
};