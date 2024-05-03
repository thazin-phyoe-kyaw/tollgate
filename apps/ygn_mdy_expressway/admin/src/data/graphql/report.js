import { gql } from "@apollo/client";

export const get_toll_records_detail = gql`
  query GetLaneDetailRecord($fromTime: DateTimeISO!, $toTime: DateTimeISO!, $laneId: Float, $gateId: Float, $vehicleId: String) {
    getLaneDetailRecord(from_time: $fromTime, to_time: $toTime, lane_Id: $laneId, gate_Id: $gateId, vehicle_Id: $vehicleId) {
      toll_record {
        ANPR
        ExtraCharge
        ExtraWeight
        FreePassId
        Id
        IsFreePass
        IsSpecialVehicle
        IsUnloadedVehicle
        IsWeightingScaleLane
        LaneOperatorId
        LaneOperatorName
        NumberPlate
        OverWeightCharge
        OverWeightExtraCharge
        RoadDirectionId
        SlipNumber
        SublaneId
        Time
        TollDate
        TollFare
        TollLaneId
        TollgateId
        VehicleClassCode
        VehicleClassId
        VehicleId
        Weight
      }
    }
  }
`;
