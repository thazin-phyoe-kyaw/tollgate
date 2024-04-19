import apolloClient from "../../data/graphql/apollo_client3";
import { sing_in } from "../../data/graphql/user";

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
