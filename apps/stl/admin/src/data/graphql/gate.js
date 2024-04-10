import { gql } from "@apollo/client";

export const getTollGates = gql`
  query FindManyTollgates {
    findManyTollgates {
      Id
      Name
    }
  }
`;
