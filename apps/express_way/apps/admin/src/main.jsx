import "./constants";
import { createRoot } from "react-dom/client";
import ReactDOM from "react-dom";
import { BrowserRouter as Router } from "react-router-dom";
import App from "./App";
import "./main.css";
import "react-datepicker/dist/react-datepicker.css";
import PreDataLoader from "./pre_data_loader";

const container = document.getElementById("root");
const root = createRoot(container);
root.render(
  <PreDataLoader>
    <Router>
      <App tab="home" />
    </Router>
  </PreDataLoader>
);
