import { format } from "date-fns";
import { getDocsBySelector, getDocuments } from "./couchdb/couchdb_helper";

export const GetGates = async () => {
  try {
    const response = await getDocuments("gates");
    return response;
  } catch (error) {
    console.error("Error fetching data", error);
  }
};

export const GetTollRecords = async () => {
  try {
    const response = await getDocuments("tollrecords");
    return response;
  } catch (error) {
    console.error("Error fetching data", error);
  }
};

export const GetTollUsers = async () => {
  try {
    const response = await getDocuments("users");
    return response;
  } catch (error) {
    console.error("Error fetching data", error);
  }
};

export const GetSublanes = async () => {
  try {
    const response = await getDocuments("sublane");
    return response;
  } catch (error) {
    console.error("Error fetching data", error);
  }
};
export const GetSublanesByGateId = async (gateId) => {
  console.log(gateId, "SF");

  let arr = [];
  if (gateId) {
    arr.push({ gateId: { $eq: gateId } });
  }

  try {
    const response = await getDocsBySelector("sublane", {
      selector: {
        gateId: {
          $eq: gateId,
        },
      },
    });
    return response;
  } catch (error) {
    console.error("Error fetching data", error);
  }
};

export const GetClasses = async () => {
  try {
    const response = await getDocuments("vehicleclasses");
    return response;
  } catch (error) {
    console.error("Error fetching data", error);
  }
};

export const GetSublanesbyDirection = async (direction) => {
  try {
    const response = await getDocsBySelector("sublane", {
      selector: {
        direction: {
          $eq: direction,
        },
      },
    });
    return response;
  } catch (err) {
    console.log("Error Fetching at SublanesByDirection:", err);
  }
};

export const GetTollRecordByDate = async (
  gateCode,
  sdate,
  edate,
  lane,
  cashier,
  vehicleId,
  vehicleType,
  sublaneId,
  classId,
  section,
  skip = 0,
  limit = 100000
) => {
  let arr = [];
  //console.log(vehicleId);

  if (sdate && edate) {
    if (gateCode == "PORTAL") {
      arr.push({ createdAt: { $gte: sdate, $lte: edate } });
    } else {
      arr.push({ createdAt: { $gte: sdate, $lte: edate } }, { tollGateId: { $eq: gateCode } });
    }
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
  if (sublaneId) {
    arr.push({ sublaneName: { $eq: sublaneId } });
  }
  if (classId) {
    arr.push({ vehicleClassCode: { $eq: classId } });
  }
  if (section) {
    arr.push({ section: { $eq: section } });
  }

  if (vehicleType == 1) {
    arr.push({ totalFare: { $gt: 0 } });
  }
  if (vehicleType == 0) {
    arr.push({ isFreePass: { $eq: true } });
  }
  if (vehicleType == 2) {
    arr.push({ isQR: { $eq: true } });
  }
  console.log("arr", arr);
  const docs = await getDocsBySelector("tollrecords", {
    selector: {
      $and: arr,
    },
    skip,
    limit,
  });
  console.log(docs);
  console.log("docs", docs);
  if (docs.length === 0) {
    return null;
  }
  return docs;
};

export const GetClassChangeByGate = async (dbName, sdate, edate, activity, lane, cashier, skip = 0, limit = 100000) => {
  let arr = [];
  console.log(dbName);

  const formatDate = (date) => format(new Date(date), "yyyy-MM-dd HH:mm:ss.SSS");
  if (sdate && edate) {
    const formattedSDate = formatDate(sdate);
    const formattedEDate = formatDate(edate);

    arr.push({ Time: { $gte: formattedSDate, $lte: formattedEDate } });
  }

  if (lane) {
    arr.push({ LaneId: { $eq: lane } });
  }
  if (cashier) {
    arr.push({ LaneOperatorId: { $eq: cashier } });
  }
  if (activity) {
    arr.push({ Activity: { $eq: activity } });
  }

  const selector = arr.length > 0 ? { $and: arr } : {};
  console.log("Selector:", selector);

  const docs = await getDocsBySelector(dbName, {
    selector,
    skip,
    limit,
  });

  console.log("Docs:", docs);

  if (docs.length === 0) {
    return [];
  }
  return docs;
};
export const GetTollRecordByGate = async (
  dbName,
  sdate,
  edate,
  lane,
  cashier,
  vehicleId,
  vehicleType,
  sublaneId,
  classId,
  section,
  skip = 0,
  limit = 100000
) => {
  let arr = [];
  console.log(dbName);
  console.log(sdate);
  // const formatDate = (date) => format(new Date(date), 'yyyy-MM-dd HH:mm:ss.SSS');
  const formatDate = (date) => {
    const fullDate = new Date(date);
    const formatted = format(fullDate, "yyyy-MM-dd'T'HH:mm:ss.SSS");
    return formatted.slice(0, -1);
  };

  if (sdate && edate) {
    const formattedSDate = formatDate(sdate);
    const formattedEDate = formatDate(edate);

    arr.push({ Time: { $gte: formattedSDate, $lte: formattedEDate } });
  }

  if (lane) {
    arr.push({ TollLaneId: { $eq: +lane } });
  }
  if (cashier) {
    arr.push({ cashier: { $eq: cashier } });
  }
  if (vehicleId) {
    arr.push({ NumberPlate: { $eq: vehicleId } });
  }
  if (sublaneId) {
    arr.push({ sublaneName: { $eq: sublaneId } });
  }
  if (classId) {
    arr.push({ VehicleClassCode: { $eq: classId } });
  }
  if (section) {
    arr.push({ section: { $eq: section } });
  }

  if (vehicleType === 1) {
    arr.push({ TollFare: { $gt: 0 } });
  }
  if (vehicleType === 0) {
    arr.push({ IsFreePass: { $eq: true } });
  }
  if (vehicleType === 2) {
    arr.push({ isQR: { $eq: true } });
  }

  const selector = arr.length > 0 ? { $and: arr } : {};
  console.log("Selector:", selector);

  const docs = await getDocsBySelector(dbName, {
    selector,
    skip,
    limit,
  });

  console.log("Docs:", docs);

  if (docs.length === 0) {
    return [];
  }
  return docs;
};

export const GetSectionRecordByDate = async (gateCode, sdate, edate, lane, section) => {
  let arr = [];

  if (sdate && edate) {
    arr.push({ createdAt: { $gte: sdate } }, { createdAt: { $lte: edate } }, { tollGateId: { $eq: gateCode } });
  }
  if (lane) {
    arr.push({ tollLaneName: { $eq: lane } });
  }
  if (section) {
    arr.push({ section: { $eq: section } });
  }
  const docs = await getDocsBySelector("tollrecords", {
    selector: {
      $and: arr,
    },
    limit: 1000000,
  });
  if (docs.length === 0) {
    return null;
  }
  return docs;
};

export const GetBarrierActionRecordByDate = async (sdate, edate, lane, section) => {
  let arr = [];

  if (sdate && edate) {
    arr.push({ time: { $gte: sdate } }, { time: { $lte: edate } });
  }
  if (lane) {
    arr.push({ laneName: { $eq: lane } });
  }
  if (section) {
    arr.push({ section: { $eq: section } });
  }

  const docs = await getDocsBySelector("barrier_action", {
    selector: {
      $and: arr,
    },
    limit: 1000000,
  });

  if (docs.length === 0) {
    return null;
  }

  return docs;
};

export const GetClassRecordByDate = async (sdate, edate, type, direction, sublane) => {
  try {
    const classes = await getDocuments("vehicleclasses");
    let arr = [];
    console.log("Type", type);
    if (sdate && edate) {
      arr.push({ createdAt: { $gte: sdate } }, { createdAt: { $lte: edate } });
    }
    if (type === "0") {
      arr.push({ isFreePass: { $eq: true } });
    }
    if (type === "1") {
      arr.push({ totalFare: { $gt: 0 } });
    }
    if (type === "2") {
      arr.push({ isQR: { $eq: true } });
    }
    if (direction) {
      arr.push({ direction: { $eq: direction } });
    }

    if (sublane) {
      arr.push({ sublaneName: { $eq: sublane } });
    }

    console.log("Arr", arr);
    const docs = await getDocsBySelector("tollrecords", {
      selector: {
        $and: arr,
      },
      limit: 1000000,
    });

    if (docs.length === 0) {
      console.log(docs);
      return classes
        .map((vehicleClass) => ({
          className: vehicleClass.Name,
          classCode: vehicleClass.ClassCode,
          count: 0,
          totalTollFare: 0,
          Id: parseInt(vehicleClass.Id),
        }))
        .sort((a, b) => a.Id - b.Id);
    }

    const classCountMap = {};
    docs.forEach((record) => {
      const classCode = record.vehicleClassCode;
      if (classCountMap[classCode]) {
        classCountMap[classCode].count++;
        classCountMap[classCode].totalTollFare += record.tollFare;
      } else {
        classCountMap[classCode] = {
          count: 1,
          totalTollFare: record.tollFare,
        };
      }
    });

    const result = classes
      .map((vehicleClass) => {
        const { ClassCode, Name, Id } = vehicleClass;
        const classData = classCountMap[ClassCode] || {
          count: 0,
          totalTollFare: 0,
        };
        return {
          className: Name,
          classCode: ClassCode,
          count: classData.count,
          totalTollFare: classData.totalTollFare,
          Id: parseInt(Id),
        };
      })
      .sort((a, b) => a.Id - b.Id);

    return result;
  } catch (error) {
    console.error("Error fetching documents at Classes:", error);
    return null;
  }
};

export const GetLaneRecordByDate = async (
  gateCode,
  sdate,
  edate,

  skip = 0,
  limit = 10000
) => {
  let arr = [];

  if (sdate && edate && gateCode) {
    arr.push({ createdAt: { $gte: sdate, $lte: edate } });
  }

  const docs = await getDocsBySelector("tollrecords", {
    selector: {
      $and: arr,
    },
  });

  if (docs.length === 0) {
    return null;
  }

  const laneNames = ["Lane 1", "Lane 2", "Lane 3", "Lane 6", "Lane 7", "Lane 8"];

  const laneStats = docs.reduce((acc, doc) => {
    const laneName = doc.tollLaneName;
    if (!acc[laneName]) {
      acc[laneName] = {
        laneName: laneName,
        count: 0,
        totalAmount: 0,
      };
    }
    acc[laneName].count += 1;
    acc[laneName].totalAmount += doc.tollFare;
    return acc;
  }, {});

  const result = laneNames.map((laneName) => ({
    laneName: laneName,
    count: laneStats[laneName] ? laneStats[laneName].count : 0,
    totalAmount: laneStats[laneName] ? laneStats[laneName].totalAmount : 0,
  }));

  console.log(result);
  return result;
};

// Example usage
const gateCode = "someGate";
const sdate = new Date("2024-07-06T00:00:00.000Z").toISOString();
const edate = new Date("2024-07-07T00:00:00.000Z").toISOString();

GetLaneRecordByDate(gateCode, sdate, edate).then((laneStats) => {
  if (laneStats) {
    console.log(laneStats);
  } else {
    console.log("No records found for the specified date range.");
  }
});
