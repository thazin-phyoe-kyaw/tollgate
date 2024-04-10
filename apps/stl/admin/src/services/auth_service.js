import axios from "axios";
import constants, { axiosConfig } from "../constants";
import { postReq } from "../helpers/axios_helpers";

export const requestOTP = async (phoneNo) => {
  const data = {
    phoneNumber: phoneNo,
    app: "console",
  };

  const respData = await postReq(constants.requestOTPUrl, data);
  return respData;
};

export const veriftOTP = async (id, code) => {
  const data = {
    id,
    code,
    app: "console",
  };

  const respData = await postReq(constants.verifyOTPUrl, data);
  return respData;
};

// export const refreshToken = async (user) => {
//   //const user = await localforage.getItem("user");
//   if (user) {
//     const respData = await postReq(constants.refreshTokenApi, {
//       headers: { refreshtoken: user.refreshToken },
//     });
//     return respData;
//   }

//   return null;
// };
