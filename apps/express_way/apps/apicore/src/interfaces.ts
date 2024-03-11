import { PrismaClient, User } from "@prisma/client";
import { Context, Request, Response } from "koa";

export interface MyContext {
  ctx: Context;
  prisma: PrismaClient;
  user: User | null;
  authError: string | null;
}

export enum LogLevel {
  TRACT = 1,
  DEBUG,
  INFO,
  WARN,
  ERROR,
}
