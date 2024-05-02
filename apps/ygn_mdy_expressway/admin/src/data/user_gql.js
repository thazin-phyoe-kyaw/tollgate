import apolloClient from "./graphql/apollo_client";
import { create_user, delete_user, get_user_by_Id, get_users, sing_in, update_user } from "./graphql/user";

export const logIn = async (user) => {
  console.log(user);
  console.log(apolloClient);
  const result = await apolloClient.mutate({
    mutation: sing_in,
    variables: {
      name: user.name,
      pwd: user.pwd,
    },
    fetchPolicy: "network-only", // Doesn't check cache before making a network request
  });
  console.log("--Sign In return", result);
  if (result?.data?.signIn) {
    const siginUser = { ...result.data.signIn, t: result.data.signIn.accessToken };
    console.log("--Sign In User", siginUser);
    return siginUser;
  }
  return null;
};

export const logOut = () => {
  //
};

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
