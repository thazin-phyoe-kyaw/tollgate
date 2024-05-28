const constants = {
  development: {
    IMAGE_BASE: "http://192.168.1.162:8080",
    DATA_API: "http://192.168.1.162:5984",
  },
  production: {
    IMAGE_BASE: "http://localhost:8080",
    DATA_API: "http://localhost:5984",
  },
};
// const constants = {
//   development: {
//     IMAGE_BASE: "http://localhost:1904",
//     DATA_API: "http://192.168.100.200",
//   },
//   production: {
//     IMAGE_BASE: "http://localhost:1904",
//     DATA_API: "http://192.168.100.200",
//   },
// };

export default constants;
