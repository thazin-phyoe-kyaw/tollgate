import { createContext, useState } from "react";
import httpLink from "../data/graphql/links/http_link";
import { ApolloClient, ApolloProvider, InMemoryCache } from "@apollo/client";
import createAuthLink from "../data/graphql/links/auth_link2";

const DatabaseContext = createContext();

export const DatabaseProvider = ({ children }) => {
  const [gateCode, setGateCode] = useState("PYG");

  // Dynamically create and provide an Apollo Client based on the current gateCode
  const client = new ApolloClient({
    link: createAuthLink(gateCode).concat(httpLink),
    cache: new InMemoryCache(),
  });

  return (
    <DatabaseContext.Provider value={{ gateCode, setGateCode }}>
      <ApolloProvider client={client}>{children}</ApolloProvider>
    </DatabaseContext.Provider>
  );
};

// Custom hook to use the database context
export const useDatabase = () => useContext(DatabaseContext);
