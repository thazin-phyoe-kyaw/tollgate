const constants = {
  development: {
    IMAGE_BASE: "http://localhost:1904",
    DATA_API: "http://localhost:4000/apicore",
    WS_API: "ws://localhost:4000/apicore",
  },
  production: {
    IMAGE_BASE: "http://192.168.1.110:1904",
    DATA_API: "http://192.168.1.110:4000/apicore",
    WS_API: "ws://192.168.1.110:4000/apicore",
  },
};

export default constants;
