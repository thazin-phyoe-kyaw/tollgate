import { PrismaClient } from "@prisma/client";
import { Tolls } from "@generated/type-graphql";
import { TollRecord } from "./response_helper";

export function getShiftTime(date: Date, shift: number): [Date, Date] {
  const day = new Date(date.getFullYear(), date.getMonth(), date.getDate());
  let shiftStart: Date;
  let shiftEnd: Date;
  const shiftGap: number = 1; // Assuming _shiftGap is defined somewhere, specify its value here in milliseconds

  if (shift === 1) {
    shiftStart = new Date(day.getTime() + 5 * 60 * 60 * 1000);
    shiftEnd = new Date(shiftStart.getTime() + 8 * 60 * 60 * 1000 - shiftGap);
  } else if (shift === 2) {
    shiftStart = new Date(day.getTime() + 13 * 60 * 60 * 1000);
    shiftEnd = new Date(shiftStart.getTime() + 8 * 60 * 60 * 1000 - shiftGap);
  } else if (shift === 3) {
    shiftStart = new Date(day.getTime() + 21 * 60 * 60 * 1000);
    shiftEnd = new Date(shiftStart.getTime() + 8 * 60 * 60 * 1000 - shiftGap);
  } else {
    shiftStart = new Date(day.getTime() + 5 * 60 * 60 * 1000);
    shiftEnd = new Date(shiftStart.getTime() + 24 * 60 * 60 * 1000 - shiftGap);
  }

  return [shiftStart, shiftEnd];
}

function getSTLShiftDay(date: Date): Date {
  // Assuming getShiftTime is defined as shown previously
  const shiftDay = getShiftTime(date, 0);
  const shiftStart = shiftDay[0];
  const shiftEnd = shiftDay[1];

  if (date >= shiftStart && date <= shiftEnd) {
    return new Date(date.getFullYear(), date.getMonth(), date.getDate());
  } else {
    // To subtract one day from the date
    const previousDay = new Date(date);
    previousDay.setDate(date.getDate() - 1);
    return new Date(previousDay.getFullYear(), previousDay.getMonth(), previousDay.getDate());
  }
}

export function getSTLShiftMonth(date: Date): [Date, Date] {
  const day = new Date(date.getFullYear(), date.getMonth(), 1, 5, 0, 0); // Sets to first of the month at 05:00
  let start = new Date(day);

  // Specific adjustment for June 2019
  if (start.getMonth() === 5 && start.getFullYear() === 2019) {
    // Note: January = 0 in JS Date
    start = new Date(2019, 5, 25, 5, 0, 0); // Adjusting to June 25, 2019, at 05:00
  }

  // Calculating the end of the shift month
  const firstOfNextMonth = new Date(day.getFullYear(), day.getMonth() + 1, 1);
  const end = new Date(firstOfNextMonth.getTime() + 5 * 60 * 60 * 1000 - 1); // Adds 5 hours to the first of next month and subtracts 1 millisecond

  return [start, end];
}

export const AllClassId = ["1", "2", "3", "4", "5", "7", "8", "9", "10", "11", "12", "13", "14", "15", "16", "17", "16", "18", "19", "20", "21", "22", "23"];
