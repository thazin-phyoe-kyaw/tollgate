import React, { useEffect, useState } from "react";
import { Line, Bar } from "react-chartjs-2";
import "chart.js/auto";
import { Chart as ChartJS, CategoryScale, LinearScale, PointElement, LineElement, Title, Tooltip, Legend } from "chart.js";
import { AllClassId, AllClasses } from "../../couchdb/helpers";
import { GetTollRecordByDate } from "../../couchdb/report";

// import { DollarWhiteIcon, GameWhiteIcon, GamesIcon, PlayerWhiteIcon, PlayersIcon } from "../../assets/icons/svg_icons";

ChartJS.register(CategoryScale, LinearScale, PointElement, LineElement, Title, Tooltip, Legend);

const HomePage = () => {
  console.log("HomePage");

  const [last7Days, setLast7Days] = useState([]);
  const [laneId, setLaneId] = useState();
  const [tollrecord, setTollRecords] = useState([]);
  const [totalCount, setTotalCount] = useState(0);
  const [totalAmount, setTotalAmount] = useState(0);
  const [freecount, setFreeCount] = useState(0);
  const [classdatacount, setClassDataCount] = useState([0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0]);
  const [classdataamount, setClassDataAmount] = useState([0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0]);
  const [datedatacount, setDateDataCount] = useState([0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0]);
  const [datedataamount, setDateDataAmount] = useState([0, 0, 0, 0, 0, 0, 0]);

  const getLast7DaysRecord = async () => {
    const dates = new Date();
    dates.setDate(dates.getDate() - 6);
    let starttime = dates.setHours(0, 0, 0, 0);
    let endtime = new Date();
    const tollrecords = await GetTollRecordByDate(starttime, endtime, laneId);
    if (tollrecords.length > 0) {
      for (let i = 23; i >= 1; i--) {
        if (tollrecords.length > 0) {
          let i = 0;
          const reducer = (map, d) => {
            let vehicleclass = new Date(d.createdAt).getDate();
            if (map[vehicleclass]) {
              let a = map[vehicleclass];
              a.vclass = vehicleclass;
              a.count += d.totalFare > 0 ? 1 : 0;
              // a.freecount += d.totalFare === 0 ? 1 : 0;
              a.amount += d.totalFare ? d.totalFare : 0;
              // a[i] = d;
              i++;
            } else {
              map[vehicleclass] = {
                vclass: vehicleclass,
                count: d.totalFare > 0 ? 1 : 0,
                // freecount: d.totalFare === 0 ? 1 : 0,
                amount: d.totalFare ? d.totalFare : 0,
                // 9000001: d,
              };
            }
            return map;
          };

          const obj = tollrecords.reduce(reducer, []);
          const result = Object.values(obj);
          let label = [];
          let amounts = [];
          let counts = [];
          let classes = AllClassId;
          for (var j = 0; j < result.length; j++) {
            amounts.push(result[j].amount);
            counts.push(result[j].count);
          }

          if (counts.length > 0) setDateDataCount(counts);
          if (amounts.length > 0) {
            setDateDataAmount(amounts);
          }
        }
      }
    }
  };

  const getLast7Days = () => {
    const dates = [];
    for (let i = 7; i >= 1; i--) {
      const date = new Date();
      date.setDate(date.getDate() - i);
      dates.push(date.toLocaleDateString());
    }

    return dates;
  };

  const getTollRecords = async () => {
    let starttime = new Date();

    starttime.setHours(0, 0, 0, 0); // Set hours, minutes, seconds, and milliseconds to 0
    let sdate = starttime.toUTCString();
    let endtime = new Date();
    endtime.setDate(endtime.getDate() + 1);
    console.log(starttime);
    console.log(sdate);
    console.log(endtime);
    const tollrecords = await GetTollRecordByDate(starttime, endtime, laneId);
    if (tollrecords.length > 0) {
      for (let i = 23; i >= 1; i--) {
        if (tollrecords.length > 0) {
          let i = 0;
          const reducer = (map, d) => {
            let vehicleclass = d.vehicleClass;
            if (map[vehicleclass]) {
              let a = map[vehicleclass];
              a.vclass = vehicleclass;
              a.count += d.totalFare > 0 ? 1 : 0;
              a.freecount += d.totalFare <= 0 ? 1 : 0;
              // a.freecount += d.totalFare === 0 ? 1 : 0;
              a.amount += d.totalFare ? d.totalFare : 0;
              // a[i] = d;
              i++;
            } else {
              map[vehicleclass] = {
                vclass: vehicleclass,
                count: d.totalFare > 0 ? 1 : 0,
                freecount: d.totalFare <= 0 ? 1 : 0,
                amount: d.totalFare ? d.totalFare : 0,
                // 9000001: d,
              };
            }
            return map;
          };

          const obj = tollrecords.reduce(reducer, []);
          const result = Object.values(obj);
          let label = [];
          let amounts = [];
          let counts = [];
          let freecounts = [];
          let classes = AllClassId;
          for (var j = 0; j < classes.length; j++) {
            console.log(classes[j]);
            console.log(result);
            let record = result.find((r) => r.vclass === classes[j]);
            console.log(record);
            if (record) {
              amounts.push(record.amount);
              counts.push(record.count);
              freecounts.push(record.freecount);
            } else {
              amounts.push(0);
              counts.push(0);
              freecounts.push(0);
            }
          }
          let totalCarCount = tollrecords.length;
          let totalAmount = tollrecords.reduce((a, b) => a + parseInt(b.tollFare), 0);
          let freeCount = tollrecords.filter((t) => t.tollFare <= 0);
          console.log("free1", freeCount);
          if (freeCount.length > 0) {
            setFreeCount(freeCount.length);
          }

          if (counts.length > 0) setClassDataCount(counts);
          if (freecounts.length > 0) setDateDataCount(freecounts);
          if (amounts.length > 0) {
            setClassDataAmount(amounts);
            setTotalCount(totalCarCount);
            setTotalAmount(totalAmount);
          }
        }
      }
    }
  };

  const getTodayTotal = async () => {
    if (tollrecord.length > 0) {
      const tollrecords = tollrecord;
      console.log(tollrecords);
      let totalCarCount = tollrecord.length();
      let totalAmount = tollrecord.reduce((a, b) => a + parseInt(b.tollFare), 0);
    }
  };

  const getCarCountByClasses = async () => {
    const dates = [];
  };

  const options = {
    responsive: true,
    interaction: {
      mode: "index",
      intersect: false,
    },
    stacked: false,
    plugins: {
      title: {
        display: true,
        text: "Weekly Report",
      },
    },
    scales: {
      y: {
        type: "linear",
        display: true,
        position: "left",
      },
      y1: {
        type: "linear",
        display: true,
        position: "right",

        // grid line settings
        grid: {
          drawOnChartArea: false, // only want the grid lines for one axis to show up
        },
      },
    },
  };
  const options3 = {
    responsive: true,
    interaction: {
      mode: "index",
      intersect: false,
    },
    stacked: false,
    plugins: {
      title: {
        display: true,
        text: "Today Class Report",
      },
    },
    scales: {
      y: {
        type: "linear",
        display: true,
        position: "left",
      },
      y1: {
        type: "linear",
        display: true,
        position: "right",

        // grid line settings
        grid: {
          drawOnChartArea: false, // only want the grid lines for one axis to show up
        },
      },
    },
  };
  const data = {
    // labels: ["Day 1", "Day 2", "Day 3", "Day 4", "Day 5", "Day 6", "Day 7"],
    labels: AllClasses,
    datasets: [
      // {
      //   label: "Total Fare",
      //   data: datedataamount, //[500000, 200000, 300000, 400000, 500000, 600000, 700000],
      //   fill: false,
      //   borderColor: "rgb(255, 99, 132)",
      //   backgroundColor: "rgba(255, 99, 132, 0.5)",
      //   yAxisID: "y",
      // },
      {
        label: "Total Car Count",
        data: datedatacount, //[500, 1000, 1500, 2000, 2500, 3000, 3500],
        fill: false,
        borderColor: "rgb(53, 162, 235)",
        backgroundColor: "rgba(53, 162, 235, 0.5)",
        yAxisID: "y1",
      },
    ],
  };

  const options2 = {
    responsive: true,
    interaction: {
      mode: "index",
      intersect: false,
    },
    stacked: false,
    plugins: {
      title: {
        display: true,
        text: "Weekly Report",
      },
    },
    scales: {
      y: {
        type: "linear",
        display: true,
        position: "left",
      },
      y1: {
        type: "linear",
        display: true,
        position: "right",

        // grid line settings
        grid: {
          drawOnChartArea: false, // only want the grid lines for one axis to show up
        },
      },
    },
  };

  const data2 = {
    // labels: ["Day 1", "Day 2", "Day 3", "Day 4", "Day 5", "Day 6", "Day 7"],
    labels: AllClasses,
    datasets: [
      {
        label: "Total Fare",
        data: classdataamount,
        //data: [3700, 62200, 28200, 0, 9600, 61200, 56000, 2100, 154500, 18000, 0, 12800, 123000, 7200, 8000, 45500, 8000, 0, 6000, 0, 275000, 28500, 0],
        fill: false,
        borderColor: "rgb(34,139,34)",
        backgroundColor: "rgb(34,139,34)",
        yAxisID: "y",
      },
      {
        label: "Total Car Count",
        data: classdatacount,
        // data: [37, 311, 95, 0, 24, 102, 56, 3, 103, 12, 0, 16, 83, 4, 4, 13, 4, 0, 1, 0, 25, 19, 0],
        fill: false,
        borderColor: "rgb(228, 208, 10)",
        backgroundColor: "rgb(228, 208, 10)",
        yAxisID: "y1",
      },
    ],
  };

  const today_kyats = 16000;
  const today_usd = 6153.84;

  useEffect(() => {
    setLast7Days(getLast7Days());
    getTollRecords();
  }, []);

  // useEffect(() => {
  //   getCarCountByClasses();
  // }, []);

  return (
    <div className="p-2 flax flex-col h-full">
      <div className="flex flex-col justify-center items-center">
        {/* <img className="w-[384px] mb-20" src={logo1}></img> */}
        <div className="flex flex-wrap items-center justify-between">
          <div className="card w-56 h-40 bg-[#0ea5e9] shadow-xl">
            <div className="card-body">
              <h2 className="card-title text-white">Today</h2>
              <div className="flex flex-row">
                {/* <PlayerWhiteIcon /> */}
                <label className="pl-5 text-white">Total Count : {totalCount}</label>
              </div>
              <div className="flex flex-row">
                {/* <GameWhiteIcon /> */}
                <label className="pl-5 text-white">Total Fare: {totalAmount.toLocaleString("en-US")}</label>
              </div>
            </div>
          </div>
          <div className="w-24"></div>

          <div>
            <Bar options={options3} data={data2} width={700} height={300} />
          </div>
        </div>
      </div>

      <div className="flex flex-col justify-center items-center">
        {/* <img className="w-[384px] mb-20" src={logo1}></img> */}
        <div className="flex flex-wrap items-center  justify-between">
          <div className="card w-56 h-40 bg-[#4f46e5] shadow-xl">
            <div className="card-body">
              <h2 className="card-title text-white">Today Free Pass</h2>
              <div className="flex flex-warp">
                <label className="text-white font-semibold"> Total Car Count: </label>
                <label className="pl-5 text-white text-right">{freecount}</label>
              </div>
            </div>
          </div>
          <div className="w-24"></div>
          <div>{classdataamount.length && classdataamount && <Bar options={options} data={data} width={700} height={300} />}</div>
        </div>
      </div>
    </div>
  );
};

export default HomePage;
