import React from "react";
import ReactDOM from "react-dom/client";
import { BrowserRouter as Router } from "react-router-dom";
//import "react-datepicker/dist/react-datepicker.css";
import SystemDataLoader from "./components/system_data_loader.jsx";
// import { ApolloProvider } from "@apollo/client";
// import apolloClient from "./data/graphql/apollo_client.js";
import App from "./App.jsx";
import "./main.css";
import { DatabaseProvider } from "./components/data_provider.jsx";

ReactDOM.createRoot(document.getElementById("root")).render(
  <DatabaseProvider>
    <SystemDataLoader>
      <Router>
        <App tab="home" />
      </Router>
    </SystemDataLoader>
  </DatabaseProvider>
);
