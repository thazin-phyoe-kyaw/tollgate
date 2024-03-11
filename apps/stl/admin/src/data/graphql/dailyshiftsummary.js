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
