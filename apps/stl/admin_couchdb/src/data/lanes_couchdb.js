import { getDocsBySelector, getDocuments } from "./couchdb/couchdb_helper";
export const GetLanes = async () => {
  try {
    const response = await getDocuments("tolllanes");
    console.log(response);
    return response;
  } catch (error) {
    console.log(error, "Error in fetching lanes at lanes_couchdb.js");
  }
};


export const GetLanesByGateCode = async (gateCode) => {
  if (!gateCode) {
    throw new Error("Gate code is required");
  }
  if (gateCode === "PORTAL") {
    return [];
  }

  try {
    const selector = {
      $and: [{ CurrentGateCode: { $eq: gateCode } }],
    };
    const docs = await getDocsBySelector("tolllanes", {
      selector,
      limit: 1000,
    });

    if (docs.length === 0) {
      return [];
    }

    return docs;
  } catch (error) {
    console.error("Error fetching lanes by gate code:", error);
    throw new Error("Failed to fetch lanes");
  }
};


