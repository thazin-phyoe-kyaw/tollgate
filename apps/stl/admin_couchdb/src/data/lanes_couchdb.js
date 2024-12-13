import { getDocsBySelector, getDocuments } from "./couchdb/couchdb_helper";
export const GetLanes = async () => {
  try {
    const response = await getDocuments("pyg_tolllanes");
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

console.log(gateCode)
  try {
    const selector = {
      $and: [{ TollgateId: { $eq: gateCode } }],
    };
    const docs = await getDocsBySelector("pyg_tolllanes", {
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


export const GetLaneNameByLaneId = async (laneId) => {
  try {
    const selector = {
      $and: [{ Id: { $eq: laneId } }],
    };
    const docs = await getDocsBySelector("pyg_tolllanes", {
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

