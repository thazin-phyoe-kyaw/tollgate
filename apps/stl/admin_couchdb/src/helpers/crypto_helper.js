export const generateKey = async () => {
  const key = await crypto.subtle.generateKey(
    {
      name: "AES-GCM",
      length: 256,
    },
    true,
    ["encrypt", "decrypt"]
  );
  return key;
};

export const exportKey = async (key) => {
  const exported = await crypto.subtle.exportKey("jwk", key);
  return JSON.stringify(exported);
};

export const importKey = async (jwkKey) => {
  const key = await crypto.subtle.importKey(
    "jwk",
    JSON.parse(jwkKey),
    {
      name: "AES-GCM",
    },
    true,
    ["encrypt", "decrypt"]
  );
  return key;
};

export const encryptData = async (key, data) => {
  const iv = crypto.getRandomValues(new Uint8Array(12)); // Initialization vector
  const encodedData = new TextEncoder().encode(data);

  const encryptedData = await crypto.subtle.encrypt(
    {
      name: "AES-GCM",
      iv: iv,
    },
    key,
    encodedData
  );

  return {
    iv: iv,
    encryptedData: encryptedData,
  };
};

export const decryptData = async (key, encryptedData, iv) => {
  const decryptedData = await crypto.subtle.decrypt(
    {
      name: "AES-GCM",
      iv: iv,
    },
    key,
    encryptedData
  );

  console.log(decryptedData);
  return new TextDecoder().decode(decryptedData);
};

export const arrayBufferToBase64 = (buffer) => {
  let binary = "";
  const bytes = new Uint8Array(buffer);
  const len = bytes.byteLength;
  for (let i = 0; i < len; i++) {
    binary += String.fromCharCode(bytes[i]);
  }
  return window.btoa(binary);
};

export const base64ToArrayBuffer = (base64) => {
  const binaryString = window?.atob(base64);
  const len = binaryString.length;
  const bytes = new Uint8Array(len);
  for (let i = 0; i < len; i++) {
    bytes[i] = binaryString.charCodeAt(i);
  }
  return bytes.buffer;
};
