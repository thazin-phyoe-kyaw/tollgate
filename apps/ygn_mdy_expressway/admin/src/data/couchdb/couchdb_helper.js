const couchdb_server = window._env_.DATA_API | "http://localhost:5984";
const couchdb_session = "tgms.session";

export const login = async (username, password) => {
  try {
    const response = await fetch(`${couchdb_server}/_session`, {
      method: "POST",
      headers: {
        "Content-Type": "application/x-www-form-urlencoded",
      },
      body: `name=${encodeURIComponent(username)}&password=${encodeURIComponent(password)}`,
      credentials: "include",
    });
    if (!response.ok) throw new Error("Login failed");
    const data = await response.json();

    // Assuming 'data' contains session details, e.g., a token
    localStorage.setItem(couchdb_session, JSON.stringify(data));

    return data;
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
    //setAuth(null); // Update state to reflect logged out status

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

export const addDocument = async (doc, database) => {
  try {
    const response = await fetch(`${couchdb_server}/${database}`, {
      method: "POST",
      headers: {
        "Content-Type": "application/json",
        Accept: "application/json",
      },
      body: JSON.stringify(doc),
      credentials: "include",
    });
    if (!response.ok) throw new Error("Failed to add document");
    const data = await response.json();
    return data;
  } catch (error) {
    console.error("Error adding document:", error);
    throw error;
  }
};

export const removeDocument = async (id, rev, database) => {
  try {
    const response = await fetch(`${couchdb_server}/${database}/${id}?rev=${rev}`, {
      method: "DELETE",
      headers: {
        Accept: "application/json",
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
