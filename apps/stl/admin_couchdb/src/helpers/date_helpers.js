import { format, isValid } from "date-fns";

export const getDifferenceInDays = (date1, date2) => {
  const diffInMs = Math.abs(date2 - date1);
  return diffInMs / (1000 * 60 * 60 * 24);
};

export const getDifferenceInHours = (date1, date2) => {
  const diffInMs = Math.abs(date2 - date1);
  return diffInMs / (1000 * 60 * 60);
};

export const getDifferenceInMinutes = (date1, date2) => {
  const diffInMs = Math.abs(date2 - date1);
  return diffInMs / (1000 * 60);
};

export const getDifferenceInSeconds = (date1, date2) => {
  const diffInMs = Math.abs(date2 - date1);
  return diffInMs / 1000;
};

export const getDifferenceInMinAndSec = (date1, date2) => {
  const totalSec = getDifferenceInSeconds(date1, date2);
  let min = parseInt(totalSec / 60);
  let sec = parseInt(totalSec % 60);
  return { min, sec, totalSec };
};

export const getDifferenceInHourAndMin = (date1, date2) => {
  const totalMin = getDifferenceInMinutes(date1, date2);
  let hour = parseInt(totalMin / 60);
  let min = parseInt(totalMin % 60);
  return { hour, min, totalMin };
};

export const dateStringFormatter = (date) => {
  if (date) {
    try {
      const dObj = new Date(date);
      if (isValid(dObj)) return format(dObj, "DD/MM/YYYY hh:mm a");
    } catch (err) {
      console.log(err);
      return "-";
    }
  }
  return "-";
};
export const durationCalculator = (entry, exit) => {
  // to calculate duration in hours and minutes. if hours is 0, show only minutes, using date-fns
  try {
    if (entry) {
      const entry_at = new Date(entry);
      const exit_at = new Date(exit);
      const diff = getDifferenceInHourAndMin(entry_at, exit_at);
      if (diff.hour >= 1) return `${diff.hour}hour ${diff.min}min `;
      else return `${diff.min} min`;
    } else {
      return " ";
    }
  } catch (err) {
    console.log(err);
    return " ";
  }
};

export const dateFormatterExcel = (params) => {
  if (params) {
    const d = new Date(params);
    if (isNaN(d)) return "-";
    return format(d, "dd/MM/yyyy hh:mm a");
  }
  return "-";
};

export const dateOnlyFormatterExcel = (params) => {
  if (params) {
    const d = new Date(params);
    if (isNaN(d)) return "-";
    return format(d, "dd/MM/yyyy");
  }
  return "-";
};

export const getDifferenceInHourMinAndSec = (date1, date2) => {
  const totalSec = getDifferenceInSeconds(date1, date2);
  var hour = parseInt(totalSec / 3600);
  var min = parseInt((totalSec % 3600) / 60);
  var sec = parseInt((totalSec % 3600) % 60);
  return { hour, min, sec, totalSec };
};

export const formatDate = (date) => {
  const fullDate = new Date(date);
  const formatted = format(fullDate, "yyyy-MM-dd'T'HH:mm:ss.SSS");
  return formatted.slice(0, -1);
};
