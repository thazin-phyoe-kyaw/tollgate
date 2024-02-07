import apolloClient from "../../data/graphql/apollo_client";
import { sing_in } from "../../data/graphql/user";

export const logIn = async (user) => {
  console.log(user);
  const result = await apolloClient.mutate({
    mutation: sing_in,
    variables: {
      name: user.name,
      pwd: user.pwd,
      type: "user",
    },
    fetchPolicy: "network-only", // Doesn't check cache before making a network request
  });
  console.log(result);
  if (result?.data?.signIn) {
    const siginUser = { ...result.data.signIn.user, t: result.data.signIn.accessToken };
    return siginUser;
  }
  return null;
};

export const logOut = () => {
  //
};
