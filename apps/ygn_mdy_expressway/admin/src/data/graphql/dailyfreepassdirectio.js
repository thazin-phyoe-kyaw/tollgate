import { gql } from "@apollo/client";

export const get_daily_freepass_direction_report = gql`
 
 
 query GetFreePassDirectionSummary($date: DateTimeISO!,$gateId: Float!) {
  getFreePassDirectionSummary(date: $date, gate_Id: $gateId) {
    shift1 {
      toll_record {
        Name
        UpCount
        DownCount
        UpWeight
        DownWeight
        AllCount
        TotalWeight
      }
      count {
        UpTotal
        DownTotal
        TotalCount
        TotalWeight
      }
    }
    shift2 {
      toll_record {
        Name
        UpCount
        DownCount
        UpWeight
        DownWeight
        AllCount
        TotalWeight
      }
      count {
        TotalWeight
        TotalCount
        DownTotal
        UpTotal
      }
    }
    shift3 {
      toll_record {
        Name
        UpCount
        DownCount
        UpWeight
        DownWeight
        AllCount
        TotalWeight
      }
      count {
        UpTotal
        DownTotal
        TotalCount
        TotalWeight
      }
    }
  }
}
`;
// export const get_daily_freepass_direction_report = gql`
 
 
//  query GetFreePassDirectionSummary($date: DateTimeISO!, $sublaneId: Float!, $gateId: Float!) {
//   getFreePassDirectionSummary(date: $date, sublane_Id: $sublaneId, gate_Id: $gateId) {
//     shift1 {
//       toll_record {
//         Name
//         UpCount
//         DownCount
//         UpWeight
//         DownWeight
//         AllCount
//         TotalWeight
//       }
//       count {
//         UpTotal
//         DownTotal
//         TotalCount
//         TotalWeight
//       }
//     }
//     shift2 {
//       toll_record {
//         Name
//         UpCount
//         DownCount
//         UpWeight
//         DownWeight
//         AllCount
//         TotalWeight
//       }
//       count {
//         TotalWeight
//         TotalCount
//         DownTotal
//         UpTotal
//       }
//     }
//     shift3 {
//       toll_record {
//         Name
//         UpCount
//         DownCount
//         UpWeight
//         DownWeight
//         AllCount
//         TotalWeight
//       }
//       count {
//         UpTotal
//         DownTotal
//         TotalCount
//         TotalWeight
//       }
//     }
//   }
// }
// `;
