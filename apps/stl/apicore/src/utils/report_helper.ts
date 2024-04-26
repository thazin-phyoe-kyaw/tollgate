import { Tolls } from "@generated/type-graphql";
import { TollRecord } from "./response_helper";
import { PrismaClient } from "@prisma/client";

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

export async function freePassDirectionReportaHelper(prisma: PrismaClient, start: Date, end: Date, date: Date, gate_Id: number) {
  const vehicleClasses = await prisma.vehicleClasses.findMany();
  const tolls = await prisma.tolls.findMany({
    where: {
      AND: [
        { Time: { gte: start, lte: end } },
        { TollDate: { equals: date } },
        // { TollgateId: { equals: gate_Id } },
        { IsFreePass: { equals: true } },
        // {SublaneId:{equals:sublane_id}}
      ],
    },
  });
  const groupedTolls: any = [];
  tolls.forEach((toll) => {
    const vehicleClass = vehicleClasses.find((vc) => vc.Id === toll.VehicleClassId);
    const vehicleClassName = vehicleClass ? vehicleClass.Name : "Unknown";
    groupedTolls.push({
      Direction: toll.RoadDirectionId === 1 ? "Up" : "Down",
      Name: vehicleClassName,
      Weight: toll.Weight,
    });
  });
  const groupedToll = groupedTolls.reduce((acc: any, curr: any) => {
    const key = curr.Name;
    if (!acc[key]) {
      acc[key] = { Name: curr.Name, Weight: 0, UpCount: 0, DownCount: 0, UpWeight: 0, DownWeight: 0 };
    }
    if (curr.Direction === "Up") {
      acc[key].UpWeight += +curr.Weight;
      acc[key].UpCount++;
    } else if (curr.Direction === "Down") {
      acc[key].DownWeight += +curr.Weight;
      acc[key].DownCount++;
    }
    acc[key].UpWeight = +acc[key].UpWeight.toFixed(2);
    acc[key].DownWeight = +acc[key].DownWeight.toFixed(2);
    acc[key].AllCount = acc[key].UpCount + acc[key].DownCount;
    acc[key].TotalWeight = acc[key].UpWeight + acc[key].DownWeight;

    return acc;
  }, {});
  const resultArray = Object.values(groupedToll);
  const allClassesTotal = Object.values(groupedToll).reduce(
    (acc: any, curr: any) => {
      acc.UpTotal += curr.UpCount;
      acc.DownTotal += curr.DownCount;
      acc.TotalCount += curr.AllCount;
      acc.TotalWeight += curr.TotalWeight;
      return acc;
    },
    { UpTotal: 0, DownTotal: 0, TotalCount: 0, TotalWeight: 0 }
  );

  return { toll_record: resultArray, count: allClassesTotal };
}

export async function TollgateIncomeReportaHelper(prisma: PrismaClient, start: Date, end: Date, date: Date, gate_Id: number, sublane_id: number) {
  const vehicleClasses = await prisma.vehicleClasses.findMany();
  console.log(sublane_id);
  const ss = sublane_id ? sublane_id : 1;
  console.log(ss, "sukd");
  const tolls = await prisma.tolls.findMany({
    where: {
      AND: [
        { Time: { gte: start, lte: end } },
        { TollDate: { equals: date } },
        { TollgateId: { equals: gate_Id } },
        { IsFreePass: { equals: false } },
        { SublaneId: { equals: ss } },
      ],
    },
  });

  const groupedToll = tolls.reduce((acc: any, curr: any) => {
    const vehicleClass = vehicleClasses.find((vc) => vc.Id === curr.VehicleClassId);
    const vehicleClassName = vehicleClass ? vehicleClass.Name : "Unknown";
    const key = vehicleClassName as string;

    if (!acc[key]) {
      acc[key] = {
        Name: vehicleClassName,
        Weight: 0,
        UpCount: 0,
        DownCount: 0,
        UpWeight: 0,
        DownWeight: 0,
        UpTollFare: 0,
        DownTollFare: 0,
        AllCount: 0,
        TotalTollFare: 0,
      };
    }

    if (curr.RoadDirectionId === 1) {
      acc[key].UpWeight += +curr.Weight;
      acc[key].UpTollFare += +curr.TollFare;
      acc[key].UpCount++;
    } else {
      acc[key].DownWeight += +curr.Weight;
      acc[key].DownTollFare += +curr.TollFare;
      acc[key].DownCount++;
    }

    acc[key].UpWeight = +acc[key].UpWeight.toFixed(2);
    acc[key].DownWeight = +acc[key].DownWeight.toFixed(2);
    acc[key].UpTollFare = +acc[key].UpTollFare.toFixed(2);
    acc[key].DownTollFare = +acc[key].DownTollFare.toFixed(2);
    acc[key].AllCount = acc[key].UpCount + acc[key].DownCount;
    acc[key].TotalTollFare = acc[key].UpTollFare + acc[key].DownTollFare;
    acc[key].TotalWeight = acc[key].UpWeight + acc[key].DownWeight;

    return acc;
  }, {});

  const resultArray = Object.values(groupedToll);
  const allClassesTotal = resultArray.reduce(
    (acc: any, curr: any) => {
      acc.UpTotal += curr.UpCount;
      acc.DownTotal += curr.DownCount;
      acc.TotalCount += curr.AllCount;
      acc.TotalWeight += curr.TotalWeight;
      acc.UpTotalTollFare += curr.UpTollFare;
      acc.DownTotalTollFare += curr.DownTollFare;
      acc.TotalTollFare += curr.TotalTollFare;
      return acc;
    },
    { UpTotal: 0, DownTotal: 0, TotalCount: 0, TotalWeight: 0, UpTotalTollFare: 0, DownTotalTollFare: 0, TotalTollFare: 0 }
  );
  return { toll_record: resultArray, total: allClassesTotal };
}

export async function TollgateWithLaneReportaHelper(prisma: PrismaClient, start: Date, end: Date, date: Date, gate_Id: number, sublane_id: number) {
  const lanes = await prisma.tollLanes.findMany();
  const tolls = await prisma.tolls.findMany({
    where: {
      Time: { gte: start, lte: end },
      TollDate: { equals: date },
      //TollgateId: { equals: gate_Id },
      //IsFreePass: { equals: false },
      // SublaneId: { equals: sublane_id },
    },
  });
  if (tolls) {
    const groupedTolls: any = tolls.reduce((acc: any, toll: any) => {
      const { TollLaneId, TollFare, IsFreePass } = toll;
      const laneId: number = parseInt(TollLaneId);
      const laneName = lanes.find((lane: any) => lane.Id === laneId)?.Name;
      const operatorName = tolls.find((toll: any) => toll.TollLaneId == laneId)?.LaneOperatorName;

      if (!laneName) {
        return acc;
      }
      if (!acc[laneName]) {
        acc[laneName] = { Count: 0, Fare: 0, FreePassCount: 0, operatorName: operatorName, IsFreePass };
      }
      acc[laneName].FreePassCount += IsFreePass ? 1 : 0;
      acc[laneName].Count++;
      acc[laneName].Fare += parseInt(TollFare);
      return acc;
    }, {});

    const result = Object.entries(groupedTolls).map(([TollLaneId, values]: [string, any]) => {
      const { Count, Fare, FreePassCount, operatorName, IsFreePass } = values;
      const laneId = parseInt(TollLaneId.split(" ")[1]);
      const laneName = lanes.find((lane: any) => lane.Id == laneId)?.Name;
      return { Name: laneName, Count, Fare, FreePassCount, operatorName, IsFreePass };
    });
    return result;
  }
  return [];
}

export const AllClassId = ["1", "2", "3", "4", "5", "7", "8", "9", "10", "11", "12", "13", "14", "15", "16", "17", "16", "18", "19", "20", "21", "22", "23"];
