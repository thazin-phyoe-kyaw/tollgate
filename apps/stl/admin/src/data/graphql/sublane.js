import { gql } from "@apollo/client";

export const get_sublanes = gql`
  query FindManySubLanes($where: SubLanesWhereInput) {
    findManySubLanes(where: $where) {
      CollectToll
      CoverageDistanceInInch
      CoverageFrom
      CoverageTo
      Description
      Factor
      Id
      IsFullDistance
      Name
      SortOrder
      TollGateId
    }
  }
`;
