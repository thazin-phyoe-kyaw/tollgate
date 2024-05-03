import { gql } from "@apollo/client";

export const get_daily_vehicle_report = gql`
query GetDailyVehicleReport($date: DateTimeISO!, $gateId: Float!) {
  getDailyVehicleReport(date: $date, gate_Id: $gateId) {
    tolls {
      NumberPlate
    }
  }
}
`


