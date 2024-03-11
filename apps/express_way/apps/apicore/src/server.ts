import "dotenv/config";
import "reflect-metadata";
import http from "http";
import Koa from "koa";
import bodyParser from "koa-bodyparser";
import cors from "@koa/cors";
import { ApolloServer, BaseContext } from "@apollo/server";
import { ApolloServerPluginDrainHttpServer } from "@apollo/server/plugin/drainHttpServer";
import { koaMiddleware } from "@as-integrations/koa";
import { PrismaClient } from "@prisma/client";
import { buildSchema } from "type-graphql";
import { resolvers } from "@generated/type-graphql";
import { verifyAccessToken } from "./auth/auth_functions";
import { getSuperAdminUser, getUser } from "./utils/gql_helper";
import { authChecker } from "./auth/auth_checker";
import { ErrorLoggerMiddleware, ResolveTimeMiddleware } from "./middlewares";
import "./auth/resolvers_enhance_map";
import "./auth/model_enhancement_map";
import Container, { Service } from "typedi";
import path from "node:path";

const server_port = 4000;
const prisma = new PrismaClient();

async function bootstrap() {
  resolvers.forEach((value, index, array) =>
    array.forEach((v) => {
      Service()(v);
    })
  );

  const app = new Koa();
  const httpServer = http.createServer(app.callback());

  const schema = await buildSchema({
    resolvers: [...resolvers],
    globalMiddlewares: [ErrorLoggerMiddleware, ResolveTimeMiddleware],
    emitSchemaFile: path.resolve(__dirname, "./generated-schema.graphql"),
    authChecker,
    //validate: true,
    container: Container,
  });

  const server = new ApolloServer<BaseContext>({
    schema,
    plugins: [ApolloServerPluginDrainHttpServer({ httpServer })],
  });
  await server.start();

  app.use(cors());
  app.use(bodyParser());
  app.use(
    koaMiddleware(server, {
      context: async ({ ctx }) => {
        const defaultContext = { ctx, prisma };
        try {
          const authorization = ctx.headers.authorization || "";
          if (authorization) {
            console.log("authorization", authorization);
            const token = authorization.split(" ")[1];
            const payload: any = verifyAccessToken(token);
            if (payload) {
              const user = await getUser(prisma, payload.userId);
              return { ...defaultContext, user };
            }
          }

          if (process.env.ENFORCE_AUTH === "false") {
            //console.log("No authorization header, but continuing because enforcement is off.");
            const user = await getSuperAdminUser(prisma);
            return { ...defaultContext, user };
          } else {
            console.error("No authorization header");
            return { ...defaultContext, authError: "No authorization header" };
          }
        } catch (error: any) {
          console.error(error);
          return { ...defaultContext, authError: error.message };
        }
      },
    })
  );

  await new Promise<void>((resolve) => httpServer.listen({ port: server_port }, resolve));
  console.log(`🚀 Server ready at http://localhost:${server_port}`);
}

bootstrap();
