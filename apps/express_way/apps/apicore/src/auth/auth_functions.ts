import { JwtPayload, Secret, sign, verify, VerifyErrors } from "jsonwebtoken";
import { User } from "@generated/type-graphql";

export const createAccessToken = (user: User) => {
  return sign({ userId: user.id }, process.env.ACCESS_TOKEN_SECRET!, { expiresIn: "15m" });
};

export const createRefreshToken = (user: User) => {
  return sign({ userId: user.id, tokenVersion: user.tokenVersion }, process.env.REFRESH_TOKEN_SECRET!, { expiresIn: "7d" });
};

export const verifyAccessToken = (token: string): string | JwtPayload | null => {
  try {
    return verify(token, process.env.ACCESS_TOKEN_SECRET!);
  } catch (err) {
    console.log(err);
    return null;
  }
};

export const verifyRefreshToken = (token: string) => {
  try {
    return verify(token, process.env.REFRESH_TOKEN_SECRET!);
  } catch (err) {
    return null; // return null if token is expired or invalid
  }
};
