import { gql } from "@apollo/client";

export const sing_in = gql`
  mutation Mutation($name: String!, $pwd: String!) {
    signIn(name: $name, pwd: $pwd) {
      accessToken
      id
      name
      password
      role
      gates {
        Id
        Name
        GateCode
      }
    }
  }
`;

export const get_users = gql`
  query Users {
    users {
      id
      name
      role
      active
      created_at
      updated_at
    }
  }
`;

export const get_user_by_role = gql`
  query Users($where: UserWhereInput) {
    users(where: $where) {
      id
      name
      role
      active
    }
  }
`;

export const get_user_by_Id = gql`
  query User($where: UserWhereUniqueInput!) {
    user(where: $where) {
      id
      name
      role
      active
    }
  }
`;

export const create_user = gql`
  mutation CreateOneUser($data: UserCreateInput!) {
    createOneUser(data: $data) {
      id
      name
    }
  }
`;

export const update_user = gql`
  mutation UpdateOneUser($data: UserUpdateInput!, $where: UserWhereUniqueInput!) {
    updateOneUser(data: $data, where: $where) {
      id
      name
    }
  }
`;

export const delete_user = gql`
  mutation DeleteOneUser($where: UserWhereUniqueInput!) {
    deleteOneUser(where: $where) {
      id
      name
    }
  }
`;

export const delete_one_user = gql`
  mutation DeleteOneUser($where: UserWhereUniqueInput!) {
    deleteOneUser(where: $where) {
      id
      name
    }
  }
`;

export const create_app_user = gql`
  mutation CreateAppUser($createAppUserId: String!, $name: String!, $pwd: String!, $role: Role!, $companyId: String!) {
    createAppUser(id: $createAppUserId, name: $name, pwd: $pwd, role: $role, company_id: $companyId)
  }
`;

export const update_app_user = gql`
  mutation UpdateAppUser($updateAppUserId: String!, $name: String!, $pwd: String!, $role: Role!) {
    updateAppUser(id: $updateAppUserId, name: $name, pwd: $pwd, role: $role)
  }
`;

export const create_one_user = gql`
  mutation CreateOneUser($data: UserCreateInput!) {
    createOneUser(data: $data) {
      id
      name
      password
    }
  }
`;

export const update_one_user = gql`
  mutation UpdateOneUser($data: UserUpdateInput!, $where: UserWhereUniqueInput!) {
    updateOneUser(data: $data, where: $where) {
      id
      name
    }
  }
`;

export const upsert_one_user = gql`
  mutation UpsertOneUser($where: UserWhereUniqueInput!, $create: UserCreateInput!, $update: UserUpdateInput!) {
    upsertOneUser(where: $where, create: $create, update: $update) {
      id
      name
    }
  }
`;

export const createUpsertVariables = (id, name, password, role, companyId) => {
  return {
    createAppUserId: id ?? "",
    name: name,
    pwd: password,
    role: role,
    companyId: companyId,
  };
};
