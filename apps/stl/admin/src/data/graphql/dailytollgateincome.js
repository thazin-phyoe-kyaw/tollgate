import { gql } from "@apollo/client";
export const get_toll_gate_income = gql`
query GetDailyTollgateIncomeSummary($date: DateTimeISO!, $sublaneId: Float!, $gateId: Float!) {
  getDailyTollgateIncomeSummary(date: $date, sublane_Id: $sublaneId, gate_Id: $gateId) {
    shift1 {
      toll_record {
        Name
        UpCount
        DownCount
        Weight
        UpWeight
        DownWeight
        UpTollFare
        DownTollFare
        AllCount
        TotalWeight
      }
      total {
        UpTotal
        DownTotal
        TotalCount
        TotalWeight
        TotalTollFare
        UpTotalTollFare
        DownTotalTollFare
      }
    }
    shift2 {
      toll_record {
        Name
        UpCount
        DownCount
        Weight
        UpWeight
        DownWeight
        UpTollFare
        DownTollFare
        AllCount
        TotalWeight
      }
      total {
        UpTotal
        DownTotal
        TotalCount
        TotalWeight
        TotalTollFare
        UpTotalTollFare
        DownTotalTollFare
      }
    }
    shift3 {
      toll_record {
        Name
        UpCount
        Weight
        DownCount
        UpWeight
        DownWeight
        UpTollFare
        DownTollFare
        AllCount
        TotalWeight
      }
      total {
        UpTotal
        DownTotal
        TotalCount
        TotalWeight
        TotalTollFare
        UpTotalTollFare
        DownTotalTollFare
      }
    }
  }
}
`