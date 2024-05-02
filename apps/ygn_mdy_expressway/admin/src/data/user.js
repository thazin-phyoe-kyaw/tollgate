import apolloClient from "./graphql/apollo_client";
import { create_user, delete_user, get_user_by_Id, get_users, update_user } from "./graphql/user";

export const GetUsers = async () => {
  try {
    const { data } = await apolloClient.query({
      query: get_users,
    });
    return data?.users;
  } catch (error) {
    console.error("Error fetching data", error);
  }
};

export const GetUserById = async (id) => {
  try {
    const { data } = await apolloClient.query({
      query: get_user_by_Id,
      variables: { where: { id } },
    });
    return data;
  } catch (error) {
    console.error("Error fetching data", error);
  }
};

export const CreateUser = async (user) => {
  try {
    const variables = {
      data: {
        name: user.name,
        role: user.role,
        password: user.password,
        metadata: user.metadata ?? "",
      },
    };
    const { data } = await apolloClient.mutate({
      mutation: create_user,
      variables,
    });
    return data;
  } catch (error) {
    console.error("Error fetching data", error);
  }
};

export const UpdateUser = async (user) => {
  try {
    const variables = {
      data: {
        name: {
          set: user.name,
        },
        role: {
          set: user.role,
        },
        password: {
          set: user.password,
        },
        metadata: {
          set: user.metadata ?? "",
        },
      },
      where: {
        id: user.id,
      },
    };
    const { data } = await apolloClient.mutate({
      mutation: update_user,
      variables,
    });
    return data;
  } catch (error) {
    console.error("Error fetching data", error);
  }
};

export const DeleteUser = async (id) => {
  try {
    const { data } = await apolloClient.mutate({
      mutation: delete_user,
      variables: { where: { id } },
    });
    return data;
  } catch (error) {
    console.error("Error fetching data", error);
  }
};
