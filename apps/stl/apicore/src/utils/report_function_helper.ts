import { PrismaClient, Tolls } from "@prisma/client";
import { DailyReport, TollRecord } from "./response_helper";

export const LaneDirectionByShift = async (prisma: PrismaClient, sdate: Date, edate: Date, shiftName: string, shiftId: number) => {
  const tolls = await prisma.tolls.findMany({
    where: {
      AND: [
        // { VehicleId: { equals: vehicle_id } },
        { Time: { gte: sdate, lte: edate } },
        // { SublaneId: { equals: subLaneId } },
        { TollgateId: { equals: 2 } },
        {},
      ],
    },
  });

  const subLaneRecord = await prisma.subLaneMaps.findMany();

  const roadDirection = await prisma.roadDirections.findMany();

  if (tolls && subLaneRecord && roadDirection) {
    for (const s of subLaneRecord) {
      for (const l of roadDirection) {
        let directionId = l.Id;
        let sublaneId = s.Id;
        let roadDirection = l.Name ? l.Name : "";
        let tollRecords = tolls.filter((t) => t.RoadDirectionId === directionId && t.SublaneId === s.Id);
        console.log(l);
        console.log(tollRecords.length);
        if (tollRecords.length > 0) {
          let record = summaryByLaneDirection(prisma, tollRecords, shiftName, shiftId, directionId, roadDirection, sublaneId);
        }
      }
    }

    return "success";
  }
  return [];
};

export const summaryByLaneDirection = async (
  prisma: PrismaClient,
  tollRecords: Tolls[],
  shiftName: string,
  shiftId: number,
  laneDirectionId: number,
  laneDirectionName: string,
  subLaneId: number
) => {
  let record = new DailyReport();
  record.Shift = shiftName;
  record.ShiftId = shiftId;
  record.LaneDirection = laneDirectionName;
  record.LaneDirectionId = laneDirectionId;
  record.SubLaneId = subLaneId;
  record.Date = tollRecords[0].TollDate;
  record.Class1Count = await classSummaryCount(tollRecords, 1);
  record.Class1Ton = await classSummaryTon(tollRecords, 1);
  record.Class2Count = await classSummaryCount(tollRecords, 2);
  record.Class2Ton = await classSummaryTon(tollRecords, 2);
  record.Class3Count = await classSummaryCount(tollRecords, 3);
  record.Class3Ton = await classSummaryTon(tollRecords, 3);
  record.Class4Count = await classSummaryCount(tollRecords, 4);
  record.Class4Ton = await classSummaryTon(tollRecords, 4);
  record.Class5Count = await classSummaryCount(tollRecords, 5);
  record.Class5Ton = await classSummaryTon(tollRecords, 5);
  record.Class6Count = await classSummaryCount(tollRecords, 6);
  record.Class6Ton = await classSummaryTon(tollRecords, 6);
  record.Class7Count = await classSummaryCount(tollRecords, 7);
  record.Class7Ton = await classSummaryTon(tollRecords, 7);
  record.AllClassCarCount = tollRecords.length;
  record.AllClassAmount = await totalShiftAmount(tollRecords);
  let createRecord = await prisma.reportDailyCash.create({
    data: record,
  });
};

export const classSummaryCount = async (tolls: Tolls[], classId: number) => {
  let record = tolls.filter((t) => t.VehicleClassId === classId);
  if (record.length > 0) {
    return Number(record.length);
  }
  return 0;
};

export const classSummaryTon = async (tolls: Tolls[], classId: number) => {
  let record = tolls.filter((t) => t.VehicleClassId === classId);
  if (record.length > 0) {
    let totalton = record.reduce((a: any, b: any) => {
      return a + Number(b.Weight);
    });
    return Number(totalton);
  }
  return 0;
};

export const classSummaryAmount = async (tolls: Tolls[], classId: number) => {
  let record = tolls.filter((t) => t.VehicleClassId === classId);
  if (record.length > 0) {
    let totalAmount = record.reduce((a: any, b: any) => {
      return a + Number(b.TollFare);
    });
    return Number(totalAmount);
  }
  return 0;
};

// export const totalCarCount = async (tolls: Tolls[]) => {
//   let record = tolls.filter((t) => t.VehicleClassId === classId);
//   if (record.length > 0) {
//     let totalAmount = record.reduce((a: any, b: any) => {
//       return a + Number(b.TollFare);
//     });
//     return totalAmount;
//   }
//   return 0;
// };

export const totalShiftAmount = async (tolls: Tolls[]) => {
  if (tolls.length > 0) {
    let totalAmount = tolls.reduce((a: any, b: any) => {
      return a + Number(b.TollFare);
    });
    return Number(totalAmount);
  }
  return 0;
};
