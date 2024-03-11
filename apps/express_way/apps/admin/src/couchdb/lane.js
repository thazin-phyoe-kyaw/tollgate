import { createDoc, getDocById, getDocs, getDocsBySingleSelector, updateDoc } from "./helpers";

export const getLanes = async () => {
  const docs = await getDocs("toll_lanes");
  return docs;
};
