import { gql } from "@apollo/client";

export const get_tolllanes = gql`
  query FindManyTollLanes($where: TollLanesWhereInput) {
    findManyTollLanes(where: $where) {
      Id
      Name
      RoadDirectionId
      TollgateId
      IsWeightingScaleLane
      Code
    }
  }
`;
