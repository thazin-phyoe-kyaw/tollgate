// // checker.ts
// import { AuthChecker } from "type-graphql";
// import { MyContext } from "../interfaces"; // make sure the path is correct

// export const authChecker: AuthChecker<MyContext> = ({ context }, roles) => {
//   const { user, authError } = context;

//   console.log("authChecker", { user, authError, roles, enforce: process.env.ENFORCE_AUT });
//   if (process.env.ENFORCE_AUTH === "true" && !user) {
//     // You can throw an error with a message, or just return false.
//     // Throwing an error will allow you to send the error message to the client.
//     throw new Error(authError || "Not authorized!");
//   }

//   // If there's an authentication error, throw it so it reaches the client.
//   // if (authError) {
//   //   console.log("authError", authError);
//   //   throw new Error(authError);
//   // }

//   // If there's no user object, then the client is not authorized.
//   if (!user) {
//     console.log("No user found, but proceeding because ENFORCE_AUTH is false.");
//     return false;
//   }

//   // If no roles are specified in the @Authorized() decorator, just check if the user exists.
//   if (roles.length === 0) {
//     return user !== undefined;
//   }

//   // Check if the user has any of the roles specified in the @Authorized() decorator.
//   // if (user.roles.some((role: string) => roles.includes(role))) {
//   //   return true;
//   // }
//   if (roles.includes(user.role)) {
//     return true;
//   }

//   // By default, return false (i.e., the user is not authorized).
//   return false;
// };
