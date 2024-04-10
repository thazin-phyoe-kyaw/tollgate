import { gql } from "@apollo/client";
export const get_daily_lane_income = gql`
query GetDailyLaneIncomeSummary($date: DateTimeISO!, $gateId: Float!, $shiftId: Float!) {
  getDailyLaneIncomeSummary(date: $date, gate_Id: $gateId, shift_Id: $shiftId) {
    toll_record {
      Name
      OperatorName
      Fare
    }
  }
}
`