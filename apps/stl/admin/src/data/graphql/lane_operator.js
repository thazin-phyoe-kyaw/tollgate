import { gql } from "@apollo/client";

export const get_opertaors_by_gate = gql`
  query FindManyLaneOperators($where: LaneOperatorsWhereInput) {
    findManyLaneOperators(where: $where) {
      Address
      DOB
      Education
      Id
      JoinDate
      Name
      OldId
      OperatorCode
      OperatorType
      OperatorHelperId
      ShiftId
      TollgateId
      Tollgates {
        Name
      }
    }
  }
`;
