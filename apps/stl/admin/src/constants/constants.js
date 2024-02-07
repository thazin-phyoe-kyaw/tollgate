const constants = {
  development: {
    IMAGE_BASE: "http://localhost:1904",
    DATA_API: "http://localhost:4000/apicore",
    WS_API: "ws://localhost:4000/apicore",
  },
  production: {
    IMAGE_BASE: "http://localhost:1904",
    DATA_API: "https://cardbayin-api-core-staging-bqxd6inlja-uc.a.run.app/apicore",
    WS_API: "ws://localhost:4000/apicore",
  },
};

export default constants;
