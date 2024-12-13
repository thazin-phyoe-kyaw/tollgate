export const AllClasses = [
  "Class 1",
  "Class 2",
  "Class 3",
  "Class 4",
  "Class 5",
  "Class 6",
  "Class 7",
  "Class 8",
  "Class 9",
  "Class 10",
  "Class 11",
  "Class 12",
  "Class 13",
  "Class 14",
  "Class 15",
  "Class 16",
  "Class 17",
  "Class 18",
  "Class 19",
  "Class 20",
  "Class 21",
  "Class 22",
];

export const AllClassId = ["1", "2", "3", "4", "5", "7", "8", "9", "10", "11", "12", "13", "14", "15", "16", "17", "18", "19", "20", "21", "22"];

export const classes = [
  { Name: "Class 1", Id: "1" },
  { Name: "Class 2", Id: "2" },
  { Name: "Class 3", Id: "3" },
  { Name: "Class 4", Id: "4" },
  { Name: "Class 5", Id: "5" },
  { Name: "Class 6", Id: "6" },
  { Name: "Class 7", Id: "7" },
  { Name: "Class 8", Id: "8" },
  { Name: "Class 9", Id: "9" },
  { Name: "Class 10", Id: "10" },
  { Name: "Class 11", Id: "11" },
  { Name: "Class 12", Id: "12" },
  { Name: "Class 13", Id: "13" },
  { Name: "Class 14", Id: "14" },
  { Name: "Class 15", Id: "15" },
  { Name: "Class 16", Id: "16" },
  { Name: "Class 17", Id: "17" },
  { Name: "Class 18", Id: "18" },
  { Name: "Class 19", Id: "19" },
  { Name: "Class 20", Id: "20" },
  { Name: "Class 21", Id: "21" },
  { Name: "Class 22", Id: "22" },
];
export const VehicleType = [
  { label: "Free Car", value: 0 },
  { label: "Pay Car", value: 1 },

  { label: "QR", value: 2 },
];

export function getIdFromGateCode(gate) {
  let gateId;
  switch (gate) {
    case "YT":
      gateId = "1";
      break;
    case "PYG":
      gateId = "2";
      break;
    case "TBK":
      gateId = "3";
      break;
    case "TTT":
      gateId = "4";
      break;
    case "KP":
      gateId = "5";
      break;
    case "KK":
      gateId = "6";
      break;
    default:
      gateId = "";
  }
  return gateId;
}

export function getDBName(gate) {
  let dbName;
  switch (gate) {
    case "YT":
      dbName = "yt_tolls";
      break;
    case "PYG":
      dbName = "pyg_tolls";
      break;
    case "TBK":
      dbName = "tpk_tolls";
      break;
    case "TTT":
      dbName = "ttt_tolls";
      break;
    case "KP":
      dbName = "kp_tolls";
      break;
    case "KK":
      dbName = "kk_tolls";
      break;
    default:
      dbName = "";
  }
  return dbName;
}

export function getUserLog(gate) {
  let dbName;
  switch (gate) {
    case "YT":
      dbName = "yt_userlogs";
      break;
    case "PYG":
      dbName = "pyg_userlogs";
      break;
    case "TBK":
      dbName = "tpk_userlogs";
      break;
    case "TTT":
      dbName = "ttt_userlogs";
      break;
    case "KP":
      dbName = "kp_userlogs";
      break;
    case "KK":
      dbName = "kk_userlogs";
      break;
    default:
      dbName = "";
  }
  return dbName;
}

export function getOperators(gate) {
  let dbName;
  switch (gate) {
    case "YT":
      dbName = "yt_laneoperators";
      break;
    case "PYG":
      dbName = "pyg_laneoperators";
      break;
    case "TBK":
      dbName = "tpk_laneoperators";
      break;
    case "TTT":
      dbName = "ttt_laneoperators";
      break;
    case "KP":
      dbName = "kp_laneoperators";
      break;
    case "KK":
      dbName = "kk_laneoperators";
      break;
    default:
      dbName = "";
  }
  return dbName;
}
