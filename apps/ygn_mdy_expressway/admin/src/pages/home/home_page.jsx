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
import { AllClasses, AllClassId } from "../../data/helpers";
import { GetTollRecordByDate } from "../../data/toll_records_couchdb";
import { useNavigate, useNavigation } from "react-router-dom";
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
  const navigate = useNavigate();
  const [last7Days, setLast7Days] = useState([]);
  const [laneId, setLaneId] = useState();
  const [tollrecord, setTollRecords] = useState([]);
  const [totalCount, setTotalCount] = useState(0);
  const [totalAmount, setTotalAmount] = useState(0);
  const [freecount, setFreeCount] = useState(0);
  const [qrcount, setQRCount] = useState(0);
  const [classdatacount, setClassDataCount] = useState([
    0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0,
  ]);
  const [qrdatacount, setQRDataCount] = useState([
    0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0,
  ]);
  const [classdataamount, setClassDataAmount] = useState([
    0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0,
  ]);
  const [datedatacount, setDateDataCount] = useState([
    0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0,
  ]);
  const [datedataamount, setDateDataAmount] = useState([0, 0, 0, 0, 0, 0, 0]);

  const getLast7Days = () => {
    const dates = [];
    for (let i = 7; i >= 1; i--) {
      const date = new Date();
      date.setDate(date.getDate() - i);
      dates.push(date.toLocaleDateString());
    }

    return dates;
  };
  const gateCode = import.meta.env.VITE_GATE_CODE;

  const getTollRecords = async () => {
    // let starttime = new Date();
    // starttime.setHours(6, 30, 0, 0);
    // let etime = new Date();
    // let endtime = new Date(etime.getTime() + (6 * 60 + 30) * 60000);
    let starttime = new Date("2024-05-15T06:30:00");
    let endtime = new Date("2024-05-28T18:30:00");
    const tollrecords = await GetTollRecordByDate(
      gateCode,
      starttime,
      endtime,
      laneId
    );
    console.log(starttime);
    console.log(endtime);
    console.log(tollrecords, "TOLLRECOREDA");
    if (tollrecords.length > 0) {
      for (let i = 23; i >= 1; i--) {
        if (tollrecords.length > 0) {
          let i = 0;
          const reducer = (map, d) => {
            let vehicleclass = d.vehicleClassCode;
            if (map[vehicleclass]) {
              let a = map[vehicleclass];
              a.vclass = vehicleclass;
              a.count += d.totalFare > 0 ? 1 : 0;
              a.freecount += d.totalFare <= 0 ? 1 : 0;
              a.qrcount += d.isQR ? 1 : 0;
              // a.freecount += d.totalFare === 0 ? 1 : 0;
              a.amount += d.totalFare > 0 ? d.totalFare : 0;
              // a[i] = d;
              i++;
            } else {
              map[vehicleclass] = {
                vclass: vehicleclass,
                count: d.totalFare > 0 ? 1 : 0,
                freecount: d.totalFare <= 0 ? 1 : 0,
                qrcount: d.isQR ? 1 : 0,
                amount: d.totalFare > 0 ? d.totalFare : 0,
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
          let qrcounts = [];
          let fcount = 0;
          let qcount = 0;
          let classes = AllClassId;
          for (var j = 0; j < classes.length; j++) {
            let record = result.find((r) => r.vclass === classes[j]);
            if (record) {
              amounts.push(record.amount);
              counts.push(record.count);
              freecounts.push(record.freecount);
              qrcounts.push(record.qrcount);
            } else {
              amounts.push(0);
              counts.push(0);
              freecounts.push(0);
              qrcounts.push(0);
            }
          }
          let totalCarCount = tollrecords.length;
          let totalAmount = tollrecords.reduce(
            (a, b) => a + parseInt(b.tollFare),
            0
          );
          let freeCount = tollrecords.filter((t) => t.tollFare <= 0);
          if (freeCount.length > 0) {
            fcount = freeCount.length;
            setFreeCount(freeCount.length);
          }

          let qrCount = tollrecords.filter((t) => t.isQR === true);
          if (qrCount.length > 0) {
            qcount = qrCount.length;
            setQRCount(qrCount.length);
          }

          if (counts.length > 0) setClassDataCount(counts);
          if (freecounts.length > 0) setDateDataCount(freecounts);
          if (qrcounts.length > 0) setQRDataCount(qrcounts);
          if (amounts.length > 0) {
            setClassDataAmount(amounts);
            setTotalCount(totalCarCount - fcount);
            setTotalAmount(totalAmount);
          }
        }
      }
    }
  };

  const getTodayTotal = async () => {
    if (tollrecord.length > 0) {
      const tollrecords = tollrecord;
      let totalCarCount = tollrecord.length();
      let totalAmount = tollrecord.reduce(
        (a, b) => a + parseInt(b.tollFare),
        0
      );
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
        text: "Today Class Report(Free)",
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
        grid: {
          drawOnChartArea: false,
        },
      },
    },
  };
  const option1 = {
    responsive: true,
    interaction: {
      mode: "index",
      intersect: false,
    },
    stacked: false,
    plugins: {
      title: {
        display: true,
        text: "Today Class Report(QR)",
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
        grid: {
          drawOnChartArea: false,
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
        text: "Today Class Report(Cash)",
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
        grid: {
          drawOnChartArea: false,
        },
      },
    },
  };
  const data = {
    // labels: ["Day 1", "Day 2", "Day 3", "Day 4", "Day 5", "Day 6", "Day 7"],
    labels: AllClasses,
    datasets: [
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
        text: "Today Class Report(Free)",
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

  const data3 = {
    // labels: ["Day 1", "Day 2", "Day 3", "Day 4", "Day 5", "Day 6", "Day 7"],
    labels: AllClasses,
    datasets: [
      {
        label: "Total Car Count",
        data: qrdatacount,
        // data: [37, 311, 95, 0, 24, 102, 56, 3, 103, 12, 0, 16, 83, 4, 4, 13, 4, 0, 1, 0, 25, 19, 0],
        fill: false,
        borderColor: "#741ee6",
        backgroundColor: "#741ee6",
        yAxisID: "y1",
      },
    ],
  };

  const today_kyats = 16000;
  const today_usd = 6153.84;

  // useEffect(() => {
  //   setLast7Days(getLast7Days());
  //   getTollRecords();
  // }, []);

  const Refetch = async () => {
    setLast7Days(getLast7Days());
    getTollRecords();
  };

  useEffect(() => {
    RefetchForTimer();
    const intervalId = setInterval(RefetchForTimer, 20000);

    // cleanup function to clear interval
    return () => clearInterval(intervalId);
  }, []);
  const RefetchForTimer = () => {
    Refetch();
  };

  // useEffect(() => {
  //   getCarCountByClasses();
  // }, []);
  return (
    <div className="flex flex-col">
      <div className="flex flex-col justify-center items-center">
        <div className="flex flex-wrap items-center ">
          <div className="card w-56 h-40 bg-[#0ea5e9] shadow-xl mx-8">
            <div className="card-body">
              <h2 className="card-title text-white">Today Cash</h2>
              <div className="flex flex-row">
                <label className="pl-5 text-white">
                  Total Count: {totalCount}
                </label>
              </div>
              <div className="flex flex-row">
                <label className="pl-5 text-white">
                  Total Fare: {totalAmount.toLocaleString("en-US")}
                </label>
              </div>
            </div>
          </div>
          <div className="w-30"></div>
          <div>
            <Bar options={options3} data={data2} width={700} height={300} />
          </div>
        </div>
      </div>

      <div className="flex flex-col justify-center items-center">
        <div className="flex flex-wrap items-center justify-between">
          <div className="card w-56 h-40 bg-blue-900 shadow-xl mx-8">
            <div className="card-body">
              <h2 className="card-title text-white">Today QR</h2>
              <div className="flex flex-wrap">
                <label className="text-white font-semibold">
                  Total Car Count:
                </label>
                <label className="pl-5 text-white text-right">{qrcount}</label>
              </div>
            </div>
          </div>
          <div>
            {classdataamount.length > 0 && (
              <Bar options={option1} data={data3} width={700} height={300} />
            )}
          </div>
        </div>
      </div>

      <div className="flex flex-col justify-center items-center">
        <div className="flex flex-wrap items-center justify-between">
          <div className="card w-56 h-40 bg-[#4f46e5] shadow-xl mx-8">
            <div className="card-body">
              <h2 className="card-title text-white">Today Free</h2>
              <div className="flex flex-wrap">
                <label className="text-white font-semibold">
                  Total Car Count:
                </label>
                <label className="pl-5 text-white text-right">
                  {freecount}
                </label>
              </div>
            </div>
          </div>
          <div>
            {classdataamount.length > 0 && (
              <Bar options={options} data={data} width={700} height={300} />
            )}
          </div>
        </div>
        {gateCode === "portal" ? (
          <div className="flex justify-between mt-20 gap-5">
            <button
              className="btn btn-primary btn-md w-24"
              type="submit"
              onClick={() => navigate("gate_detail?gatecode=3Jun")}
            >
              3Jun
            </button>
            <button
              className="btn btn-primary btn-md w-24"
              type="submit"
              onClick={() => navigate("gate_detail?gatecode=PHYU")}
            >
              PHYU
            </button>
            <button
              className="btn btn-primary btn-md w-24"
              type="submit"
              onClick={() => navigate("gate_detail?gatecode=CJun")}
            >
              CJun
            </button>
            <button
              className="btn btn-primary btn-md w-24"
              type="submit"
              onClick={() => navigate("gate_detail?gatecode=CJun")}
            >
              MTL
            </button>
            <button
              className="btn btn-primary btn-md w-24"
              type="submit"
              onClick={() => navigate("gate_detail?gatecode=CJun")}
            >
              Gate 5
            </button>
            <button
              className="btn btn-primary btn-md w-24"
              type="submit"
              onClick={() => navigate("gate_detail?gatecode=CJun")}
            >
              Gate 6
            </button>
          </div>
        ) : (
          ""
        )}
      </div>
    </div>
  );
};

export default HomePage;
