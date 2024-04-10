import { gql } from "@apollo/client";

export const get_extracharges = gql`
  query FindManyExtraCharges($where: ExtraChargesWhereInput) {
    findManyExtraCharges(where: $where) {
      Id
      Name
      TollgateId
      Tollgates {
        Name
        Id
      }
    }
  }
`;
