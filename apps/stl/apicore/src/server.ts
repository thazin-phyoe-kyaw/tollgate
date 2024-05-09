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
import prismaClients from "./utils/prisma_clients";
//import { authChecker } from "./auth/auth_checker";
// import { ErrorLoggerMiddleware, ResolveTimeMiddleware } from "./middlewares";
import { format } from "date-fns";
const gqlPort = process.env.PORT ? parseInt(process.env.PORT) : 4000;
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
  async function getTollSummaryByDate(prisma: PrismaClient, date: string) {
    try {
      const result = await prisma.$queryRaw`EXEC GetTollSummary ${date}`;
      return result;
    } catch (error) {
      console.log("error 123", error);
      return null;
    }
  }

  const contextFunction: ApolloFastifyContextFunction<Context> = async (req: FastifyRequest, res: FastifyReply): Promise<Context> => {
    let gateCode = req.headers["gatecode"] as string;
    // let gateCode = "PYGBGO";
    console.log("gateCode", gateCode);

    let prisma;
  
    try {
      prisma = prismaClients[gateCode];
      // const tt = await prisma.tollExtraCharges.findMany()
      // console.log(tt)

      if (!prisma) {
        console.log("Prisma not found for gatecode :", gateCode);
      }
    } catch (error) {
      console.log(error, "ERRR");
    } finally {
      //console.log("prisma by gatecode createion done");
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

  fastify.get("/gatesymmaries", async function handler(request, reply) {
    const { date }: { date?: string } = request.query as { date?: string };

    const currentDate = new Date();
    const formattedDate = format(currentDate, "yyyy-MM-dd");
    const sd = "2020-10-03";

    var gateCodes = ["TPK", "PYGBGO", "YT", "TTT", "KP", "KK"];

    let tollSummaries: any = {};
    for (let i = 0; i < gateCodes.length; i++) {
      let prisma = prismaClients[gateCodes[i]];
      if (prisma) {
        let tollSummary = await getTollSummaryByDate(prisma, date ? `${sd} 00:00:00.000` : `${sd} 00:00:00.000`);

        if (tollSummary) {
          console.log("toll summary :", tollSummary);
          tollSummaries[gateCodes[i]] = tollSummary;
        }
      }
    }
    console.log(tollSummaries);
    return tollSummaries;
  });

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
      await fastify.listen({ port: gqlPort, host: "0.0.0.0" });
      console.log(`🚀 GraphQL Server ready at http://localhost:${gqlPort}${gqlPath}`);
    } catch (err) {
      fastify.log.error(err);
      process.exit(1);
    }
  };

  await start();
};

main().catch(console.error);
