import { PrismaClient } from "@prisma/client";
import { FastifyReply, FastifyRequest } from "fastify";
import { Context as koaContext, Request, Response } from "koa";

export interface MyContext {
  ctx: koaContext;
  prisma: PrismaClient;
  req: Request;
  res: Response;
  // user: User | null;
  // player: Player | null;
  authError: string | null;
}

export interface AuthUser {
  id: string;
  name: string;
  roles: string[];  
}

export interface Context {
  req: FastifyRequest;
  res: FastifyReply;
  prisma: PrismaClient;
  user?: AuthUser;
}

export interface JWTPayload {
  userId: string;
  iat: number;
  exp: number;
}

export enum LogLevel {
  TRACT = 1,
  DEBUG,
  INFO,
  WARN,
  ERROR,
}
