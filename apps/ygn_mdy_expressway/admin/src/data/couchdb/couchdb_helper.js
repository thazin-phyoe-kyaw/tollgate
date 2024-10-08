import { getjSON, postJSON, putJSON } from "../../helpers/http_util";

const couchdb_server = window._env_.DATA_API || "http://localhost:5984";
console.log("Username:", window._env_.USERNAME);
console.log("Password:", window._env_.USERNAME);
console.log("Password:", window._env_.DATA_API);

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
    const authSession = response.headers.get("set-cookie")?.match(/AuthSession=([^;]+)/)?.[1];
    if (authSession) {
      // Store the AuthSession token or use it directly in requests
      document.cookie = `AuthSession=${authSession}; path=/;`;
    }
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
      throw new Error(`Login failed: ${errorData.reason}`);
    }

    const responseData = await response.json();
    const sessionData = { name: responseData.name, roles: responseData.roles };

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

export const logout = async () => {
  try {
    const response = await fetch(`${couchdb_server}/_session`, {
      method: "DELETE",
      credentials: "include",
    });
    if (!response.ok) throw new Error("Logout failed");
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

export const getDocsBySelector = async (database, selector) => {
  console.log("Selector", selector);
  console.log(couchdb_server);
  const url = `${couchdb_server}/${database}/_find`;
  const response = await postJSON(url, selector);
  //console.log(response);
  return response.docs;
};

export const getDocuments = async (database) => {
  try {
    const url = `${couchdb_server}/${database}/_all_docs?include_docs=true`;
    console.log(`Fetching documents from: ${url}`);

    const response = await getjSON(url);

    if (!response || response.error) {
      console.error("Failed to fetch documents:", response);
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

export const getDocumentById = async (database, id) => {
  const url = `${couchdb_server}/${database}/${id}`;
  const response = await getjSON(url);
  console.log(response);
  return response;
};

export const getDocumentRevById = async (database, id) => {
  const url = `${couchdb_server}/${database}/${id}`;
  const response = await getjSON(url);
  console.log(response);
  return response._rev;
};

export const getViewDocuments = async (designDoc, viewName, order, limit) => {
  const orderStr = order === "desc" ? `&descending=${order}` : "";
  const url = `${couchdb_server}/database/toll_records/_design/${designDoc}/_view/${viewName}?${orderStr}&limit=${limit}`;
  const response = await getjSON(url);
  console.log(response);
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

export const addDocument = async (doc, database) => {
  try {
    const url = `${couchdb_server}/${database}`;
    const response = await postJSON(url, doc);
    return response;
  } catch (error) {
    console.error("Error adding document:", error);
    throw error;
  }
};

export const updateDocument = async (database, doc) => {
  try {
    const existingDoc = await getDocumentById(database, doc._id);
    doc._rev = existingDoc._rev;

    const url = `${couchdb_server}/${database}/${doc._id}`;
    const response = await putJSON(url, doc);

    return response.data;
  } catch (error) {
    console.error("Error updating document:", error);
    throw error;
  }
};


export const removeDocument = async (id, rev, database) => {
  const username = import.meta.env. VITE_DB_USERNAME;
  const password = import.meta.env.VITE_DB_PASSWORD;
  const base64Credentials = btoa(`${username}:${password}`);  

  console.log(rev);
  console.log(database);
  console.log(`${couchdb_server}/${database}/${id}?rev=${rev}`);

  try {
    if (!rev) {
      rev = await getDocumentRevById(database, id);
    }
    const url = `${couchdb_server}/${database}/${id}?rev=${rev}`;
    const response = await fetch(url, {
      method: "DELETE",
      headers: {
        Accept: "application/json",
        Authorization: `Basic ${base64Credentials}`, 
      },
      credentials: "include",  
    });
    if (!response.ok) throw new Error("Failed to delete document");
    const data = await response.json();
    return data;
  } catch (error) {
    console.error("Error deleting document:", error);
    throw error;
  }
};

// export const removeDocument = async (id, rev, database) => {
//   console.log(rev)
//   console.log(database)
//   console.log(`${couchdb_server}/${database}/${id}?rev=${rev}`)
//   try {
//     if (!rev) {
//       rev = await getDocumentRevById(database, id);
//     }
//     const url = `${couchdb_server}/${database}/${id}?rev=${rev}`;
//     const response = await fetch(url, {
//       method: "DELETE",
//       headers: {
//         Accept: "application/json",
//       },
//       credentials: "include",
//     });
//     if (!response.ok) throw new Error("Failed to delete document");
//     const data = await response.json();
//     return data;
//   } catch (error) {
//     console.error("Error deleting document:", error);
//     throw error;
//   }
// };
