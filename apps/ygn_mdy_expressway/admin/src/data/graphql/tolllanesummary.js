import { gql } from "@apollo/client";
export const get_daily_toll_lane_summary_report = gql`
 query GetDailyTollgateWithLaneSummary($date: DateTimeISO!, $sublaneId: Float!, $gateId: Float!) {
  getDailyTollgateWithLaneSummary(date: $date, sublane_Id: $sublaneId, gate_Id: $gateId) {
    shift1 {
      toll_record {
        Name
        Count
        Fare
        FreePassCount
        operatorName
        IsFreePass
      }
    }
    shift2 {
      toll_record {
        Name
         Count
        Fare
        FreePassCount
        operatorName
        IsFreePass
      }
    }
    shift3 {
      toll_record {
        Name
         Count
        Fare
        FreePassCount
        operatorName
        IsFreePass
      }
    }
  }
}

`;
