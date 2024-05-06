// authMiddleware.ts
import { MiddlewareFn } from "type-graphql";
import { MyContext } from "../interfaces";

export const authMiddleware: MiddlewareFn<MyContext> = async ({ context }, next) => {
  const { user, authError } = context;

  if (process.env.ENFORCE_AUTH === "true" && !user) {
    throw new Error(authError || "Not authorized!");
  }

  return next();
};
