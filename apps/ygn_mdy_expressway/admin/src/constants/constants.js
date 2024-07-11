const constants = {
  development: {
    DATA_API: "http://localhost:5984",
    IMAGE_BASE: "http://localhost:8080",
    GATE_CODE: "5",
  },
  production: {
    DATA_API: "http://192.168.100.200:5984",
    IMAGE_BASE: "http://192.168.100.200:8080",
    GATE_CODE: "1",
  },
};

export default constants;
