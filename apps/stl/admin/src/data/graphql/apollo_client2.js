import { ApolloClient, InMemoryCache, HttpLink, ApolloLink } from "@apollo/client";
import createAuthLink from "./links/auth_link2";

const createApolloClient = (gatecode) => {
  const httpLink = new HttpLink({ uri: "YOUR_GRAPHQL_ENDPOINT" });

  const authLink = createAuthLink(gatecode);

  const link = authLink.concat(httpLink);

  return new ApolloClient({
    link,
    cache: new InMemoryCache(),
  });
};

export default createApolloClient;
