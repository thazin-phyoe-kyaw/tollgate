import React, { useEffect, useState } from "react";
import { Line, Bar } from "react-chartjs-2";
import "chart.js/auto";
import {
  Chart as ChartJS,
  CategoryScale,
  LinearScale,
  PointElement,
  LineElement,
  Title,
  Tooltip,
  Legend,
} from "chart.js";

ChartJS.register(
  CategoryScale,
  LinearScale,
  PointElement,
  LineElement,
  Title,
  Tooltip,
  Legend
);

const DataEntry = () => {
  return (
    <div className="flex flex-col">
      <div className="flex flex-col">
        {/* First Block */}
        <div className="flex justify-between p-5">
          <p>Lane-1 UP</p>
          <p>Tollgate Management System v5.1</p>
          <p>operator</p>
        </div>
      </div>
    </div>
  );
};

export default DataEntry;
