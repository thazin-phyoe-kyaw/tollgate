import { Users } from "@prisma/client";

export interface Context {
  currentUser: Users;
}
