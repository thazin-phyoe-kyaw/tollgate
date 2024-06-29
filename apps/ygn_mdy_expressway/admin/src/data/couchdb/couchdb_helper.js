import { arrayBufferToBase64, base64ToArrayBuffer, decryptData, encryptData, exportKey, generateKey, importKey } from "../../helpers/crypto_helper";
import { getjSON, postJSON, putJSON } from "../../helpers/http_util";

const couchdb_server = window._env_.DATA_API || "http://localhost:5984";
// const couchdb_server = window._env_.DATA_API || "http://192.168.100.200";
const couchdb_session = "tgms.session";

export const login_old = async (username, password) => {
  try {
    const url = `${couchdb_server}/_session`;
    const response = await fetch(url, {
      method: "POST",
      headers: {
        Accept: "application/json",
        "Content-Type": "application/x-www-form-urlencoded",
      },
      body: `name=${encodeURIComponent(username)}&password=${encodeURIComponent(password)}`,
      credentials: "include",
    });
    if (!response.ok) throw new Error("Login failed");

    const responseData = await response.json();
    const data = { name: responseData.name, roles: responseData.roles };
    console.log(data);
    // Assuming 'data' contains session details, e.g., a token
    localStorage.setItem(couchdb_session, JSON.stringify(data));

    return data;
  } catch (error) {
    console.error("Error logging in:", error);
    throw error;
  }
};

export const login = async (username, password) => {
  try {
    const key = await generateKey();

    const url = `${couchdb_server}/_session`;
    const response = await fetch(url, {
      method: "POST",
      headers: {
        Accept: "application/json",
        "Content-Type": "application/x-www-form-urlencoded",
      },
      body: `name=${encodeURIComponent(username)}&password=${encodeURIComponent(password)}`,
      credentials: "include",
    });

    if (!response.ok) {
      const errorData = await response.json();
      console.error("Error:", errorData);
      //throw new Error(`Login failed: ${errorData.reason}`);
      return response;
    }

    const responseData = await response.json();

    const { iv, encryptedData } = await encryptData(key, JSON.stringify({ username, password }));

    const exportedKey = await exportKey(key);
    const enc = { e: arrayBufferToBase64(encryptedData), i: arrayBufferToBase64(iv), k: exportedKey };
    console.log(enc);
    const sessionData = { Status: response.Status, name: responseData.name, roles: responseData.roles, e: enc };

    // Store session data securely in localStorage
    localStorage.setItem(couchdb_session, JSON.stringify(sessionData));

    // Extract and store the AuthSession cookie manually if necessary
    const authSession = response.headers.get("set-cookie")?.match(/AuthSession=([^;]+)/)?.[1];
    if (authSession) {
      document.cookie = `AuthSession=${authSession}; path=/;`;
    }

    return sessionData;
  } catch (error) {
    console.error("Error logging in:", error);
    throw error;
  }
};

export const relogin = async () => {
  const sessionData = getSessionFromStorage();
  console.log(sessionData);
  const enc = sessionData.e;

  console.log(enc);
  const iv = base64ToArrayBuffer(enc.i);
  const encryptedData = base64ToArrayBuffer(enc.e);
  const importedKey = await importKey(enc.k);

  console.log(importedKey);
  const decryptedData = await decryptData(importedKey, encryptedData, iv);
  console.log(decryptedData);
  const data = JSON.parse(decryptedData)
  await login(data.username, data.password);
};

export const logout = async () => {
  try {
    const response = await fetch(`${couchdb_server}/_session`, {
      method: "DELETE",
      credentials: "include",
    });
    if (!response.ok) {
      return response;
      //throw new Error("Logout failed");
    }
    const data = await response.json();

    localStorage.removeItem(couchdb_session); // Clear session from localStorage

    return data;
  } catch (error) {
    console.error("Error logging out:", error);
    throw error;
  }
};

export const checkAuth = async () => {
  try {
    const response = await fetch(`${couchdb_server}/_session`, {
      credentials: "include",
    });
    const data = await response.json();
    return data;
  } catch (error) {
    console.error("Error checking authentication status:", error);
    return null;
  }
};

export const getSessionFromStorage = () => {
  const sessionData = localStorage.getItem(couchdb_session);
  return sessionData ? JSON.parse(sessionData) : null;
};

export const getDocsBySingleSelector = async (database, selectorName, selectorValue) => {
  const data = await getDocsBySelector(database, {
    selector: { [selectorName]: selectorValue },
  });
  console.log(data);
  return data;
};

export const getDocsBySelector = async (database, selector, retries = 1) => {
  console.log(selector);
  console.log(couchdb_server);
  const url = `${couchdb_server}/${database}/_find`;
  const response = await postJSON(url, selector);
  console.log(response);
  if (response.status === 401 && retries > 0) {
    console.log("Session expired. Attempting to re-login...");
    await relogin();
    return getDocsBySelector(database, selector, retries - 1);
  }
  return response.docs;
};

export const getDocuments = async (database, retries = 1) => {
  try {
    const url = `${couchdb_server}/${database}/_all_docs?include_docs=true`;
    console.log(`Fetching documents from: ${url}`);

    const response = await getjSON(url);

    if (!response || !response.ok === false) {
      if (response.status === 401 && retries > 0) {
        console.log("Session expired. Attempting to re-login...");
        await relogin();
        return getDocuments(database, retries - 1);
      }
      if (response.error) {
        console.error("Failed to fetch documents:", response);
      }

      return [];
    }

    if (response.rows.length === 0) {
      console.log("No documents found.");
      return [];
    }

    const documents = response.rows.filter((row) => !row.id.startsWith("_design/")).map((row) => row.doc);

    console.log("Documents fetched successfully:", documents);
    return documents;
  } catch (error) {
    console.error("Error fetching documents:", error);
    return [];
  }
};

export const getDocumentById = async (database, id, retries = 1) => {
  const url = `${couchdb_server}/${database}/${id}`;
  const response = await getjSON(url);
  if (response.status === 401 && retries > 0) {
    await relogin();
    return getDocumentById(database, id, retries - 1);
  }
  console.log(response);
  return response;
};

export const getDocumentRevById = async (database, id, retries = 1) => {
  const url = `${couchdb_server}/${database}/${id}`;
  const response = await getjSON(url);
  if (response.status === 401 && retries > 0) {
    await relogin();
    return getDocumentRevById(database, id, retries - 1);
  }
  console.log(response);
  return response._rev;
};

export const getViewDocuments = async (designDoc, viewName, order, limit, retries = 1) => {
  const orderStr = order === "desc" ? `&descending=${order}` : "";
  const url = `${couchdb_server}/database/toll_records/_design/${designDoc}/_view/${viewName}?${orderStr}&limit=${limit}`;
  const response = await getjSON(url);
  console.log(response);
  if (response.status === 401 && retries > 0) {
    await relogin();
    return getViewDocuments(designDoc, viewName, order, limit, retries - 1);
  }
  if (response.error) {
    return [];
  }
  console.log(response);
  if (response.rows.length === 0) {
    return [];
  }

  const documents = response.rows.filter((row) => !row.id.startsWith("_design/")).map((row) => row.doc);
  return documents;
};

export const addDocument = async (doc, database, retries = 1) => {
  try {
    const url = `${couchdb_server}/${database}`;
    const response = await postJSON(url, doc);
    if (response.status === 401 && retries > 0) {
      await relogin();
      return addDocument(doc, database, retries - 1);
    }
    return response;
  } catch (error) {
    console.error("Error adding document:", error);
    throw error;
  }
};

export const updateDocument = async (database, doc, id, retries = 1) => {
  try {
    if (!id) {
      return null;
    }
    const url = `${couchdb_server}/${database}/${id}`;
    const response = await putJSON(url, doc);
    if (response.status === 401 && retries > 0) {
      await relogin();
      return updateDocument(database, doc, id, retries - 1);
    }
    console.log(response);
    return response;
  } catch (error) {
    console.error("Error adding document:", error);
    throw error;
  }
};

export const removeDocument = async (id, rev, database, retries = 1) => {
  try {
    if (!rev) {
      rev = await getDocumentRevById(database, id);
    }
    const url = `${couchdb_server}/${database}/${id}?rev=${rev}`;
    const response = await fetch(url, {
      method: "DELETE",
      headers: {
        Accept: "application/json",
      },
      credentials: "include",
    });
    if (response.status === 401 && retries > 0) {
      await relogin();
      return removeDocument(id, rev, database, retries - 1);
    }
    if (!response.ok) throw new Error("Failed to delete document");
    const data = await response.json();
    return data;
  } catch (error) {
    console.error("Error deleting document:", error);
    throw error;
  }
};
