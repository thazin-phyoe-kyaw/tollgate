import { Response } from "express";
import { sign } from "jsonwebtoken";

export const createAccessToken = (user: any) => {
  return sign({ userId: user }, process.env.ACCESS_TOKEN_SECRET!, { expiresIn: "15m" });
};

export const createRefreshToken = (user: string) => {
  return sign({ userId: user }, process.env.REFRESH_TOKEN_SECRET!, { expiresIn: "7d" });
};

export const sendRefreshToken = (res: any, token: string) => {
  res.cookie("tgmsjid", token, {
    httpOnly: true,
    path: "/refresh_token",
  });
};
