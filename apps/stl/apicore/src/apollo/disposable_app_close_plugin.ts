import { ApolloServerPlugin } from "@apollo/server";
import { Disposable } from "graphql-ws";

export const disposableAppClosePlugin = (serverCleanup: Disposable): ApolloServerPlugin => {
  return {
    async serverWillStart() {
      return {
        async drainServer() {
          await serverCleanup.dispose();
        },
      };
    },
  };
};
