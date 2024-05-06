import { JwtPayload, Secret, sign, verify, VerifyErrors } from "jsonwebtoken";
// import { User, Player } from "@generated/type-graphql";

export const createAccessToken = (id: String, type: String) => {
  return sign({ id, type }, process.env.ACCESS_TOKEN_SECRET!, { expiresIn: "15m" });
};

export const createRefreshToken = (id: String, type: String, tokenVersion: Number) => {
  return sign({ id, type, tokenVersion }, process.env.REFRESH_TOKEN_SECRET!, { expiresIn: "7d" });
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
