// import { ModelsEnhanceMap, ModelConfig, applyModelsEnhanceMap } from "@generated/type-graphql";
// import { Role } from "@prisma/client";
// import { LogLevel } from "../interfaces";
// import { Authorized, Extensions } from "type-graphql";

// // define the decorators configs
// const userEnhanceConfig: ModelConfig<"User"> = {
//   fields: {
//     password: [Authorized(Role.ADMIN), Extensions({ logMessage: "Danger zone", logLevel: LogLevel.WARN })],
//   },
// };
// const modelsEnhanceMap: ModelsEnhanceMap = {
//   User: userEnhanceConfig,
// };

// applyModelsEnhanceMap(modelsEnhanceMap);
