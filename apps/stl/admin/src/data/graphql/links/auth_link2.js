import { ApolloLink } from "@apollo/client";

const createAuthLink = (gatecode) => {
  return new ApolloLink((operation, forward) => {
    // Use the operation.setContext method to set the headers
    operation.setContext({
      headers: {
        gatecode: gatecode,
      },
    });
    return forward(operation);
  });
};

export default createAuthLink;
