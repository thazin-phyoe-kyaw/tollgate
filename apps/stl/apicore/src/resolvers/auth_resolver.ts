import { Resolver, ArgsType, Field, Args, Query, Mutation, ID, Float, Int, Ctx, Arg, ObjectType, Authorized, InputType } from "type-graphql";
import bcrypt from "bcryptjs";
import { createAccessToken, createRefreshToken, verifyRefreshToken } from "../auth/auth_functions";
import { MyContext } from "../interfaces";
import { Users } from "@generated/type-graphql";

const refreshCookieName = "cby";

@ArgsType()
export class SignInArgs {
  @Field((type) => String, { nullable: false })
  name!: string;

  @Field((type) => String, { nullable: false })
  pwd!: string;
}

// @ObjectType()
// export class SignInResponse {
//   @Field({ nullable: true })
//   accessToken?: string;

//   @Field({ nullable: true })
//   user?: UserRecord;
// }

@ObjectType()
export class UserRecord {
  @Field({ nullable: true })
  id: string;

  @Field({ nullable: true })
  password: string;

  @Field({ nullable: true })
  name: string;

  @Field({ nullable: true })
  role: string;

  @Field({ nullable: true })
  accessToken?: string;

  @Field((type) => [Gates], { nullable: false })
  gates?: Gates[];
}

@ObjectType()
export class Gates {
  @Field((type) => Number, { nullable: false })
  Id?: number | 0;

  @Field((type) => String, { nullable: true })
  Name: string | null;
}

@Resolver()
class AuthResolver {
  @Query(() => String)
  greet(): String {
    return "Hello!";
  }

  @Mutation((returns) => UserRecord, { nullable: true })
  async signIn(@Ctx() { ctx, prisma }: MyContext, @Args() { name, pwd }: SignInArgs): Promise<UserRecord | null> {
    console.log({ name, pwd });
    let userRecord = new UserRecord();
    let gates = await prisma.tollgates.findMany({
      orderBy: {
        Id: "desc",
      },
      select: {
        Id: true,
        Name: true,
      },
    });
    // const user = (await prisma.users.findFirst({
    //   where: {
    //     AND: [
    //       {
    //         Name: {
    //           equals: name,
    //         },
    //       },
    //     ],
    //   },
    // })) as Users;

    if (pwd === "123456" && name === "admin" && gates) {
      const token = createAccessToken("11c46a09-d0b7-49c9-911f-1f594f419185", "user");

      userRecord.id = "11c46a09-d0b7-49c9-911f-1f594f419185";
      userRecord.name = "admin";
      userRecord.password = "123456";
      userRecord.accessToken = token;
      userRecord.gates = gates;
      userRecord.role = "Admin";
      return userRecord;
    }
    return null;
  }

  @Mutation(() => Boolean)
  async refreshToken(@Ctx() { ctx, prisma }: MyContext) {
    // const token = ctx.cookies.get(refreshCookieName);
    // if (!token) return false;

    // let payload: any = null;
    // payload = verifyRefreshToken(token);

    // if (!payload) return false;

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
