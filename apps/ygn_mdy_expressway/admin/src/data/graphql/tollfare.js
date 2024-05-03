import { gql } from "@apollo/client";

export const get_toll_fare = gql`
  query FindManyTollFares($where: TollFaresWhereInput) {
    findManyTollFares(where: $where) {
      Fare
      Id
      RoadDirectionId
      RoadDirections {
        Id
        Name
      }
      Tollgates {
        Name
      }
      VehicleClasses {
        Id
        Name
        Description
      }
      TollgateId
      VehicleClassId
    }
  }
`;
