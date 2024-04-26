import { gql } from "@apollo/client";
export const get_daily_freepass_report = gql`
query GetFreePassSummary($date: DateTimeISO!, $gateId: Float!) {
  getFreePassSummary(date: $date, gate_Id: $gateId) {
    toll_record {
      Name
      Count
      Id
    }
  }
}
`;

// #  query GetFreePassSummary($date: DateTimeISO!, $laneId: Float!, $sublaneId: Float!, $gateId: Float!, $shiftId: Float!) {
//   #   getFreePassSummary(date: $date, lane_Id: $laneId, sublane_Id: $sublaneId, gate_Id: $gateId, shift_Id: $shiftId) {
//   #     toll_record {
//   #       Count
//   #       Id
//   #       Name
//   #     }
//   #   }
//   # }
//   # `;