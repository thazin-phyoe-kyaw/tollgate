// import { Player, PrismaClient } from "@prisma/client";
// import { User } from "@generated/type-graphql";

// export const getUser = async (prisma: PrismaClient, id: string): Promise<User> => {
//   const user = (await prisma.user.findUnique({
//     where: {
//       id,
//     },
//   })) as User;
//   return user;
// };

// export const getSuperAdminUser = async (prisma: PrismaClient): Promise<User> => {
//   const user = (await prisma.user.findUnique({
//     where: {
//       id: "cln8kt20p005e08mmfotvhkcs",
//     },
//   })) as User;
//   return user;
// };
