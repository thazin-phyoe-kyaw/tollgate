import { Resolver, ArgsType, Field, Args, Query, Mutation, ID, Float, Int, Ctx, Arg, ObjectType, Authorized } from "type-graphql";
import { User } from "@generated/type-graphql";
import bcrypt from "bcryptjs";
import { createAccessToken, createRefreshToken, verifyRefreshToken } from "../auth/auth_functions";
import { MyContext } from "../interfaces";

const refreshCookieName = "jid";

@ArgsType()
export class SignInArgs {
  @Field((type) => String, { nullable: false })
  name!: string;

  @Field((type) => String, { nullable: false })
  pwd!: string;
}

@ObjectType()
export class SignInResponse {
  @Field((type) => String)
  accessToken?: string;

  @Field()
  user?: User;
}

@Resolver()
class AuthResolver {
  @Query(() => String)
  greet(): String {
    return "Hello!";
  }
  @Mutation((returns) => SignInResponse, { nullable: true })
  async signIn(@Ctx() { ctx, prisma }: MyContext, @Args() { name, pwd }: SignInArgs): Promise<SignInResponse | null> {
    console.log({ name, pwd });
    const user = (await prisma.user.findFirst({
      where: {
        name: {
          equals: name,
        },
      },
    })) as User;
    if (user) {
      console.log("User...", user);
      const valid = await bcrypt.compare(pwd, user.password);
      //const valid = pwd === user.password;
      if (valid) {
        ctx.cookies.set(refreshCookieName, createRefreshToken(user), { httpOnly: true });
        const token = createAccessToken(user);
        return { accessToken: token, user };
      }
    }

    return null;
  }

  @Mutation(() => Boolean)
  async refreshToken(@Ctx() { ctx, prisma }: MyContext) {
    const token = ctx.cookies[refreshCookieName];
    if (!token) return false;

    let payload: any = null;
    payload = verifyRefreshToken(token);

    if (!payload) return false;

    // Valid refresh token, so find user and create new tokens
    const user = (await prisma.user.findUnique({
      where: {
        id: payload.userId,
      },
    })) as User;
    if (!user) return false;

    // Send new refresh token in cookie
    ctx.cookies.set(refreshCookieName, createRefreshToken(user), { httpOnly: true });

    // Send new access token as a response
    ctx.locals.accessToken = createAccessToken(user);
    return true;
  }
}
