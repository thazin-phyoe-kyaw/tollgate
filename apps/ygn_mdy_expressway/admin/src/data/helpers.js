// import axios from "axios";
// import { createId } from "@paralleldrive/cuid2";
// //import EventSource from "eventsource";

// //admin:123456
// //YWRtaW46MTIzNDU2

// const _base64Credentials = btoa(
//   `${window._env_.DB_USERNAME}:${window._env_.DB_PASSWORD}`
// );
// const _headers = {
//   Accept: "application/json",
//   "Content-Type": "application/json",
//   // credentials: "include",
//   Authorization: "Basic " + _base64Credentials,
//   //Referer: "http://localhost:5984",
//   // "X-Forwarded-Host": "localhost:5174",
//   // "Access-Control-Allow-Origin": "*",
//   // "Access-Control-Allow-Methods": "GET, POST, PUT, DELETE, OPTIONS",
//   // "Access-Control-Allow-Headers": "Content-Type, Access-Control-Allow-Headers, Authorization, X-Requested-With",
// };

// export const getDocsBySingleSelector = async (
//   collection,
//   selectorName,
//   selectorValue
// ) => {
//   const data = await getDocsBySelector(collection, {
//     selector: { [selectorName]: selectorValue },
//   });

//   return data;
// };

// export const getDocsBySelector = async (collection, selector) => {
//   const response = await axios({
//     url: `${window._env_.DB_URL}/${collection}/_find`,
//     method: "POST",
//     headers: _headers,
//     data: selector,
//   });

//   const data = response.data;

//   return data?.docs;
// };

// export const getDocs = async (collection) => {
//   console.log(_headers);

//   const response = await axios({
//     url: `${window._env_.DB_URL}/${collection}/_all_docs?include_docs=true`,
//     method: "GET",
//     mode: "cors",
//     headers: {
//       Accept: "application/json",
//       //"Content-Type": "application/json",
//       Authorization: "Basic " + _base64Credentials,
//     },
//   });

//   const data = response.data;
//   if (data.error) {
//     return [];
//   }

//   if (data.rows.length === 0) {
//     return [];
//   }

//   const documents = data.rows
//     .filter((row) => !row.id.startsWith("_design/"))
//     .map((row) => row.doc);
//   return documents;
// };

// export const getDocById = async (collection, id) => {
//   const response = await axios({
//     url: `${window._env_.DB_URL}/${collection}/${id}`,
//     method: "GET",
//     headers: _headers,
//   });
//   const data = response.data;
//   return data;
// };

// export const getDocRevById = async (collection, id) => {
//   const response = await axios({
//     url: `${window._env_.DB_URL}/${collection}/${id}`,
//     method: "GET",
//     headers: _headers,
//   });
//   const data = response.data;
//   return data._rev;
// };

// export const createDoc = async (collection, doc, id) => {
//   if (!id) {
//     if (doc._id) {
//       id = doc._id;
//     } else {
//       id = createId();
//     }
//   }

//   const response = await axios({
//     url: `${window._env_.DB_URL}/${collection}/${id}`,
//     method: "POST",
//     headers: _headers,
//     body: JSON.stringify(doc),
//   });
//   const data = await response.data;
//   return data;
// };

// export const updateDoc = async (collection, doc, id) => {
//   if (!id) {
//     return null;
//   }
//   const response = await axios({
//     url: `${window._env_.DB_URL}/${collection}/${id}`,
//     method: "PUT",
//     headers: _headers,
//     body: JSON.stringify(doc),
//   });
//   const data = response.data;
//   return data;
// };

// export const deleteDoc = async (collection, id, rev) => {
//   if (!id) {
//     return null;
//   }
//   if (!rev) {
//     rev = await getDocRevById(collection, id);
//   }

//   const response = await axios({
//     url: `${window._env_.DB_URL}/${collection}/${id}?rev=${rev}`,
//     method: "DELETE",
//     headers: _headers,
//   });
//   const data = response.data;
//   return data;
// };

export const AllClasses = [
  "Class 1",
  "Class 2",
  "Class 3",
  "Class 4",
  "Class 5",
  "Class 6",
  "Class 7",
  "Class 8",
  "Class 9",
  "Class 10",
  "Class 11",
  "Class 12",
  "Class 13",
  "Class 14",
  "Class 15",
  "Class 16",
  "Class 17",
  "Class 16",
  "Class 18",
  "Class 19",
  "Class 20",
  "Class 21",
  "Class 22",
  "Class 23",
];

export const AllClassId = [
  "1",
  "2",
  "3",
  "4",
  "5",
  "7",
  "8",
  "9",
  "10",
  "11",
  "12",
  "13",
  "14",
  "15",
  "16",
  "17",
  "16",
  "18",
  "19",
  "20",
  "21",
  "22",
  "23",
];
