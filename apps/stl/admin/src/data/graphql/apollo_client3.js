// apollo-client.js
import { ApolloClient, InMemoryCache, HttpLink, ApolloLink } from "@apollo/client";
import getGateCodeHeaders from "./gatecodeheaders";

const authLink = new ApolloLink((operation, forward) => {
  
  const headers = getGateCodeHeaders();
  console.log(headers,"HEADER");
  operation.setContext(({ headers: existingHeaders = {} }) => ({
    headers: {
      ...existingHeaders,
      ...headers,
    },
  }));
  return forward(operation);
});

const httpLink = new HttpLink({
  uri: window._env_.DATA_API,
});

const client = new ApolloClient({
  link: authLink.concat(httpLink),
  cache: new InMemoryCache(),
});

export default client;
