import { createDoc, deleteDoc, getDocById, getDocs, getDocsBySingleSelector, updateDoc } from "./helpers";

export const getUserById = async (id) => {
  const doc = await getDocById("users", id);
  return doc;
};

export const getUserByName = async (username) => {
  const docs = await getDocsBySingleSelector("users", "name", username);
  console.log(docs);
  if (docs.length === 0) {
    return null;
  }
  return docs[0];
};

export const createUser = async (user) => {
  const data = await createDoc("users", user);
  return data;
};

export const updateUser = async (user) => {
  const resp = await updateDoc("users", user, user._id);
  return resp;
};

export const deleteUser = async (user) => {
  const resp = await deleteDoc("users", user._id, user._rev);
  return resp;
};

export const getUsers = async () => {
  const docs = await getDocs("users");
  return docs;
};

// export const loginUser = async (user) => {
//   const response = await fetch(`${window._env_.DB_URL}/_session`, {
//     method: "POST",
//     headers: {
//       "Content-Type": "application/x-www-form-urlencoded",
//     },
//     body: `name=${user.name}&password=${user.password}`,
//   });

//   if (response.ok) {
//     const authCookie = response.headers.get("Set-Cookie");
//     const authCookieValue = authCookie.split(";")[0];
//   }
// };
