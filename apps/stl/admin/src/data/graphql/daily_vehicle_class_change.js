import { gql } from "@apollo/client";

export const get_daily_vehicle_class_change_report = gql`
query GetDailyVehicleClassChangeReport($date: DateTimeISO!, $gateId: Float!) {
  getDailyVehicleClassChangeReport(date: $date, gate_Id: $gateId) {
    toll_record {
      Time
      PlateNo
      FromClass
      ToClass
      Name
    }
  }

}
`