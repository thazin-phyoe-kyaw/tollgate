import { gql } from "@apollo/client";

export const get_sublanes = gql`
  query FindManySubLanes($where: SubLanesWhereInput) {
    findManySubLanes(where: $where) {
      Id
      Name
      TollGateId
    }
  }
`;
