import { Resolver, ArgsType, Field, Args, Query, Mutation, ID, Float, Int, Ctx, Arg, ObjectType, Authorized } from "type-graphql";
// import { User, Player } from "@generated/type-graphql";
import bcrypt from "bcryptjs";
import { createAccessToken, createRefreshToken, verifyRefreshToken } from "../auth/auth_functions";
import { MyContext } from "../interfaces";

const refreshCookieName = "cby";

@ArgsType()
export class SignInArgs {
  @Field((type) => String, { nullable: false })
  name!: string;

  @Field((type) => String, { nullable: false })
  pwd!: string;

  @Field((type) => String, { nullable: false })
  type!: string;
}

@ObjectType()
export class SignInResponse {
  @Field({ nullable: true })
  accessToken?: string;

  // @Field({ nullable: true })
  // user?: User;

  // @Field({ nullable: true })
  // player?: Player;
}

@Resolver()
class AuthResolver {
  @Query(() => String)
  greet(): String {
    return "Hello!";
  }
  @Mutation((returns) => SignInResponse, { nullable: true })
  async signIn(@Ctx() { ctx, prisma }: MyContext, @Args() { name, pwd, type }: SignInArgs): Promise<SignInResponse | null> {
    console.log({ name, pwd, type });
    // if (type === "user") {
    //   const user = (await prisma.user.findFirst({
    //     where: {
    //       name: {
    //         equals: name,
    //       },
    //     },
    //   })) as User;
    //   if (user) {
    //     console.log("User...", user);
    //     //const valid = await bcrypt.compare(pwd, user.password);
    //     const valid = pwd === user.password;
    //     if (valid) {
    //       try {
    //         ctx.cookies.set(refreshCookieName, createRefreshToken(user.id, "user", user.tokenVersion), { httpOnly: true });
    //         const token = createAccessToken(user.id, "user");
    //         console.log("token", token);
    //         return { accessToken: token, user };
    //       } catch (err) {
    //         console.log(err);
    //       }
    //     }
    //   }
    // } else if (type === "player") {
    //   console.log("In Type Player");
    //   let players = await prisma.player.findMany();
    //   console.log(players);
    //   const player = (await prisma.player.findFirst({
    //     where: {
    //       name: {
    //         equals: name,
    //       },
    //     },
    //   })) as Player;
    //   console.log("result", player);
    //   if (player) {
    //     console.log("Player...", player);
    //     //const valid = await bcrypt.compare(pwd, user.password);
    //     const valid = pwd === player.password;
    //     if (valid) {
    //       try {
    //         //ctx.cookies.set(refreshCookieName, createRefreshToken(player.id, "player", player.tokenVersion), { httpOnly: true });
    //         const token = createAccessToken(player.id, "player");
    //         console.log("token", token);
    //         return { accessToken: token, player };
    //       } catch (err) {
    //         console.log(err);
    //       }
    //     }
    //   }
    // }

    return null;
  }

  @Mutation(() => Boolean)
  async refreshToken(@Ctx() { ctx, prisma }: MyContext) {
    // const token = ctx.cookies.get(refreshCookieName);
    // if (!token) return false;

    // let payload: any = null;
    // payload = verifyRefreshToken(token);

    // if (!payload) return false;

    // if (payload.type === "player") {
    //   // Valid refresh token, so find player and create new tokens
    //   const player = (await prisma.player.findUnique({
    //     where: {
    //       id: payload.id,
    //     },
    //   })) as Player;
    //   if (!player) return false;

    //   // Send new refresh token in cookie
    //   ctx.cookies.set(refreshCookieName, createRefreshToken(player.id, "player", player.tokenVersion), { httpOnly: true });

    //   // Send new access token as a response
    //   ctx.locals.accessToken = createAccessToken(player.id, "player");
    // } else if (payload.type === "user") {
    //   // Valid refresh token, so find user and create new tokens
    //   const user = (await prisma.user.findUnique({
    //     where: {
    //       id: payload.userId,
    //     },
    //   })) as User;
    //   if (!user) return false;

    //   // Send new refresh token in cookie
    //   ctx.cookies.set(refreshCookieName, createRefreshToken(user.id, "user", user.tokenVersion), { httpOnly: true });

    //   // Send new access token as a response
    //   ctx.locals.accessToken = createAccessToken(user.id, "user");
    // }
    return true;
  }
}

export default AuthResolver;
