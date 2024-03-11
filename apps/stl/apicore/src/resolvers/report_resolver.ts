import { Resolver, ArgsType, Field, Args, Query, Mutation, ID, Float, Int, Ctx, Arg, ObjectType, Authorized, InputType } from "type-graphql";
import bcrypt from "bcryptjs";
import { createAccessToken, createRefreshToken, verifyRefreshToken } from "../auth/auth_functions";
import { MyContext, Context } from "../interfaces";
import { getShiftTime } from "../utils/report_helper";
import { PrismaClient, Tolls } from "@prisma/client";
import { Decimal } from "@prisma/client/runtime/library";
import { DailyShiftSummary } from "../utils/response_helper";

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

@ObjectType()
export class SignInResponse {
  @Field({ nullable: true })
  accessToken?: string;

  // @Field({ nullable: true })
  // user?: User;
}

@ObjectType()
export class TollRecords {
  @Field((type) => [TollRecord])
  toll_record!: TollRecord[];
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
export class ShiftSummaryRecord {
  @Field((type) => String, { nullable: false })
  Shift!: string;

  @Field((type) => String, { nullable: false })
  Class!: string;

  @Field((type) => Number, { nullable: false })
  LoadedCount!: number;

  @Field((type) => Number, { nullable: false })
  UnloadedCount!: number;

  @Field((type) => String, { nullable: false })
  LoadedFare!: string;

  @Field((type) => Number, { nullable: false })
  UnloadedFare!: number;

  @Field((type) => Number, { nullable: false })
  TotalCount!: number;

  @Field((type) => Number, { nullable: false })
  TotalFare!: number;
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

@Resolver()
class ReportResolver {
  @Query(() => String)
  greet(): String {
    return "Hello!";
  }

  @Query((returns) => TollRecords)
  async getLaneDetailRecord(
    @Ctx() { req, res, prisma }: Context,
    @Args() { from_time, to_time, lane_Id, gate_Id, vehicle_Id }: LaneDetailReportArgs
  ): Promise<TollRecords | any> {
    try {
      var today = new Date();
      today.setHours(0, 0, 0, 0);
      console.log(from_time);
      console.log(to_time);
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
      console.log(tollLaneRecord);
      if (tollLaneRecord) {
        let tollrecord = new TollRecords();
        return tollLaneRecord;
      }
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

      let shift1_record = await this.LaneTollList(prisma, shift1[0], shift1[1], "Shift 1", 1);
      let shift2_record = await this.LaneTollList(prisma, shift2[0], shift2[1], "Shift 2", 2);
      let shift3_record = await this.LaneTollList(prisma, shift3[0], shift3[1], "Shift 3", 3);
      return "success";
    } catch {
      console.log("error");
    }

    return null;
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

      let shift1_record = await this.LaneTollList(prisma, shift1[0], shift1[1], "Shift 1", 1);
      let shift2_record = await this.LaneTollList(prisma, shift2[0], shift2[1], "Shift 2", 2);
      let shift3_record = await this.LaneTollList(prisma, shift3[0], shift3[1], "Shift 3", 3);
      return "success";
    } catch {
      console.log("error");
    }

    return null;
  }

  LaneTollList = async (prisma: PrismaClient, sdate: Date, edate: Date, shiftName: string, shiftId: number) => {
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
        let tollbyLane = tolls.filter((t) => t.TollLaneId === laneId);
        console.log(l);
        console.log(tollbyLane.length);
        if (tollbyLane.length > 0) {
          let list = await this.LaneShiftSummary(tollbyLane, shiftName, shiftId, laneId, laneName);
          if (list) {
            console.log("--in data save");
            let reportRecord = await prisma.reportShiftSummary.createMany({
              data: list,
            });
            console.log(reportRecord);
          }
        }
      }

      return "success";
    }
    return [];
  };

  LaneShiftSummary = async (tolls: Tolls[], ShiftName: String, ShiftId: Number, LaneId: Number, LaneName: String) => {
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
      const reducer = (map: DailyShiftSummary[], d: any) => {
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
}

export default ReportResolver;
