const postPutJSON = async (url, data, method) => {
  const methodType = method === "PUT" ? "PUT" : "POST";
  try {
    const response = await fetch(url, {
      method: methodType,
      headers: {
        "Content-Type": "application/json",
      },
      credentials: "include",
      body: JSON.stringify(data),
    });
    if (!response.ok) {
      console.error("Error:", response);
      return null;
    }
    const result = await response.json();
    console.log("Success:", result);
    return result;
  } catch (error) {
    console.error("Error:", error);
  }
};

export const getjSON = async (url) => {
  try {
    const response = await fetch(url, {
      method: "GET",
      headers: {
        Accept: "application/json",
        "Content-Type": "application/x-www-form-urlencoded",
      },
      credentials: "include",
    });

    if (!response.ok) {
      const errorData = await response.json();
      console.error("Error:", errorData);
      throw new Error(`Request failed: ${errorData.reason}`);
    }

    const result = await response.json();
    console.log("Success:", result);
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
