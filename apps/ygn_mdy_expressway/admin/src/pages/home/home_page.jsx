import React, { useEffect, useState } from "react";
import { Chart as ChartJS, CategoryScale, LinearScale, PointElement, LineElement, Title, Tooltip, Legend } from "chart.js";

ChartJS.register(CategoryScale, LinearScale, PointElement, LineElement, Title, Tooltip, Legend);
const HomePage = () => {
  return <div className="p-2 flax flex-col h-full grid grid-cols-1 md:grid-cols-2 lg:grid-cols-3 gap-4 "></div>;
};

export default HomePage;
