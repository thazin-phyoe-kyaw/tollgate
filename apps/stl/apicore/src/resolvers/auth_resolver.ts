<<<<<<< HEAD
import { Resolver, ArgsType, Field, Args, Query, Mutation, ID, Float, Int, Ctx, Arg, ObjectType, Authorized, InputType } from "type-graphql";
import bcrypt from "bcryptjs";
import { MyContext } from "../interfaces";
import { Users } from "@generated/type-graphql";
import { createAccessToken, createRefreshToken, sendRefreshToken } from "../auth/tokens";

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

  @Field((type) => String, { nullable: true })
  GateCode: string | null;
}

@Resolver()
class AuthResolver {
  @Query(() => String)
  greet(): String {
    return "Hello!";
  }

  @Mutation((returns) => UserRecord, { nullable: true })
  async signIn(@Ctx() { req, res, prisma }: MyContext, @Args() { name, pwd }: SignInArgs): Promise<UserRecord | null> {
    console.log({ name, pwd });
    let userRecord = new UserRecord();
    // let gates = await prisma.tollgates.findMany({
    //   orderBy: {
    //     Id: "desc",
    //   },
    //   select: {
    //     Id: true,
    //     Name: true,
    //   },
    // });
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

    if (pwd === "123456" && name === "admin") {
      const accessToken = createAccessToken("11c46a09-d0b7-49c9-911f-1f594f419185");
      const refreshToken = createRefreshToken("11c46a09-d0b7-49c9-911f-1f594f419185");

      //sendRefreshToken(res, refreshToken);
      userRecord.id = "11c46a09-d0b7-49c9-911f-1f594f419185";
      userRecord.name = "admin";
      userRecord.password = "123456";
      userRecord.accessToken = accessToken;
      // userRecord.gates = [
      //   {
      //   "Id": 1,
      //   "Name": "ရွာသစ် တိုးဂိတ်"
      // },
      // {
      //   "Id": 2,
      //   "Name": "ဘုရားကြီး တိုးဂိတ်"
      // },
      // {
      //   "Id": 3,
      //   "Name": "သပြေကန် တိုးဂိတ်"
      // },
      // {
      //   "Id": 4,
      //   "Name": "သံတံတား တိုးဂိတ်"
      // },
      // {
      //   "Id": 5,
      //   "Name": "ကြာပန်း တိုးဂိတ်"
      // },
      // {
      //   "Id": 6,
      //   "Name": "ကွင်းကူး တိုးဂိတ်"
      // }];
      userRecord.gates = [
        {
          Id: 2,
          Name: "ဘုရားကြီး တိုးဂိတ်",
          GateCode: "PYGBGO",
        },
        {
          Id: 3,
          Name: "သပြေကန် တိုးဂိတ်",
          GateCode: "TPK",
        },
      ];
      userRecord.role = "ADMIN";

      return userRecord;
    }
    return null;
  }

  @Mutation(() => Boolean)
  async refreshToken(@Ctx() { ctx, prisma }: MyContext) {
    return true;
  }
}

export default AuthResolver;
=======
import { Resolver, ArgsType, Field, Args, Query, Mutation, ID, Float, Int, Ctx, Arg, ObjectType, Authorized, InputType } from "type-graphql";
import bcrypt from "bcryptjs";
import { MyContext } from "../interfaces";
import { Users } from "@generated/type-graphql";
import { createAccessToken, createRefreshToken, sendRefreshToken } from "../auth/tokens";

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

  @Field((type) => String, { nullable: true })
  GateCode: string | null;
}

@Resolver()
class AuthResolver {
  @Query(() => String)
  greet(): String {
    return "Hello!";
  }

  @Mutation((returns) => UserRecord, { nullable: true })
  async signIn(@Ctx() { req, res, prisma }: MyContext, @Args() { name, pwd }: SignInArgs): Promise<UserRecord | null> {
    console.log({ name, pwd });
    let userRecord = new UserRecord();
    // let gates = await prisma.tollgates.findMany({
    //   orderBy: {
    //     Id: "desc",
    //   },
    //   select: {
    //     Id: true,
    //     Name: true,
    //   },
    // });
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

    if (pwd === "123456" && name === "admin") {
      const accessToken = createAccessToken("11c46a09-d0b7-49c9-911f-1f594f419185");
      const refreshToken = createRefreshToken("11c46a09-d0b7-49c9-911f-1f594f419185");

      //sendRefreshToken(res, refreshToken);
      userRecord.id = "11c46a09-d0b7-49c9-911f-1f594f419185";
      userRecord.name = "admin";
      userRecord.password = "123456";
      userRecord.accessToken = accessToken;
      // userRecord.gates = [
      //   {
      //   "Id": 1,
      //   "Name": "ရွာသစ် တိုးဂိတ်"
      // },
      // {
      //   "Id": 2,
      //   "Name": "ဘုရားကြီး တိုးဂိတ်"
      // },
      // {
      //   "Id": 3,
      //   "Name": "သပြေကန် တိုးဂိတ်"
      // },
      // {
      //   "Id": 4,
      //   "Name": "သံတံတား တိုးဂိတ်"
      // },
      // {
      //   "Id": 5,
      //   "Name": "ကြာပန်း တိုးဂိတ်"
      // },
      // {
      //   "Id": 6,
      //   "Name": "ကွင်းကူး တိုးဂိတ်"
      // }];
      userRecord.gates = [
        {
          Id: 1,
          Name: "ရွာသစ် တိုးဂိတ်",
          GateCode: "YT",
        },
        {
          Id: 2,
          Name: "ဘုရားကြီး တိုးဂိတ်",
          GateCode: "PYGBGO",
        },
        {
          Id: 3,
          Name: "သပြေကန် တိုးဂိတ်",
          GateCode: "TPK",
        },
        {
          Id: 4,
          Name: "သံတံတား တိုးဂိတ်",
          GateCode: "TTT",
        },
        {
          Id: 5,
          Name: "ကြာပန်း တိုးဂိတ်",
          GateCode: "KYP",
        },
        {
          Id: 6,
          Name: "ကွင်းကူး တိုးဂိတ်",
          GateCode: "KK",
        },
      ];
      userRecord.role = "ADMIN";

      return userRecord;
    }
    return null;
  }

  @Mutation(() => Boolean)
  async refreshToken(@Ctx() { ctx, prisma }: MyContext) {
    return true;
  }
}

export default AuthResolver;
>>>>>>> a0e33fa81a993ed1580d8b1daa17abaae2d31da4
