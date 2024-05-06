import { ResolversEnhanceMap, applyResolversEnhanceMap } from "@generated/type-graphql";

const resolversEnhanceMap: ResolversEnhanceMap = {
  // apply middlewar to all resolvers
  // You can also apply to specific resolvers like this:
  // User: {
  //   findMany: [authMiddleware], // Apply only to the findMany resolver of the User model
  // },
};

applyResolversEnhanceMap(resolversEnhanceMap);

//https://prisma.typegraphql.com/docs/advanced/additional-decorators/
