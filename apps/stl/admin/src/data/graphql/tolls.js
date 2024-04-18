import { gql } from "@apollo/client";

export const get_tolls_by_time = gql`
  query Query($where: TollsWhereInput) {
    findManyTolls(where: $where) {
      ANPR
      AllowedWeight
      ExtraCharge
      ExtraWeight
      FreePassId
      Id
      IsFreePass
      IsReveseDirection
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
      TollLanes {
        Name
      }
      TollgateId
      Weight
      VehicleId
      VehicleClassId
    }
  }
`;
