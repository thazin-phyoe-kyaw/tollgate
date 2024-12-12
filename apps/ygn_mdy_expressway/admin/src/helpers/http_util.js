console.log("Username:", window._env_.USERNAME);
console.log("Password:", window._env_.PASSWORD);
const _base64Credentials = btoa(`${window._env_.USERNAME}:${window._env_.PASSWORD}`);
console.log("Base64 Credentials:", _base64Credentials);
const _headers = {
  Accept: "application/json",
  "Content-Type": "application/json",
  Authorization: "Basic " + _base64Credentials,
  // credentials: "include"
};

const postPutJSON = async (url, data, method) => {
  const methodType = method === "PUT" ? "PUT" : "POST";
  try {
    const response = await fetch(url, {
      method: methodType,
      headers: _headers,
      credentials: "include",
      body: JSON.stringify(data),
    });
    if (!response.ok) {
      console.error("Error:", response);
      return response;
    }
    const result = await response.json();
    //console.log("Success:", result);
    return result;
  } catch (error) {
    console.error("Error:", error);
  }
};

export const getjSON = async (url) => {
  console.log(url);
  try {
    const response = await fetch(url, {
      method: "GET",
      headers: _headers,
      credentials: "include",
    });

    if (!response.ok) {
      //console.error("ErrorRaw:", response);
      const errorData = await response.json();
      console.error("Error:", errorData);
      return response;
      //throw new Error(`Request failed: ${errorData.reason}`);
    }

    const result = await response.json();
    // console.log("Success:", result);
    return result;
  } catch (error) {
    console.error("Error:", error);
    return null;
  }
};

export const postJSON = async (url, data) => {
  return await postPutJSON(url, data, "POST");
};

export const putJSON = async (url, data) => {
  return await postPutJSON(url, data, "PUT");
};
