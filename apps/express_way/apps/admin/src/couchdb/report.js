import { createDoc, getDocById, getDocs, getDocsBySelector, getDocsBySingleSelector, updateDoc } from "./helpers";

// export const getUserById = async (id) => {
//   const doc = await getDocById("users", id);
//   return doc;
// };

// export const getUserByName = async (username) => {
//   const docs = await getDocsBySingleSelector("users", "name", username);
//   if (docs.length === 0) {
//     return null;
//   }
//   return docs[0];
// };

export const GetTollRecordByDate = async (sdate, edate, lane, cashier, vehicleId, vehicleType) => {
  let arr = [];
  console.log(sdate);
  console.log(edate);
  if (sdate && edate) {
    arr.push({ createdAt: { $gte: sdate } }, { createdAt: { $lte: edate } });
  }
  if (lane) {
    arr.push({ tollLaneName: { $eq: lane } });
  }
  if (cashier) {
    arr.push({ cashier: { $eq: cashier } });
  }
  if (vehicleId) {
    arr.push({ vehicleId: { $eq: vehicleId } });
  }
  if (vehicleType == 1) {
    arr.push({ totalFare: { $eq: 0 } });
  }
  if (vehicleType == 0) {
    arr.push({ totalFare: { $ne: 0 } });
  }

  const docs = await getDocsBySelector("toll_records", {
    selector: {
      $and: arr,
    },
    limit: 1000000,
  });
  console.log(docs);
  if (docs.length === 0) {
    return null;
  }
  console.log(docs);
  return docs;
};

export const GetTollRecordFreePassByDate = async (sdate, edate, amount) => {
  let arr = [];
  if (sdate && edate) {
    arr.push({ createdAt: { $gte: sdate } }, { createdAt: { $lte: edate } });
  }

  arr.push({ totalFare: { $eq: 0 } });

  const docs = await getDocsBySelector("toll_records", {
    selector: {
      $and: arr,
    },
    limit: 1000000,
  });
  console.log(docs);
  if (docs.length === 0) {
    return null;
  }
  console.log(docs);
  return docs;
};

export const GetTollRecords = async () => {
  const docs = await getDocs("toll_records");
  return docs;
};
