import { getDocsBySelector, getDocuments } from "./couchdb/couchdb_helper";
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

export const GetSublanesbyDirection = async (direction) => {
  console.log("hi");
  console.log(direction, "dd");
  try {
    const response = await getDocsBySelector("sublanes", {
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
  sdate,
  edate,
  lane,
  cashier,
  vehicleId,
  vehicleType
) => {
  let arr = [];
  console.log(sdate);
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
  if (vehicleType == 2) {
    arr.push({ isQR: { $eq: true } });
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

export const GetClassRecordByDate = async (sdate, type, direction, sublane) => {
  console.log(sublane, "SUB");
  console.log(direction, "DIRECTIOn");
  console.log(sublane, "SUBLANE");
  try {
    console.log(sdate);
    const startOfDay = new Date(sdate);
    startOfDay.setHours(0, 0, 0, 0);
    const endOfDay = new Date(startOfDay);
    endOfDay.setDate(endOfDay.getDate() + 1);
    const startOfDayISO = startOfDay.toISOString();
    const endOfDayISO = endOfDay.toISOString();
    console.log(startOfDayISO);
    console.log(endOfDayISO);
    // 2024-05-14T17:30:00.000Z
    const classes = await getDocuments("vehicleclasses");
    let arr = [];
    if (sdate) {
      arr.push(
        { createdAt: { $gte: startOfDayISO } },
        { createdAt: { $lte: endOfDayISO } }
      );
    }
    if (type == 1) {
      arr.push({ isFreePass: { $eq: true } });
    }
    if (type == 0) {
      arr.push({ isFreePass: { $eq: false } });
    }
    if (type == 2) {
      arr.push({ isQR: { $eq: true } });
    }
    if (direction) {
      arr.push({ direction: { $eq: direction } });
    }

    if (sublane) {
      arr.push({ sublaneName: { $eq: sublane } });
    }
    console.log(arr);
    const docs = await getDocsBySelector("tollrecords", {
      selector: {
        $and: arr,
      },
      limit: 1000000,
    });
    console.log(docs, "s");

    if (docs.length === 0) {
      return classes.map((vehicleClass) => ({
        className: vehicleClass.Name,
        classCode: vehicleClass.ClassCode,
        count: 0,
        totalTollFare: 0,
      }));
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

    const result = classes.map((vehicleClass) => {
      const { ClassCode, Name } = vehicleClass;
      const classData = classCountMap[ClassCode] || {
        count: 0,
        totalTollFare: 0,
      };
      return {
        className: Name,
        classCode: ClassCode,
        count: classData.count,
        totalTollFare: classData.totalTollFare,
      };
    });

    return result;
  } catch (error) {
    console.error("Error fetching documents at Classes:", error);
    return null;
  }
};
