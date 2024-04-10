import { gql } from "@apollo/client";

export const get_daily_shift_summary = gql`
  query ReportShiftSummaries($where: ReportShiftSummaryWhereInput) {
    reportShiftSummaries(where: $where) {
      Class
      Date
      Id
      LaneId
      LaneName
      LoadedCount
      LoadedFare
      Shift
      ShiftId
      SubLaneId
      TotalCount
      TotalFare
      UnLoadedFare
      UnloadedCount
    }
  }
`;

export const get_daily_shift_summary_report = gql`
  query GetDailyShiftSummary($date: DateTimeISO!, $laneId: Float!, $shiftId: Float!, $sublaneId: Float!, $gateId: Float!) {
    getDailyShiftSummary(date: $date, lane_Id: $laneId, shift_Id: $shiftId, sublane_Id: $sublaneId, gate_Id: $gateId) {
      record {
        Class
        Date
        LaneId
        LaneName
        LoadedCount
        LoadedFare
        Shift
        ShiftId
        SubLaneId
        TotalCount
        TotalFare
        UnLoadedFare
        UnloadedCount
      }
    }
  }
`;
