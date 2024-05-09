import {
  Resolver,
  ArgsType,
  Field,
  Args,
  Query,
  Mutation,
  ID,
  Float,
  Int,
  Ctx,
  Arg,
  ObjectType,
  Authorized,
  InputType,
} from "type-graphql";
import bcrypt from "bcryptjs";
import {
  createAccessToken,
  createRefreshToken,
  verifyRefreshToken,
} from "../auth/auth_functions";
import { MyContext, Context } from "../interfaces";
import {
  getShiftTime,
  TollgateIncomeReportaHelper,
  TollgateWithLaneReportaHelper,
} from "../utils/report_helper";
import { PrismaClient, Tolls } from "@prisma/client";
import { Decimal } from "@prisma/client/runtime/library";
import { DailyShiftSummary } from "../utils/response_helper";
import { equals } from "class-validator";

const refreshCookieName = "cby";

@ArgsType()
export class LaneDetailReportArgs {
  @Field((type) => Date, { nullable: false })
  from_time!: Date;

  @Field((type) => Date, { nullable: false })
  to_time!: Date;

  @Field({ nullable: true })
  lane_Id?: number;

  @Field({ nullable: true })
  gate_Id?: number;

  @Field({ nullable: true })
  vehicle_Id?: string;
}

@ArgsType()
export class dalilyShiftSummaryReportArgs {
  @Field((type) => Date, { nullable: false })
  date!: Date;

  @Field((type) => Number, { nullable: false })
  lane_Id?: number;

  @Field((type) => Number, { nullable: false })
  shift_Id?: number;

  @Field((type) => Number, { nullable: false })
  sublane_Id?: number;

  @Field((type) => Number, { nullable: false })
  gate_Id?: number;
}

@ArgsType()
export class generatReportArgs {
  @Field((type) => Date, { nullable: false })
  date!: Date;
}

@ArgsType()
export class DailyReportArgs {
  @Field((type) => Date, { nullable: false })
  date!: Date;

  @Field({ nullable: false })
  lane_id?: number;

  @Field({ nullable: false })
  gate_id?: number | 0;

  @Field({ nullable: false })
  sublane_id: number | 0;

  @Field({ nullable: false })
  shift_id?: number | 0;
}

@ArgsType()
export class dalilyFreePassSummaryReportArgs {
  @Field((type) => Date, { nullable: false })
  date!: Date;

  // @Field((type) => Number, { nullable: false })
  // lane_Id?: number;

  // @Field((type) => Number, { nullable: false })
  // shift_Id?: number;

  // @Field((type) => Number, { nullable: false })
  // sublane_Id?: number;

  @Field((type) => Number, { nullable: false })
  gate_Id?: number;
}
@ArgsType()
export class dalilyTollgateIncomeReportArgs {
  @Field((type) => Date, { nullable: false })
  date!: Date;

  @Field((type) => Number, { nullable: true })
  sublane_Id?: number;

  @Field((type) => Number, { nullable: false })
  gate_Id?: number;
}

@ArgsType()
export class dalilyVehicleReportArgs {
  @Field((type) => Date, { nullable: false })
  date!: Date;

  @Field((type) => Number, { nullable: false })
  gate_Id?: number;
}

@ArgsType()
export class dailyTollgateIncomeReportArgs {
  @Field((type) => Date, { nullable: false })
  date!: Date;

  @Field((type) => Number, { nullable: false })
  sublane_Id?: number;

  @Field((type) => Number, { nullable: false })
  gate_Id?: number;
}

@ArgsType()
export class dalilyFreePassDirectionSummaryReportArgs {
  @Field((type) => Date, { nullable: false })
  date!: Date;

  // @Field((type) => Number, { nullable: false })
  // sublane_Id?: number;

  @Field((type) => Number, { nullable: false })
  gate_Id?: number;
}

@ArgsType()
export class dalilyLaneIncomeReportArgs {
  @Field((type) => Date, { nullable: false })
  date!: Date;

  @Field((type) => Number, { nullable: false })
  gate_Id?: number;

  @Field((type) => Number, { nullable: false })
  shift_Id?: number;
}

@ArgsType()
export class vehicleClassChangeReportArgs {
  @Field((type) => Date, { nullable: false })
  date!: Date;

  @Field((type) => Number, { nullable: false })
  gate_Id?: number;
}



@ObjectType()
export class SignInResponse {
  @Field({ nullable: true })
  accessToken?: string;
}

@ObjectType()
export class TollRecords {
  @Field((type) => [TollRecord])
  toll_record!: TollRecord[];
}
@ObjectType()
export class FreePassResponse {
  @Field((type) => [FreePassRecord])
  toll_record!: FreePassRecord[];
}

@ObjectType()
export class FreePassRecord {
  @Field((type) => String, { nullable: false })
  Id!: string;

  @Field((type) => String, { nullable: false })
  Name!: string;

  @Field((type) => Number, { nullable: false })
  Count!: number;
}
@ObjectType()
export class FreePassDirectionCount {
  @Field(() => Int)
  UpTotal!: number;

  @Field(() => Int)
  DownTotal!: number;

  @Field(() => Int)
  TotalCount!: number;

  @Field(() => Int)
  TotalWeight!: number;
}

@ObjectType()
export class TollgateIncome {
  @Field(() => Int)
  UpTotal!: number;

  @Field(() => Int)
  DownTotal!: number;

  @Field(() => Int)
  TotalCount!: number;

  @Field(() => Int)
  TotalWeight!: number;

  @Field(() => Int)
  UpTotalTollFare!: number;

  @Field(() => Int)
  DownTotalTollFare!: number;

  @Field(() => Int)
  TotalTollFare!: number;
}

@ObjectType()
export class FreePassDirectionResponse {
  @Field(() => [FreePassDirectionRecord])
  toll_record!: FreePassDirectionRecord[];

  @Field(() => FreePassDirectionCount)
  count: FreePassDirectionCount;
}
@ObjectType()
export class TollgateIncomeResponse {
  @Field(() => [TollgateIncomeRecord])
  toll_record!: TollgateIncomeRecord[];

  @Field(() => TollgateIncome)
  total: TollgateIncome;
}

@ObjectType()
export class TollLaneResponse {
  @Field(() => [TollLaneRecord])
  toll_record!: TollLaneRecord[];
}

@ObjectType()
export class LaneIncome {
  @Field(() => String)
  Name!: string;

  @Field(() => String)
  OperatorName!: string;

  @Field(() => Number)
  Fare!: number;

  @Field(() => Number)
  TollLaneId!: number;
}

@ObjectType()
export class LaneIncomeResponse {
  @Field(() => [LaneIncome])
  toll_record!: LaneIncome[];
}



@ObjectType()
class VehcileClassChangeRecord {
  @Field(() => Date)
  Time!: Date;

  @Field(() => String)
  PlateNo!: string;

  @Field(() => String)
  FromClass!: string;

  @Field(() => String)
  ToClass!: string;

  @Field(() => String)
  Name!: string;
}

@ObjectType()
export class VehcileClassChangeResponse {
  @Field((type) => [VehcileClassChangeRecord])
  toll_record!: VehcileClassChangeRecord[];
}

@ObjectType()
export class TollLaneRecord {
  @Field(() => String)
  Name!: string;

  @Field(() => Int)
  Count!: number;

  @Field(() => Int)
  Fare!: number;

  @Field(() => Int)
  FreePassCount!: number;

  @Field(() => String)
  operatorName!: string;

  @Field(() => Boolean)
  IsFreePass!: boolean;
}

@ObjectType()
export class TollgateIncomeRecord {
  @Field(() => String)
  Name!: string;

  @Field(() => Int)
  UpCount!: number;

  @Field(() => Int)
  DownCount!: number;

  @Field(() => Int)
  Weight!: number;

  @Field(() => Int)
  UpWeight!: number;

  @Field(() => Int)
  DownWeight!: number;

  @Field(() => Int)
  UpTollFare!: number;

  @Field(() => Int)
  DownTollFare!: number;

  @Field(() => Int)
  AllCount!: number;

  @Field(() => Int)
  TotalWeight!: number;
}

@ObjectType()
export class FreePassDirectionRecord {
  @Field(() => String)
  Name!: string;

  @Field(() => Int)
  UpCount!: number;

  @Field(() => Int)
  DownCount!: number;

  @Field(() => Int)
  Weight!: number;

  @Field(() => Int)
  UpWeight!: number;

  @Field(() => Int)
  DownWeight!: number;

  @Field(() => Int)
  AllCount!: number;

  @Field(() => Int)
  TotalWeight!: number;
}

@ObjectType()
export class TollgateIncomeSummaryReportResponse {
  @Field(() => TollgateIncomeResponse)
  shift1: TollgateIncomeResponse;

  @Field(() => TollgateIncomeResponse)
  shift2: TollgateIncomeResponse;

  @Field(() => TollgateIncomeResponse)
  shift3: TollgateIncomeResponse;
}

@ObjectType()
export class TollgateWithLaneSummaryReportResponse {
  @Field(() => TollLaneResponse)
  shift1: TollLaneResponse;

  @Field(() => TollLaneResponse)
  shift2: TollLaneResponse;

  @Field(() => TollLaneResponse)
  shift3: TollLaneResponse;
}

@ObjectType()
export class DailyFreePassDirectionSummaryReportResponse {
  @Field(() => FreePassDirectionResponse)
  shift1: FreePassDirectionResponse;

  @Field(() => FreePassDirectionResponse)
  shift2: FreePassDirectionResponse;

  @Field(() => FreePassDirectionResponse)
  shift3: FreePassDirectionResponse;
}

@ObjectType()
export class TollRecord {
  @Field((type) => String, { nullable: false })
  Id!: string;

  @Field((type) => String, { nullable: false })
  VehicleId!: string;

  // @Field((type) => String, { nullable: false })
  // NumberPlate!: string;

  @Field((type) => Number, { nullable: false })
  VehicleClassId!: number;

  @Field((type) => String, { nullable: false })
  VehicleClassCode!: string;

  @Field((type) => String, { nullable: false })
  ANPR!: string;

  @Field((type) => Number, { nullable: false })
  TollLaneId!: number;

  @Field((type) => Boolean, { nullable: false })
  IsWeightingScaleLane!: boolean;

  @Field((type) => Number, { nullable: false })
  TollgateId!: number;

  @Field((type) => Number, { nullable: false })
  RoadDirectionId!: number;

  @Field((type) => Number, { nullable: false })
  TollFare!: number;

  @Field((type) => Number, { nullable: false })
  ExtraCharge!: number;

  @Field((type) => Number, { nullable: false })
  OverWeightCharge!: number;

  @Field((type) => Number, { nullable: false })
  OverWeightExtraCharge!: number;

  @Field((type) => Number, { nullable: false })
  Weight!: number;

  @Field((type) => Number, { nullable: false })
  ExtraWeight!: number;

  @Field((type) => Boolean, { nullable: false })
  IsSpecialVehicle!: boolean;

  @Field((type) => Boolean, { nullable: false })
  IsFreePass!: boolean;

  @Field((type) => Boolean, { nullable: false })
  FreePassId!: boolean;

  @Field((type) => Boolean, { nullable: false })
  IsUnloadedVehicle!: boolean;

  @Field((type) => Date, { nullable: false })
  TollDate!: Date | null;

  @Field((type) => Date, { nullable: false })
  Time!: Date | null;

  @Field((type) => String, { nullable: false })
  LaneOperatorId!: string;

  @Field((type) => String, { nullable: false })
  LaneOperatorName!: string;

  @Field((type) => String, { nullable: false })
  SlipNumber!: string;

  @Field((type) => Number, { nullable: false })
  SublaneId!: number;
}

@ArgsType()
export class ShiftSummaryArgs {
  @Field((type) => Date, { nullable: false })
  date!: Date;

  @Field({ nullable: true })
  sublane_id?: number;
}

@ObjectType()
export class ShiftSummaryResponse {
  @Field((type) => [ShiftSummaryRecord])
  record!: ShiftSummaryRecord[];
}

@ObjectType()
export class ShiftSummaryRecord {
  @Field((type) => String, { nullable: false })
  Shift!: string;

  @Field((type) => String, { nullable: false })
  Class!: string;

  @Field((type) => Number, { nullable: false })
  LoadedCount!: number;

  @Field((type) => Number, { nullable: false })
  UnloadedCount!: number;

  @Field((type) => Number, { nullable: false })
  LoadedFare!: number;

  @Field((type) => Number, { nullable: false })
  UnLoadedFare!: number;

  @Field((type) => Number, { nullable: false })
  TotalCount!: number;

  @Field((type) => Number, { nullable: false })
  TotalFare!: number;

  @Field((type) => Date, { nullable: false })
  Date!: Date;

  @Field((type) => Number, { nullable: false })
  SubLaneId!: number;

  @Field((type) => Number, { nullable: false })
  ShiftId!: number;

  @Field((type) => Number, { nullable: false })
  LaneId!: number;

  @Field((type) => String, { nullable: false })
  LaneName!: string;
}

@ObjectType()
export class DailyReport {
  @Field((type) => String, { nullable: false })
  Shift!: string;

  @Field((type) => String, { nullable: false })
  LaneDirection!: string;

  @Field((type) => Number, { nullable: false })
  Class1Count!: number;

  @Field((type) => Number, { nullable: false })
  Class1TonCount!: number;

  @Field((type) => String, { nullable: false })
  Class1Amount!: string;
}

@ObjectType()
export class VehicleReport {
  @Field(() => String, { nullable: false })
  NumberPlate!: string;
}

@ObjectType()
export class DailyVehicleReportResponse {
  @Field(() => [VehicleReport])
  tolls!: VehicleReport[];
}

@Resolver()
class ReportResolver {
  @Query(() => String)
  greet(): String {
    return "Hello!";
  }

  @Query((returns) => TollRecords)
  async getLaneDetailRecord(
    @Ctx() { req, res, prisma }: Context,
    @Args()
    { from_time, to_time, lane_Id, gate_Id, vehicle_Id }: LaneDetailReportArgs
  ): Promise<TollRecords | any> {
    try {
      var today = new Date();
      today.setHours(0, 0, 0, 0);

      const tollLaneRecord = await prisma.tolls.findMany({
        where: {
          AND: [
            // { VehicleId: { equals: vehicle_id } },
            { Time: { gte: from_time, lte: to_time } },
            { TollLaneId: { equals: lane_Id } },
            { VehicleId: { equals: vehicle_Id } },
            { TollgateId: { equals: gate_Id } },
          ],
        },
        orderBy: {
          Time: "desc",
        },
      });
      if (tollLaneRecord) {
        let tollrecord = new TollRecords();
        return tollLaneRecord;
      }
    } catch {
      return [];
    }
  }

  @Query((returns) => ShiftSummaryResponse)
  async getDailyShiftSummary(
    @Ctx() { req, res, prisma }: Context,
    @Args()
    {
      date,
      shift_Id,
      lane_Id,
      sublane_Id,
      gate_Id,
    }: dalilyShiftSummaryReportArgs
  ): Promise<ShiftSummaryResponse | any> {
    try {
      let shift1 = getShiftTime(date, 1);
      let shift2 = getShiftTime(date, 2);
      let shift3 = getShiftTime(date, 3);
      let shiftSummary = new ShiftSummaryResponse();
      let data: any = [];
      if (shift_Id == 1 || shift_Id == 4) {
        let shift1_record = await this.LaneTollListForReport(
          prisma,
          shift1[0],
          shift1[1],
          "Shift 1",
          1,
          lane_Id ?? 0,
          sublane_Id ?? 0,
          gate_Id ?? 0
        );
        if (shift1_record.length > 0) {
          shift1_record.forEach((s) => {
            data.push(s);
          });
        }
      }
      if (shift_Id == 2 || shift_Id == 4) {
        let shift2_record = await this.LaneTollListForReport(
          prisma,
          shift2[0],
          shift2[1],
          "Shift 2",
          2,
          lane_Id ?? 0,
          sublane_Id ?? 0,
          gate_Id ?? 0
        );
        if (shift2_record.length > 0) {
          shift2_record.forEach((s) => {
            data.push(s);
          });
        }
      }
      if (shift_Id == 3 || shift_Id == 4) {
        let shift3_record = await this.LaneTollListForReport(
          prisma,
          shift3[0],
          shift3[1],
          "Shift 3",
          3,
          lane_Id ?? 0,
          sublane_Id ?? 0,
          gate_Id ?? 0
        );
        if (shift3_record.length > 0) {
          shift3_record.forEach((s) => {
            data.push(s);
          });
        }
      }

      shiftSummary.record = data;

      return shiftSummary;
    } catch {
      return [];
    }
  }

  @Query((returns) => FreePassResponse)
  async getFreePassSummary(
    @Ctx() { req, res, prisma }: Context,
    @Args() { date, gate_Id }: dalilyFreePassSummaryReportArgs
  ): Promise<ShiftSummaryResponse | any> {
    try {
      // let shift = getShiftTime(date, shift_Id ?? 1);

      let freePass = await prisma.freePassTypes.findMany();
      const tolls = await prisma.tolls.findMany({
        where: {
          AND: [
            // { Time: { gte: shift[0], lte: shift[1] } },
            { TollDate: { equals: date } },
            { TollgateId: { equals: gate_Id } },
            // { TollLaneId: { equals: lane_Id } },
            // { SublaneId: { equals: sublane_Id } },
            { IsFreePass: { equals: true } },
          ],
        },
      });
      const tollRecords: { Id: number; Name: string; Count: number }[] = [];
      tolls.forEach((toll) => {
        const matchedFreePass = freePass.find(
          (fp) => fp.Id === toll.FreePassId
        );
        if (matchedFreePass) {
          const existingPassIndex = tollRecords.findIndex(
            (item) => item.Id === matchedFreePass.Id
          );
          if (existingPassIndex !== -1) {
            tollRecords[existingPassIndex].Count++;
          } else {
            tollRecords.push({
              Id: matchedFreePass.Id,
              Name: matchedFreePass.Name ?? "",
              Count: 1,
            });
          }
        }
      });
      console.log(tollRecords, "RECORDS");
      return { toll_record: tollRecords };
    } catch {
      return [];
    }
  }

  @Query((returns) => DailyFreePassDirectionSummaryReportResponse)
  async getFreePassDirectionSummary(
    @Ctx() { prisma }: Context,
    @Args() { date, gate_Id }: dalilyFreePassDirectionSummaryReportArgs
  ): Promise<DailyFreePassDirectionSummaryReportResponse | any> {
    try {
      let shift1 = getShiftTime(date, 1);
      let shift2 = getShiftTime(date, 2);
      let shift3 = getShiftTime(date, 3);

      const shift_1 = await this.freePassDirectionReportaHelper(
        prisma,
        shift1[0],
        shift1[1],
        date,
        gate_Id ? gate_Id : 2
      );
      const shift_2 = await this.freePassDirectionReportaHelper(
        prisma,
        shift2[0],
        shift2[1],
        date,
        gate_Id ? gate_Id : 2
      );
      const shift_3 = await this.freePassDirectionReportaHelper(
        prisma,
        shift3[0],
        shift3[1],
        date,
        gate_Id ? gate_Id : 2
      );
      return {
        shift1: shift_1,
        shift2: shift_2,
        shift3: shift_3,
      };
    } catch {
      return [];
    }
  }

  @Query((returns) => TollgateIncomeSummaryReportResponse)
  async getDailyTollgateIncomeSummary(
    @Ctx() { prisma }: Context,
    @Args() { date, sublane_Id, gate_Id }: dalilyTollgateIncomeReportArgs
  ): Promise<TollgateIncomeSummaryReportResponse | any> {
    try {
      let shift1 = getShiftTime(date, 1);
      let shift2 = getShiftTime(date, 2);
      let shift3 = getShiftTime(date, 3);
      const shift_1 = await TollgateIncomeReportaHelper(
        prisma,
        shift1[0],
        shift1[1],
        date,
        gate_Id ? gate_Id : 2,
        sublane_Id ? sublane_Id : 1
      );

      const shift_2 = await TollgateIncomeReportaHelper(
        prisma,
        shift2[0],
        shift2[1],
        date,
        gate_Id ? gate_Id : 2,
        sublane_Id ? sublane_Id : 1
      );
      const shift_3 = await TollgateIncomeReportaHelper(
        prisma,
        shift3[0],
        shift3[1],
        date,
        gate_Id ? gate_Id : 2,
        sublane_Id ? sublane_Id : 1
      );

      return {
        shift1: shift_1,
        shift2: shift_2,
        shift3: shift_3,
      };
    } catch {
      return [];
    }
  }

  @Query((returns) => TollgateWithLaneSummaryReportResponse)
  async getDailyTollgateWithLaneSummary(
    @Ctx() { prisma }: Context,
    @Args() { date, sublane_Id, gate_Id }: dalilyTollgateIncomeReportArgs
  ): Promise<TollgateWithLaneSummaryReportResponse | any> {
    try {
      let shift1 = getShiftTime(date, 1);
      let shift2 = getShiftTime(date, 2);
      let shift3 = getShiftTime(date, 3);

      const shift_1 = await TollgateWithLaneReportaHelper(
        prisma,
        shift1[0],
        shift1[1],
        date,
        gate_Id ? gate_Id : 2,
        sublane_Id ? sublane_Id : 1
      );
      const shift_2 = await TollgateWithLaneReportaHelper(
        prisma,
        shift2[0],
        shift2[1],
        date,
        gate_Id ? gate_Id : 2,
        sublane_Id ? sublane_Id : 1
      );
      const shift_3 = await TollgateWithLaneReportaHelper(
        prisma,
        shift3[0],
        shift3[1],
        date,
        gate_Id ? gate_Id : 2,
        sublane_Id ? sublane_Id : 1
      );

      return {
        shift1: { toll_record: shift_1 || [] },
        shift2: { toll_record: shift_2 || [] },
        shift3: { toll_record: shift_3 || [] },
      };
    } catch {
      return [];
    }
  }

  @Query((returns) => LaneIncomeResponse)
  async getDailyLaneIncomeSummary(
    @Ctx() { prisma }: Context,
    @Args() { date, gate_Id, shift_Id }: dalilyLaneIncomeReportArgs
  ): Promise<LaneIncomeResponse | any> {
    try {
      let shift = getShiftTime(date, shift_Id ?? 1);

      const tolls = await prisma.tolls.findMany({
        where: {
          AND: [
            { Time: { gte: shift[0], lte: shift[1] } },
            { TollgateId: { equals: gate_Id } },
          ],
        },
      });

      const lanes = await prisma.tollLanes.findMany();

      const mappedTolls = tolls.reduce(
        (
          acc: {
            TollLaneId: number;
            Name: string | null;
            OperatorName: string | null;
            Fare: any;
          }[],
          toll
        ) => {
          const lane = lanes.find((l) => l.Id === toll.TollLaneId);
          if (!lane) return acc;
          const existingToll = acc.find(
            (t) => t.TollLaneId === toll.TollLaneId && t.Name === lane.Name
          );
          if (existingToll) {
            existingToll.Fare += +toll.TollFare;
          } else {
            acc.push({
              TollLaneId: toll.TollLaneId,
              Name: lane.Name,
              OperatorName: toll.LaneOperatorName,
              Fare: +toll.TollFare,
            });
          }
          return acc;
        },
        []
      );

      return { toll_record: mappedTolls || [] };
    } catch {
      return [];
    }
  }

  @Mutation((returns) => String)
  async generateDailyShiftSummaryReport(
    @Ctx() { req, res, prisma }: Context,
    @Args()
    { date }: generatReportArgs
  ): Promise<String | null> {
    try {
      var today = new Date();
      today.setHours(0, 0, 0, 0);
      var redemption_amount = 0;
      let shift1 = getShiftTime(date, 1);
      let shift2 = getShiftTime(date, 2);
      let shift3 = getShiftTime(date, 3);
      const stime = shift1[0];
      const etime = shift1[1];

      let shift1_record = await this.LaneTollList(
        prisma,
        shift1[0],
        shift1[1],
        "Shift 1",
        1
      );
      let shift2_record = await this.LaneTollList(
        prisma,
        shift2[0],
        shift2[1],
        "Shift 2",
        2
      );
      let shift3_record = await this.LaneTollList(
        prisma,
        shift3[0],
        shift3[1],
        "Shift 3",
        3
      );
      return "success";
    } catch {
      console.log("error");
    }

    return null;
  }

  @Query((returns) => DailyVehicleReportResponse)
  async getDailyVehicleReport(
    @Ctx() { prisma }: Context,
    @Args() { date, gate_Id }: dalilyVehicleReportArgs
  ): Promise<DailyVehicleReportResponse | any> {
    try {
      const vehicles = await prisma.tolls.findMany({
        where: {
          AND: [
            { TollDate: { equals: date } },
            { TollgateId: { equals: gate_Id } },
          ],
        },
        select: {
          NumberPlate: true,
        },
      });

      return { tolls: vehicles };
    } catch {
      return [];
    }
  }


  @Query((returns) => VehcileClassChangeResponse)
  async getDailyVehicleClassChangeReport(
    @Ctx() { prisma }: Context,
    @Args() { date, gate_Id }: vehicleClassChangeReportArgs
  ): Promise<VehcileClassChangeResponse | any> {
    const nextDay = new Date(date);
    nextDay.setDate(date.getDate() + 1);
    const nextDate = nextDay.toISOString();
  
    try {
      const tolls = await prisma.userLogs.findMany({
        where: {
          AND: [
            { Time: { gte: date, lte: nextDate } },
            { TollgateId: { equals: gate_Id } },
            { Note: { not: null } }
          ],
        },
        select: {
          Note: true,
          LaneOperatorId: true,
          Time:true
        },
      });

      const op = await prisma.laneOperators.findMany({
        select: {
          Name: true,
          Id: true
        }
      });
  
      const notes = tolls.map(note => {
        const nameObj = op.find(name => name.Id === note.LaneOperatorId);
        const name = nameObj ? nameObj.Name : 'Unknown';
        return { Note: note.Note, Name: name ,Time:note.Time};
      });

      
      const modifiedNotes = notes
      .map(note => ({
        Note: note.Note,
        Name: note.Name,
        Time:note.Time,
        Parts: note.Note?.split(',') || []
      }))
      .filter(note => note.Parts.length >= 3)
      .map(note => {
        const PlateNo = note.Parts[0];
        const fromTo = note.Parts[2].split('->').map(val => val.trim());
        const FromClass = fromTo[0];
        const ToClass = fromTo[1];
        return {Time:note.Time, Name: note.Name, PlateNo, FromClass, ToClass };
      });
  
      return {toll_record:modifiedNotes}
    } catch (error) {
      console.error(error);
      return []; 
    }
  }
  
  @Mutation((returns) => String)
  async generateDailyReport(
    @Ctx() { req, res, prisma }: Context,
    @Args()
    { date }: generatReportArgs
  ): Promise<String | null> {
    try {
      var today = new Date();
      today.setHours(0, 0, 0, 0);
      var redemption_amount = 0;
      let shift1 = getShiftTime(date, 1);
      let shift2 = getShiftTime(date, 2);
      let shift3 = getShiftTime(date, 3);
      const stime = shift1[0];
      const etime = shift1[1];

      let shift1_record = await this.LaneTollList(
        prisma,
        shift1[0],
        shift1[1],
        "Shift 1",
        1
      );
      let shift2_record = await this.LaneTollList(
        prisma,
        shift2[0],
        shift2[1],
        "Shift 2",
        2
      );
      let shift3_record = await this.LaneTollList(
        prisma,
        shift3[0],
        shift3[1],
        "Shift 3",
        3
      );
      return "success";
    } catch {
      console.log("error");
    }

    return null;
  }

  LaneTollList = async (
    prisma: PrismaClient,
    sdate: Date,
    edate: Date,
    shiftName: string,
    shiftId: number
  ) => {
    const tolls = await prisma.tolls.findMany({
      where: {
        AND: [
          // { VehicleId: { equals: vehicle_id } },
          { Time: { gte: sdate, lte: edate } },
          // { SublaneId: { equals: subLaneId } },
          { TollgateId: { equals: 2 } },
        ],
      },
    });

    const tollLanes = await prisma.tollLanes.findMany({
      where: {
        TollgateId: { equals: 2 },
      },
    });

    if (tolls && tollLanes) {
      for (const l of tollLanes) {
        let laneId = l.Id;
        let laneName = l.Name ? l.Name : "";
        let tollbyLane = tolls.filter((t: any) => t.TollLaneId === laneId);
        if (tollbyLane.length > 0) {
          let list = await this.LaneShiftSummary(
            tollbyLane,
            shiftName,
            shiftId,
            laneId,
            laneName
          );
          if (list) {
            let reportRecord = await prisma.reportShiftSummary.createMany({
              data: list,
            });
          }
        }
      }

      return "success";
    }
    return [];
  };

  LaneTollListForReport = async (
    prisma: PrismaClient,
    sdate: Date,
    edate: Date,
    shiftName: string,
    shiftId: number,
    laneId: number,
    sublaneId: number,
    gateId: number
  ) => {
    const tolls = await prisma.tolls.findMany({
      where: {
        AND: [
          // { VehicleId: { equals: vehicle_id } },
          { Time: { gte: sdate, lte: edate } },
          // { SublaneId: { equals: subLaneId } },
          { TollgateId: { equals: gateId } },
          { TollLaneId: { equals: laneId } },
        ],
      },
    });
    if (sublaneId > 0) {
      tolls.filter((t) => t.SublaneId === sublaneId);
    }

    const tollLanes = await prisma.tollLanes.findFirst({
      where: {
        Id: { equals: laneId },
        TollgateId: { equals: 2 },
      },
    });
    if (tolls.length > 0 && tollLanes) {
      console.log("If data has");
      let list = await this.LaneShiftSummaryReport(
        tolls,
        shiftName,
        shiftId,
        laneId,
        tollLanes?.Name ?? ""
      );
      if (list) {
        return list;
      }
    }
    return [];
  };

  LaneShiftSummary = async (
    tolls: Tolls[],
    ShiftName: String,
    ShiftId: Number,
    LaneId: Number,
    LaneName: String
  ) => {
    console.log("--In function");
    try {
      // interface ShiftSummary {
      //   Shift: string;
      //   Class: string;
      //   LoadedCount: number;
      //   UnloadedCount: number;
      //   LoadedFare: number;
      //   UnLoadedFare: number;
      //   TotalFare: number;
      //   TotalCount: number;
      //   Date: Date;
      //   SubLaneId: number;
      //   ShiftId: number;
      //   LaneId: number;
      //   LaneName: string;
      // }
      const reducer = (map: ShiftSummaryRecord[], d: any) => {
        let itemName = d.VehicleClassCode;
        if (map[itemName]) {
          let a = map[itemName];
          a.Shift = ShiftName.toString();
          a.Class = d.VehicleClassCode;
          a.LoadedCount += !d.IsUnloadedVehicle ? 1 : 0;
          a.UnloadedCount += d.IsUnloadedVehicle ? 1 : 0;
          a.LoadedFare += !d.IsUnloadedVehicle ? Number(d.TollFare) : 0;
          a.UnLoadedFare += d.IsUnloadedVehicle ? Number(d.TollFare) : 0;
          a.TotalFare += Number(d.TollFare);
          a.TotalCount += 1;
          a.Date = d.TollDate;
          a.SubLaneId = d.SublaneId;
          a.ShiftId = Number(ShiftId);
          a.LaneId = d.TollLaneId;
          a.LaneName = LaneName.toString();
        } else {
          let itemName = d.VehicleClassCode;
          map[itemName] = {
            Shift: ShiftName.toString(),
            Class: d.VehicleClassCode,
            LoadedCount: !d.IsUnloadedVehicle ? 1 : 0,
            UnloadedCount: d.IsUnloadedVehicle ? 1 : 0,
            LoadedFare: !d.IsUnloadedVehicle ? Number(d.TollFare) : 0,
            UnLoadedFare: d.IsUnloadedVehicle ? Number(d.TollFare) : 0,
            TotalFare: Number(d.TollFare),
            TotalCount: 1,
            Date: d.TollDate,
            SubLaneId: d.SublaneId,
            ShiftId: Number(ShiftId),
            LaneId: d.TollLaneId,
            LaneName: LaneName.toString(),
          };
        }
        return map;
      };

      let list = tolls.reduce(reducer, []);
      let filteredArr = list.filter((obj) => Object.keys(obj).length > 0);

      return filteredArr;
    } catch {
      return null;
    }
  };

  LaneShiftSummaryReport = async (
    tolls: Tolls[],
    ShiftName: String,
    ShiftId: Number,
    LaneId: Number,
    LaneName: String
  ) => {
    console.log("--In function");
    try {
      const reducer = (map: DailyShiftSummary[], d: any) => {
        let itemName = d.VehicleClassCode;
        if (map[itemName]) {
          let a = map[itemName];
          a.Shift = ShiftName.toString();
          a.Class = d.VehicleClassCode;
          a.LoadedCount += d.IsUnloadedVehicle ? 1 : 0;
          a.UnloadedCount += !d.IsUnloadedVehicle ? 1 : 0;
          a.LoadedFare += d.IsUnloadedVehicle ? Number(d.TollFare) : 0;
          a.UnLoadedFare += !d.IsUnloadedVehicle ? Number(d.TollFare) : 0;
          a.TotalFare += Number(d.TollFare);
          a.TotalCount += 1;
          a.Date = d.TollDate;
          a.SubLaneId = d.SublaneId;
          a.ShiftId = Number(ShiftId);
          a.LaneId = d.TollLaneId;
          a.LaneName = LaneName.toString();
        } else {
          let itemName = d.VehicleClassCode;
          map[itemName] = {
            Shift: ShiftName.toString(),
            Class: d.VehicleClassCode,
            LoadedCount: !d.IsUnloadedVehicle ? 1 : 0,
            UnloadedCount: d.IsUnloadedVehicle ? 1 : 0,
            LoadedFare: d.IsUnloadedVehicle ? Number(d.TollFare) : 0,
            UnLoadedFare: !d.IsUnloadedVehicle ? Number(d.TollFare) : 0,
            TotalFare: Number(d.TollFare),
            TotalCount: 1,
            Date: d.TollDate,
            SubLaneId: d.SublaneId,
            ShiftId: Number(ShiftId),
            LaneId: d.TollLaneId,
            LaneName: LaneName.toString(),
          };
        }
        return map;
      };

      let list = tolls.reduce(reducer, []);
      let filteredArr = list.filter((obj) => Object.keys(obj).length > 0);
      return filteredArr;
    } catch {
      return null;
    }
  };
  freePassDirectionReportaHelper = async (
    prisma: PrismaClient,
    start: Date,
    end: Date,
    date: Date,
    gate_Id: number
  ) => {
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
      const vehicleClass = vehicleClasses.find(
        (vc) => vc.Id === toll.VehicleClassId
      );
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
        acc[key] = {
          Name: curr.Name,
          Weight: 0,
          UpCount: 0,
          DownCount: 0,
          UpWeight: 0,
          DownWeight: 0,
        };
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
        acc.TotalWeight += curr.Weight;
        return acc;
      },
      { UpTotal: 0, DownTotal: 0, TotalCount: 0, TotalWeight: 0 }
    );

    return { toll_record: resultArray, count: allClassesTotal };
  };
}

export default ReportResolver;
