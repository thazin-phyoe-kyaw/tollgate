import React, { useEffect, useState } from "react";
import logo1 from "../../assets/images/logo_home.png";
import constants from "../../constants/constants";
import { Line ,Bar} from "react-chartjs-2";
import 'chart.js/auto';
import {
  Chart as ChartJS,
  CategoryScale,
  LinearScale,
  PointElement,
  LineElement,
  Title,
  Tooltip,
  Legend,
} from 'chart.js';
import { DollarWhiteIcon, GameWhiteIcon, GamesIcon, PlayerWhiteIcon, PlayersIcon } from "../../assets/icons/svg_icons";


ChartJS.register(
  CategoryScale,
  LinearScale,
  PointElement,
  LineElement,
  Title,
  Tooltip,
  Legend
);

const HomePage = () => {
  console.log("HomePage");

  const [ last7Days, setLast7Days ] = useState([]);

  const getLast7Days = ()=>{

    const dates =[];
    for(let i=7; i>=1;i--){
      const date = new Date();
      date.setDate(date.getDate() - i);
      dates.push(date.toLocaleDateString());
    }

    return dates;
  }

  const options ={
    responsive: true,
    interaction: {
      mode: 'index',
      intersect: false,
    },
    stacked: false,
    plugins: {
      title: {
        display: true,
        text: 'Weekly Report'
      }
    },
    scales: {
      y: {
        type: 'linear',
        display: true,
        position: 'left',
      },
      y1: {
        type: 'linear',
        display: true,
        position: 'right',

        // grid line settings
        grid: {
          drawOnChartArea: false, // only want the grid lines for one axis to show up
        },
      },
    }
  };
  const data = {
    // labels: ["Day 1", "Day 2", "Day 3", "Day 4", "Day 5", "Day 6", "Day 7"],
    labels: getLast7Days(),
    datasets: [
      {
        label: 'Number of Players',
        data: [250, 190, 50, 100, 300, 400, 200],
        fill: false,
        borderColor: 'rgb(255, 99, 132)',
        backgroundColor: 'rgba(255, 99, 132, 0.5)',
        yAxisID: 'y'
      },
      {
        label: 'Number of Games',
        data: [20, 11, 5, 8, 30, 35, 40],
        fill: false,
        borderColor: 'rgb(53, 162, 235)',
        backgroundColor: 'rgba(53, 162, 235, 0.5)',
        yAxisID: 'y1',
      },
    ],
  };

  const options2 ={
    responsive: true,
    interaction: {
      mode: 'index',
      intersect: false,
    },
    stacked: false,
    plugins: {
      title: {
        display: true,
        text: 'Weekly Report'
      }
    },
    scales: {
      y: {
        type: 'linear',
        display: true,
        position: 'left',
      },
      y1: {
        type: 'linear',
        display: true,
        position: 'right',

        // grid line settings
        grid: {
          drawOnChartArea: false, // only want the grid lines for one axis to show up
        },
      },
    }
  };
  const data2 = {
    // labels: ["Day 1", "Day 2", "Day 3", "Day 4", "Day 5", "Day 6", "Day 7"],
    labels: getLast7Days(),
    datasets: [
      {
        label: 'Myanmar Kyats',
        data: [3000000, 19000000, 50000000, 1000000, 60000000, 80000000, 20000000],
        fill: false,
        borderColor: 'rgb(34,139,34)',
        backgroundColor: 'rgb(34,139,34)',
        yAxisID: 'y'
      },
      {
        label: 'USD',
        data: [1153.84, 7307.69, 19230.7, 384.62, 23076.92, 30769.23, 7692.31],
        fill: false,
        borderColor: 'rgb(228, 208, 10)',
        backgroundColor: 'rgb(228, 208, 10)',
        yAxisID: 'y1',
      },
    ],
  };

  const today_kyats =16000000; 
  const today_usd = 6153.84;

  useEffect(()=>{

    setLast7Days(getLast7Days());
  },[]);

  return (
    <div className="p-2 flax flex-col h-full">
      <div className="flex flex-col justify-center items-center">
        {/* <img className="w-[384px] mb-20" src={logo1}></img> */}
        <div className="flex flex-wrap items-center justify-between">
          <div className="card w-56 h-40 bg-[#0ea5e9] shadow-xl">
            <div className="card-body">
              <h2 className="card-title text-white">Today</h2>
              <div className="flex flex-row">
                <PlayerWhiteIcon />
                <label className="pl-5 text-white">Players : 100</label>
              </div>
              <div className="flex flex-row">
                <GameWhiteIcon />
                <label className="pl-5 text-white">Game : 20</label>
              </div>
              
            </div>
          </div>
          <div className="w-24"></div>

          <div>
            <Bar options={options} data={data}  width={700} height={300}  />
          </div>
        </div>
      </div>

      <div className="flex flex-col justify-center items-center">
        {/* <img className="w-[384px] mb-20" src={logo1}></img> */}
        <div className="flex flex-wrap items-center  justify-between">
          <div className="card w-56 h-40 bg-[#4f46e5] shadow-xl">
            <div className="card-body">
              <h2 className="card-title text-white">Today</h2>
              <div className="flex flex-warp">
                <label className="text-white font-semibold">MMK : </label>
                <label className="pl-5 text-white text-right">{today_kyats.toLocaleString('en-US')}</label>
              </div>
              <div className="flex flex-warp">
                <label className="text-white font-semibold">USD : </label>
                <label className="pl-8 text-white text-right">{today_usd.toLocaleString('en-US')}</label>
              </div>
              
            </div>
          </div>
          <div className="w-24"></div>
          <div>
            <Bar options={options} data={data2}  width={700} height={300}  />
          </div>
        </div>

      </div>

    </div>
  );
};

export default HomePage;
