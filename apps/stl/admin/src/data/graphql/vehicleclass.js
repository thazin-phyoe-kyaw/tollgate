import { gql } from "@apollo/client";
export const get_vehicle_classes = gql`
query FindManyVehicleClasses($where: VehicleClassesWhereInput) {
  findManyVehicleClasses(where: $where) {
    Name
    ClassId
    ClassCode
    Id
  }
  

}
`