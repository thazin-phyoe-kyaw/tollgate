import { gql } from "@apollo/client";

export const getVehicleClass = gql`
  query FindManyVehicleClasses {
    findManyVehicleClasses {
      Id
      Name
      HasLoadedUnloadedStatus
    }
  }
`;
