import { getDocuments } from "./couchdb/couchdb_helper";
export const GetLanes = async () => {
  try {
    const response = await getDocuments("tolllanes");
    console.log(response);
    return response;
  } catch (error) {
    console.log(error, "Error in fetching lanes at lanes_couchdb.js");
  }
};
