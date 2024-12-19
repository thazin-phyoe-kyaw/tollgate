import ExcelJS from "exceljs";
import { saveAs } from "file-saver";
import { durationCalculator, dateFormatterExcel, dateOnlyFormatterExcel } from "../helpers/date_helpers";
import { format } from "date-fns";

export const TollRecordDetailExcelExport = async (tollrecord, from, to, vehicleId, lane, sublane, classId, numberplate, sectionId, count, totalprice) => {
  try {
    const data = tollrecord;
    const dateStr = format(new Date(), "yyyyMMdd_hhmmss");
    const filename = `tollrecord_detail_${dateStr}`;
    const workbook = new ExcelJS.Workbook();
    workbook.creator = "IV";
    workbook.created = new Date();
    workbook.modified = new Date();
    workbook.properties.date1904 = true;
    const sheet = workbook.addWorksheet("Detail");
    sheet.addRow(["From", "To", "Vehicle Type", "Lane", "Sublane", "Class", "Number Plate", "Section", "Count", "Total Amount"]);
    sheet.addRow([
      dateFormatterExcel(from),
      dateFormatterExcel(to),
      vehicleId,
      lane,
      sublane,
      classId ? `Class ${classId}` : "",
      numberplate,
      sectionId,
      count,
      totalprice,
    ]);
    sheet.addRow();
    console.log(data);
    let i = 0;
    const rowValues = [];
    rowValues[1] = "Plate No";
    rowValues[2] = "Date";
    // rowValues[3] = "Section";
    rowValues[4] = "Class";
    // rowValues[5] = "Sublane";
    rowValues[6] = "Lane";
    rowValues[7] = "Gate Name";
    rowValues[8] = "Weight";
    rowValues[9] = "Fare";
    rowValues[10] = "Operator Name";
    // rowValues[10] = "From";
    // rowValues[11] = "To";
    // rowValues[12] = "Slip No";

    sheet.addRow(rowValues);
    console.log(rowValues);
    data.forEach((pr) => {
      const rowValues = [];
      rowValues[1] = pr.NumberPlate;
      rowValues[2] = dateFormatterExcel(pr.Time);
      // rowValues[3] = pr.section;
      rowValues[4] = `Class ${pr.VehicleClassCode}`;
      // rowValues[5] = pr.sublaneName;
      rowValues[6] = pr.TollLaneName;
      rowValues[7] = pr.TollgateName;
      rowValues[8] = pr.Weight;
      rowValues[9] = pr.TollFare;
      rowValues[10] = pr.LaneOperatorName;
      // rowValues[10] = pr.fromGateName;
      // rowValues[11] = pr.toGateName;
      // rowValues[12] = pr.slipNumber;
      sheet.addRow(rowValues);
    });

    sheet.getCell("A2").numFmt = "dd/mm/yyyy";
    sheet.getCell("B2").numFmt = "dd/mm/yyyy";
    console.log(workbook);
    const buffer = await workbook.xlsx.writeBuffer();
    console.log(buffer);
    const fileType = "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet";
    const fileExtension = ".xlsx";

    const blob = new Blob([buffer], { type: fileType });
    saveAs(blob, filename + fileExtension);
  } catch {
    console.log("error export");
  }
};

export const ClassChangeExcelExport = async (tollrecord, from, to, vehicleId, lane, count) => {
  try {
    const data = tollrecord;
    const dateStr = format(new Date(), "yyyyMMdd_hhmmss");
    const filename = `tollrecord_detail_${dateStr}`;
    const workbook = new ExcelJS.Workbook();
    workbook.creator = "IV";
    workbook.created = new Date();
    workbook.modified = new Date();
    workbook.properties.date1904 = true;
    const sheet = workbook.addWorksheet("Detail");
    sheet.addRow(["From", "To", "Lane", "Number Plate", "Count"]);
    sheet.addRow([dateFormatterExcel(from), dateFormatterExcel(to), vehicleId, lane, count]);
    sheet.addRow();
    console.log(data);
    let i = 0;
    const rowValues = [];
    rowValues[1] = "Plate No";
    rowValues[2] = "From Class";
    // rowValues[3] = "Section";
    rowValues[4] = "To Class";
    // rowValues[5] = "Sublane";
    rowValues[6] = "Date";
    rowValues[7] = "Lane";
    rowValues[8] = "TollGate Name";
    // rowValues[10] = "From";
    // rowValues[11] = "To";
    // rowValues[12] = "Slip No";

    sheet.addRow(rowValues);
    console.log(rowValues);
    data.forEach((pr) => {
      const rowValues = [];
      rowValues[1] = pr.NoPlate;
      rowValues[2] = pr.FromClass;

      rowValues[3] = pr.ToClass;
      rowValues[4] = dateFormatterExcel(pr.Time);

      rowValues[5] = pr.LaneName;
      rowValues[6] = pr.GateName;
      sheet.addRow(rowValues);
    });

    sheet.getCell("A2").numFmt = "dd/mm/yyyy";
    sheet.getCell("B2").numFmt = "dd/mm/yyyy";
    console.log(workbook);
    const buffer = await workbook.xlsx.writeBuffer();
    console.log(buffer);
    const fileType = "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet";
    const fileExtension = ".xlsx";

    const blob = new Blob([buffer], { type: fileType });
    saveAs(blob, filename + fileExtension);
  } catch {
    console.log("error export");
  }
};

export const TollRecordByClassExcelExport = async (tollrecord, from, to, vehicleId, direction, sublane, count, totalprice) => {
  try {
    const data = tollrecord;
    console.log("In excel");
    const dateStr = format(new Date(), "yyyyMMdd_hhmmss");
    console.log(dateStr);
    const filename = `tollrecord_class_${dateStr}`;
    const workbook = new ExcelJS.Workbook();
    workbook.creator = "IV";
    workbook.created = new Date();
    workbook.modified = new Date();
    workbook.properties.date1904 = true;
    const sheet = workbook.addWorksheet("Detail");
    sheet.addRow(["From", "To", "Vehicle Type", "Direction", "Sublane", "Count", "Total Amount"]);
    sheet.addRow([dateFormatterExcel(from), dateFormatterExcel(to), vehicleId, direction, sublane, count, totalprice]);
    sheet.addRow();
    console.log(data);
    let i = 0;

    // const obj = data.reduce(reducer, []);
    // console.log(obj);
    // const result = Object.values(obj);
    // console.log(result);
    const rowValues = [];
    rowValues[1] = "Class";
    rowValues[2] = " Count";
    rowValues[3] = "Amount";
    console.log(data);
    sheet.addRow(rowValues);
    console.log(rowValues);
    data.forEach((pr) => {
      const rowValues = [];
      rowValues[1] = pr.className;
      rowValues[2] = pr.count;
      rowValues[3] = pr.totalTollFare;

      sheet.addRow(rowValues);
    });

    sheet.getCell("A2").numFmt = "dd/mm/yyyy";
    sheet.getCell("B2").numFmt = "dd/mm/yyyy";
    console.log(workbook);
    const buffer = await workbook.xlsx.writeBuffer();
    console.log(buffer);
    const fileType = "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet";
    const fileExtension = ".xlsx";

    const blob = new Blob([buffer], { type: fileType });
    saveAs(blob, filename + fileExtension);
  } catch {
    console.log("error export");
  }
};

export const TollRecordBySectionExcelExport = async (tollrecord, from, to, lane, section, count, totalprice) => {
  try {
    const data = tollrecord;
    console.log("In excel");
    const dateStr = format(new Date(), "yyyyMMdd_hhmmss");
    console.log(dateStr);
    const filename = `tollrecord_section_${dateStr}`;
    const workbook = new ExcelJS.Workbook();
    workbook.creator = "IV";
    workbook.created = new Date();
    workbook.modified = new Date();
    workbook.properties.date1904 = true;
    const sheet = workbook.addWorksheet("section");
    sheet.addRow(["From", "To", "Lane", "section"]);
    sheet.addRow([dateFormatterExcel(from), dateFormatterExcel(to), lane, section]);
    sheet.addRow();
    sheet.addRow(["Total Count", "Total Amount"]);
    sheet.addRow([count, totalprice]);
    sheet.addRow();
    console.log(data);
    let i = 0;

    // const obj = data.reduce(reducer, []);
    // console.log(obj);
    // const result = Object.values(obj);
    // console.log(result);
    const rowValues = [];
    rowValues[1] = "Class";
    rowValues[2] = " Sublane";
    rowValues[3] = "TollFare Type";
    rowValues[4] = "Toltal Count";
    rowValues[5] = "Toltal Amount";
    console.log(data);
    sheet.addRow(rowValues);
    console.log(rowValues);
    data.forEach((pr) => {
      const rowValues = [];
      rowValues[1] = pr.VehicleClassName;
      rowValues[2] = pr.SublaneName;
      rowValues[3] = pr.TollFareType;
      rowValues[4] = pr.Count;
      rowValues[5] = pr.Amount;

      sheet.addRow(rowValues);
    });

    sheet.getCell("A2").numFmt = "dd/mm/yyyy";
    sheet.getCell("B2").numFmt = "dd/mm/yyyy";
    console.log(workbook);
    const buffer = await workbook.xlsx.writeBuffer();
    console.log(buffer);
    const fileType = "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet";
    const fileExtension = ".xlsx";

    const blob = new Blob([buffer], { type: fileType });
    saveAs(blob, filename + fileExtension);
  } catch {
    console.log("error export");
  }
};

export const TollRecordByBarrierActionExcelExport = async (tollrecord, from, to, lane, section, count, totalprice) => {
  try {
    const data = tollrecord;
    console.log("In excel");
    const dateStr = format(new Date(), "yyyyMMdd_hhmmss");
    console.log(dateStr);
    const filename = `tollrecord_barrier_action_${dateStr}`;
    const workbook = new ExcelJS.Workbook();
    workbook.creator = "IV";
    workbook.created = new Date();
    workbook.modified = new Date();
    workbook.properties.date1904 = true;
    const sheet = workbook.addWorksheet("section");
    sheet.addRow(["From", "To", "Lane", "section"]);
    sheet.addRow([dateFormatterExcel(from), dateFormatterExcel(to), lane, section]);
    sheet.addRow();
    sheet.addRow();
    console.log(data);
    let i = 0;

    // const obj = data.reduce(reducer, []);
    // console.log(obj);
    // const result = Object.values(obj);
    // console.log(result);
    const rowValues = [];
    rowValues[1] = "Lane";
    rowValues[2] = " Sublane";
    rowValues[3] = "Type";
    rowValues[4] = "Time";
    console.log(data);
    sheet.addRow(rowValues);
    console.log(rowValues);
    data.forEach((pr) => {
      const rowValues = [];
      rowValues[1] = pr.laneId;
      rowValues[2] = pr.section;
      rowValues[3] = pr.type;
      rowValues[4] = pr.time;

      sheet.addRow(rowValues);
    });

    sheet.getCell("A2").numFmt = "dd/mm/yyyy";
    sheet.getCell("B2").numFmt = "dd/mm/yyyy";
    console.log(workbook);
    const buffer = await workbook.xlsx.writeBuffer();
    console.log(buffer);
    const fileType = "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet";
    const fileExtension = ".xlsx";

    const blob = new Blob([buffer], { type: fileType });
    saveAs(blob, filename + fileExtension);
  } catch {
    console.log("error export");
  }
};

export const TollRecordByCashierExcelExport = async (tollrecord, from, to, vehicleId, count, totalprice) => {
  console.log("in excel");
  try {
    const data = tollrecord;
    console.log("In excel");
    const dateStr = format(new Date(), "yyyyMMdd_hhmmss");
    console.log(dateStr);
    const filename = `tollrecord_cashier_${dateStr}`;
    const workbook = new ExcelJS.Workbook();
    workbook.creator = "IV";
    workbook.created = new Date();
    workbook.modified = new Date();
    workbook.properties.date1904 = true;
    const sheet = workbook.addWorksheet("Detail");
    sheet.addRow(["From", "To", "Vehicle Id", "Count", "Total Amount"]);
    sheet.addRow([dateFormatterExcel(from), dateFormatterExcel(to), vehicleId, count, totalprice]);
    sheet.addRow();
    console.log(data);
    let i = 0;

    // const obj = data.reduce(reducer, []);
    // console.log(obj);
    // const result = Object.values(obj);
    // console.log(result);
    const rowValues = [];
    rowValues[1] = "Cashier";
    rowValues[2] = "Fee Collected Count";
    rowValues[3] = "Free Count";
    rowValues[4] = "Amount";
    sheet.addRow(rowValues);
    console.log(rowValues);
    data.forEach((pr) => {
      const rowValues = [];
      rowValues[1] = pr.cashier;
      rowValues[2] = pr.count;
      rowValues[3] = pr.freecount;
      rowValues[4] = pr.amount;
      sheet.addRow(rowValues);
    });

    sheet.getCell("A2").numFmt = "dd/mm/yyyy";
    sheet.getCell("B2").numFmt = "dd/mm/yyyy";
    console.log(workbook);
    const buffer = await workbook.xlsx.writeBuffer();
    console.log(buffer);
    const fileType = "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet";
    const fileExtension = ".xlsx";

    const blob = new Blob([buffer], { type: fileType });
    saveAs(blob, filename + fileExtension);
  } catch {
    console.log("error export");
  }
};

export const TollRecordByFreePassExcelExport = async (tollrecord, from, to, vehicleId, count, totalprice) => {
  console.log("in excel");
  try {
    const data = tollrecord;
    console.log("In excel");
    const dateStr = format(new Date(), "yyyyMMdd_hhmmss");
    console.log(dateStr);
    const filename = `tollrecord_freepass_${dateStr}`;
    const workbook = new ExcelJS.Workbook();
    workbook.creator = "IV";
    workbook.created = new Date();
    workbook.modified = new Date();
    workbook.properties.date1904 = true;
    const sheet = workbook.addWorksheet("Detail");
    sheet.addRow(["From", "To", "Vehicle Id", "Count", "Total Amount"]);
    sheet.addRow([dateFormatterExcel(from), dateFormatterExcel(to), vehicleId, count, totalprice]);
    sheet.addRow();
    console.log(data);
    let i = 0;

    // const obj = data.reduce(reducer, []);
    // console.log(obj);
    // const result = Object.values(obj);
    // console.log(result);
    const rowValues = [];
    rowValues[1] = "Free Pass";
    rowValues[2] = "Count";
    sheet.addRow(rowValues);
    console.log(rowValues);
    data.forEach((pr) => {
      const rowValues = [];
      rowValues[1] = pr.lane;
      rowValues[2] = pr.count;
      sheet.addRow(rowValues);
    });

    sheet.getCell("A2").numFmt = "dd/mm/yyyy";
    sheet.getCell("B2").numFmt = "dd/mm/yyyy";
    console.log(workbook);
    const buffer = await workbook.xlsx.writeBuffer();
    console.log(buffer);
    const fileType = "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet";
    const fileExtension = ".xlsx";

    const blob = new Blob([buffer], { type: fileType });
    saveAs(blob, filename + fileExtension);
  } catch {
    console.log("error export");
  }
};

export const TollRecordByLaneExcelExport = async (tollrecord, from, to, vehicleId, count, totalprice) => {
  console.log("in excel");
  try {
    const data = tollrecord;
    console.log("In excel");
    const dateStr = format(new Date(), "yyyyMMdd_hhmmss");
    console.log(dateStr);
    const filename = `tollrecord_lane_${dateStr}`;
    const workbook = new ExcelJS.Workbook();
    workbook.creator = "IV";
    workbook.created = new Date();
    workbook.modified = new Date();
    workbook.properties.date1904 = true;
    const sheet = workbook.addWorksheet("Detail");
    sheet.addRow(["From", "To", "Vehicle Id", "Count", "Total Amount"]);
    sheet.addRow([dateFormatterExcel(from), dateFormatterExcel(to), vehicleId, count, totalprice]);
    sheet.addRow();
    console.log(data);
    let i = 0;

    // const obj = data.reduce(reducer, []);
    // console.log(obj);
    // const result = Object.values(obj);
    // console.log(result);
    const rowValues = [];
    rowValues[1] = "Lane";
    rowValues[2] = "Fee Collected Count";
    rowValues[3] = "Free Count";
    rowValues[4] = "Amount";
    sheet.addRow(rowValues);
    console.log(rowValues);
    data.forEach((pr) => {
      const rowValues = [];
      rowValues[1] = pr.lane;
      rowValues[2] = pr.count;
      rowValues[3] = pr.freecount;
      rowValues[4] = pr.amount;
      sheet.addRow(rowValues);
    });

    sheet.getCell("A2").numFmt = "dd/mm/yyyy";
    sheet.getCell("B2").numFmt = "dd/mm/yyyy";
    console.log(workbook);
    const buffer = await workbook.xlsx.writeBuffer();
    console.log(buffer);
    const fileType = "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet";
    const fileExtension = ".xlsx";

    const blob = new Blob([buffer], { type: fileType });
    saveAs(blob, filename + fileExtension);
  } catch {
    console.log("error export");
  }
};

export const TollRecordBySummaryExcelExport = async (tollrecord, from, to, vehicleId, count, totalprice) => {
  console.log("in excel");
  try {
    const data = tollrecord;
    console.log("In excel");
    const dateStr = format(new Date(), "yyyyMMdd_hhmmss");
    console.log(dateStr);
    const filename = `tollrecord_summary_${dateStr}`;
    const workbook = new ExcelJS.Workbook();
    workbook.creator = "IV";
    workbook.created = new Date();
    workbook.modified = new Date();
    workbook.properties.date1904 = true;
    const sheet = workbook.addWorksheet("Detail");
    sheet.addRow(["From", "To", "Vehicle Id", "Count", "Total Amount"]);
    sheet.addRow([dateFormatterExcel(from), dateFormatterExcel(to), vehicleId, count, totalprice]);
    sheet.addRow();
    console.log(data);
    let i = 0;

    // const obj = data.reduce(reducer, []);
    // console.log(obj);
    // const result = Object.values(obj);
    // console.log(result);
    const rowValues = [];
    rowValues[1] = "Lane";
    rowValues[2] = "Fee Collected Count";
    rowValues[3] = "Free Count";
    rowValues[4] = "Amount";
    sheet.addRow(rowValues);
    console.log(rowValues);
    data.forEach((pr) => {
      const rowValues = [];
      rowValues[1] = pr.lane;
      rowValues[2] = pr.count;
      rowValues[3] = pr.freecount;
      rowValues[4] = pr.amount;
      sheet.addRow(rowValues);
    });

    sheet.getCell("A2").numFmt = "dd/mm/yyyy";
    sheet.getCell("B2").numFmt = "dd/mm/yyyy";
    console.log(workbook);
    const buffer = await workbook.xlsx.writeBuffer();
    console.log(buffer);
    const fileType = "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet";
    const fileExtension = ".xlsx";

    const blob = new Blob([buffer], { type: fileType });
    saveAs(blob, filename + fileExtension);
  } catch {
    console.log("error export");
  }
};
