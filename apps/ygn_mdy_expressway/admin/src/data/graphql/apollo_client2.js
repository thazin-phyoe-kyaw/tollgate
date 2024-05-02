import { ApolloClient, InMemoryCache, HttpLink, ApolloLink } from "@apollo/client";
import createAuthLink from "./links/auth_link2";

const createApolloClient = (gatecode) => {
  const httpLink = new HttpLink({ uri: "http://localhost:4000/apicore" });

  const authLink = createAuthLink(gatecode);

  const link = authLink.concat(httpLink);

  return new ApolloClient({
    link,
    cache: new InMemoryCache(),
  });
};

export default createApolloClient;
