import { addDocument, getDocumentById, getDocuments, login, logout, removeDocument, updateDocument } from "./couchdb/couchdb_helper";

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
    const response = await getDocuments("_users");
    console.log(response,'User REsponse')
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

export const GetUserById = async (id) => {
  try {
    const response = await getDocumentById("_users", id);
    return response;
  } catch (error) {
    console.error("Error fetching data", error);
  }
};

export const CreateUser = async (user) => {
  try {
    const response = await addDocument(user, "_users");
    return response;
  } catch (error) {
    console.error("Error fetching data", error);
  }
};

export const UpdateUser = async (user) => {
  try {
    const response = await updateDocument("_users", user, user._id);
    return response;
  } catch (error) {
    console.error("Error fetching data", error);
  }
};

export const DeleteUser = async (id) => {
  console.log(id,"ID IN USWE")
  try {
    const response = await removeDocument(id._id, null, "_users");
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

export const GetTollFares = async () => {
  try {
    const response = await getDocuments("tollfares");
    return response;
  } catch (error) {
    console.error("Error fetching data", error);
  }
};
