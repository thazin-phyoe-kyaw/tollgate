import { createDoc, deleteDoc, getDocById, getDocs, getDocsBySingleSelector, updateDoc } from "./helpers";

export const getFreePasses = async () => {
  const docs = await getDocs("freepass_types");
  return docs;
};

export const getFreePassById = async (id) => {
  const doc = await getDocById("freepass_types", id);
  return doc;
};

export const createFreePass = async (freepass) => {
  const data = await createDoc("freepasses", freepass);
  return data;
};

export const updateFreePass = async (freepass) => {
  const resp = await updateDoc("freepasses", freepass, freepass._id);
  return resp;
};

export const deleteFreePass = async (freepass) => {
  const resp = await deleteDoc("freepasses", freepass._id, freepass._rev);
  return resp;
};
