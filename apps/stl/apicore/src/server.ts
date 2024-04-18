import "dotenv/config";
import "reflect-metadata";
import { ApolloServer } from "@apollo/server";
import { WebSocketServer } from "ws";
import { useServer } from "graphql-ws/lib/use/ws";
import Fastify, { FastifyReply, FastifyRequest } from "fastify";
import fastifyApollo, { fastifyApolloHandler, ApolloFastifyContextFunction, fastifyApolloDrainPlugin } from "@as-integrations/fastify";
//import websocket from "@fastify/websocket";
import compress from "@fastify/compress";
import cors from "@fastify/cors";
import helmet from "@fastify/helmet";
import rateLimit from "@fastify/rate-limit";
import fCookie from "@fastify/cookie";
import FastifyJWT from "@fastify/jwt";
import { resolvers } from "@generated/type-graphql";
import { buildSchema } from "type-graphql";
import { PrismaClient } from "@prisma/client";
import { Context } from "./interfaces";
import { fastifyAppClosePlugin } from "./apollo/fastify_app_close_plugin";
import { PubSub } from "graphql-subscriptions";
import AuthResolver from "./resolvers/auth_resolver";
import ReportResolver from "./resolvers/report_resolver";
//import MySubscriptionResolver from "./resolvers/my_subscription_resolver";
import { disposableAppClosePlugin } from "./apollo/disposable_app_close_plugin";
import { connected } from "process";
//import { authChecker } from "./auth/auth_checker";
// import { ErrorLoggerMiddleware, ResolveTimeMiddleware } from "./middlewares";

const gqlPort = 4000;
const gqlPath = "/apicore";
const pubSub = new PubSub();
const secretKey = "clqgz83n5000008l24jj3al3b";

const main = async () => {
  const fastify = Fastify({
    // https: {
    //   key: process.env.KEY ?? undefined,
    //   cert: process.env.CERT ?? undefined,
    // },
    logger: false,
  });

  const wsServer = new WebSocketServer({
    server: fastify.server,
    path: gqlPath,
  });

  const schema = await buildSchema({
    resolvers: [...resolvers, AuthResolver, ReportResolver],
    // globalMiddlewares: [ErrorLoggerMiddleware, ResolveTimeMiddleware],
    //emitSchemaFile: path.resolve(__dirname, "./generated-schema.graphql"),
    validate: false,
    pubSub,
    // authChecker,
  });

  const serverCleanup = useServer({ schema }, wsServer);

  let gateCode: string[] = [];
  if (process.env.GATE_CODES) {
    gateCode = process.env.GATE_CODES?.split(",");
  }

  if (gateCode.length === 0) {
    gateCode = ["YT", "PYG", "TBK"]; //, "TTT", "KK", "KP"];
  }

  console.log("Ceate Prisma Clients - start");

 

  const prismaClients: { [key: string]: PrismaClient } = gateCode.reduce((acc: { [key: string]: PrismaClient }, code: string) => {
    acc[code] = new PrismaClient({
      datasourceUrl: `sqlserver://192.168.100.7\SQLEXPRESS;database=TGMS.${code};username=sa;password=password@123;trustServerCertificate=true;`,
    });
    return acc;
  }, {});
  console.log("Ceate Prisma Clients - done");
 


  const contextFunction: ApolloFastifyContextFunction<Context> = async (req: FastifyRequest, res: FastifyReply): Promise<Context> => {
   
    console.log(req.headers)
    let gateCode = req.headers["gatecode"] as string;
    console.log("gateCode", gateCode);
   
    let prisma;
    try{
      // prisma = new PrismaClient({
      //   datasourceUrl: `sqlserver://192.168.100.7\SQLEXPRESS;database=TGMS.${gateCode};username=sa;password=password@123;trustServerCertificate=true;`,
      // });
      prisma = new PrismaClient({
        datasources: {
          db: {
            url: `sqlserver://192.168.100.7\\SQLEXPRESS;database=TGMS.${gateCode};username=sa;password=password@123;trustServerCertificate=true;`,
          },
        },
      });
      
      console.log(prisma,"prisma")
      console.log('tx')
    }
  
catch(error){
  console.log(error,"ERRR")
}finally{
  console.log('object')
}
   
    if (!prisma) {
      prisma = new PrismaClient();
    }
    return {
      req,
      res,
      prisma,
    };
  };

  const apollo = new ApolloServer<Context>({
    schema,
    plugins: [fastifyAppClosePlugin(fastify), fastifyApolloDrainPlugin(fastify), disposableAppClosePlugin(serverCleanup)],
    introspection: true,
  });

  await apollo.start();

  // pub sample
  // fastify.get("/number", async function handler(request, reply) {
  //   const number = Math.floor(Math.random() * 100);
  //   console.log("number", number);
  //   pubSub.publish("NUMBERS", number);
  //   return { NUMBERS: number };
  // });

  // await fastify.register(rateLimit);
  // await fastify.register(helmet, {
  //   //crossOriginEmbedderPolicy: process.env.NODE_ENV === "production" ? undefined : false,
  //   contentSecurityPolicy: process.env.NODE_ENV === "production" ? undefined : false, // need this for apollo sandbox
  // });
  await fastify.register(cors);
  // await fastify.register(compress);
  // //await fastify.register(websocket);
  await fastify.register(fastifyApollo(apollo), {
    path: gqlPath,
    context: contextFunction,
  });
  // await fastify.register(fCookie, {
  //   secret: secretKey,
  //   hook: "preHandler",
  // });
  // await fastify.register(FastifyJWT, {
  //   secret: secretKey,
  // });

  // await fastifyGame.register(cors);
  // fastifyGame.register(fastifyExpress).after(() => {
  //   fastifyGame.use(colyseusMonitorPath, monitor()); // Use Colyseus monitor at '/colyseus' path
  //   fastifyGame.use(colyseusPlaygroundPath, playground);
  // });

  const start = async () => {
    try {
      await fastify.listen({ port: gqlPort });
      console.log(`🚀 GraphQL Server ready at http://localhost:${gqlPort}${gqlPath}`);
    } catch (err) {
      fastify.log.error(err);
      process.exit(1);
    }
  };

  await start();
};

main().catch(console.error);
