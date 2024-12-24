import React, { useEffect, useState } from "react";
import { Line, Bar } from "react-chartjs-2";
import "chart.js/auto";
import { Chart as ChartJS, CategoryScale, LinearScale, PointElement, LineElement, Title, Tooltip, Legend } from "chart.js";
import { AllClasses, AllClassId } from "../../data/helpers";
import { GetTollRecordByDate } from "../../data/toll_records_couchdb";
import { useNavigate, useNavigation } from "react-router-dom";
ChartJS.register(CategoryScale, LinearScale, PointElement, LineElement, Title, Tooltip, Legend);

const HomePage = () => {
  const navigate = useNavigate();
  const [last7Days, setLast7Days] = useState([]);
  const [laneId, setLaneId] = useState();
  const [totalCount, setTotalCount] = useState(0);
  const [totalAmount, setTotalAmount] = useState(0);
  const [freecount, setFreeCount] = useState(0);
  const [qrcount, setQRCount] = useState(0);
  const [hwcount, setHwCount] = useState(0)
  const [classdatacount, setClassDataCount] = useState([0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0]);
  const [qrdatacount, setQRDataCount] = useState([0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0]);
  const [hwdatacount, setHWDataCount] = useState([0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0]);
  const [classdataamount, setClassDataAmount] = useState([0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0]);
  const [datedatacount, setDateDataCount] = useState([0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0]);
  const [datedataamount, setDateDataAmount] = useState([0, 0, 0, 0, 0, 0, 0]);
  console.log(hwcount)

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
    let starttime = new Date();
    starttime.setHours(6, 30, 0, 0);
    let etime = new Date();
    let endtime = new Date(etime.getTime() + (6 * 60 + 30) * 60000)
    const tollrecords = await GetTollRecordByDate(gateCode, starttime, endtime, laneId);
    console.log(tollrecords)
    if (tollrecords?.length > 0) {
      const vehicleClassMap = {};
      tollrecords.forEach((d) => {
        const vehicleclass = d.vehicleClassCode;
        if (!vehicleClassMap[vehicleclass]) {
          vehicleClassMap[vehicleclass] = {
            vclass: vehicleclass,
            count: 0,
            freecount: 0,
            qrcount: 0,
            amount: 0,
            hwcount: 0
          };
        }
        vehicleClassMap[vehicleclass].count += d.totalFare > 0 ? 1 : 0;
        vehicleClassMap[vehicleclass].freecount += (d.isFreePass == true && d.freePass == "General") ? 1 : 0;
        vehicleClassMap[vehicleclass].qrcount += d.isQR ? 1 : 0;
        vehicleClassMap[vehicleclass].amount += d.totalFare > 0 ? d.totalFare : 0;
        vehicleClassMap[vehicleclass].hwcount += (d.isFreePass == true && d.freePass=== "Handwriting") ? 1 : 0;

      });

      const result = Object.values(vehicleClassMap);
      const classes = AllClassId;
      let amounts = new Array(classes.length).fill(0);
      let counts = new Array(classes.length).fill(0);
      let freecounts = new Array(classes.length).fill(0);
      let qrcounts = new Array(classes.length).fill(0);
      let hwcounts = new Array(classes.length).fill(0);
      result.forEach((record) => {
        const index = classes.indexOf(record.vclass);
        console.log(index)
        if (index !== -1) {
          amounts[index] = record.amount;
          counts[index] = record.count;
          freecounts[index] = record.freecount;
          qrcounts[index] = record.qrcount;
          hwcounts[index] = record.hwcount
        }
      });
      const totalCarCount = tollrecords.length;
      const totalAmount = tollrecords.reduce((a, b) => a + (b.tollFare > 0 ? parseInt(b.tollFare) : 0), 0);
      const freeCount = tollrecords.filter((t) => t.freePass=="General" && t.isFreePass == true).length;
      const qrCount = tollrecords.filter((t) => t.isQR).length;
      const hwCount = tollrecords.filter((t)=>t.freePass =="Handwriting" && t.isFreePass==true ).length
     
    

      setFreeCount(freeCount);
      setQRCount(qrCount);
      setClassDataCount(counts);
      setDateDataCount(freecounts);
      setQRDataCount(qrcounts);
      setHWDataCount(hwcounts)
      setHwCount(hwCount)
      setClassDataAmount(amounts);
      setTotalCount(totalCarCount - freeCount);
      setTotalAmount(totalAmount);
    }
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
  const options4 = {
    responsive: true,
    interaction: {
      mode: "index",
      intersect: false,
    },
    stacked: false,
    plugins: {
      title: {
        display: true,
        text: "Today Handwriting Report",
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
  const data4 = {
    labels: AllClasses,
    datasets: [
      {
        label: "Total Car Count",
        data: hwdatacount,
        fill: false,
        borderColor: "#741ee6",
        backgroundColor: "#741ee6",
        yAxisID: "y1",
      },
    ],
  };
  const Refetch = async () => {
    setLast7Days(getLast7Days());
    getTollRecords();
  };

  useEffect(() => {
    RefetchForTimer();
    const intervalId = setInterval(RefetchForTimer, 100000);

    // cleanup function to clear interval
    return () => clearInterval(intervalId);
  }, []);
  const RefetchForTimer = () => {
    Refetch();
  };
  return (
    <div className="flex flex-col">
      <div className="flex flex-col justify-center items-center">
        <div className="flex flex-wrap items-center ">
          <div className="card w-56 h-40 bg-[#0ea5e9] shadow-xl mx-8">
            <div className="card-body">
              <h2 className="card-title text-white">Today Cash</h2>
              <div className="flex flex-row">
                <label className="pl-5 text-white">Total Count: {totalCount}</label>
              </div>
              <div className="flex flex-row">
                <label className="pl-5 text-white">Total Fare: {totalAmount.toLocaleString("en-US")}</label>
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
                <label className="text-white font-semibold">Total Car Count:</label>
                <label className="pl-5 text-white text-right">{qrcount}</label>
              </div>
            </div>
          </div>
          <div>{classdataamount.length > 0 && <Bar options={option1} data={data3} width={700} height={300} />}</div>
        </div>
      </div>

      <div className="flex flex-col justify-center items-center">
        <div className="flex flex-wrap items-center justify-between">
          <div className="card w-56 h-40 bg-[#4f46e5] shadow-xl mx-8">
            <div className="card-body">
              <h2 className="card-title text-white">Today Free</h2>
              <div className="flex flex-wrap">
                <label className="text-white font-semibold">Total Car Count:</label>
                <label className="pl-5 text-white text-right">{freecount}</label>
              </div>
            </div>
          </div>
          <div>{classdataamount.length > 0 && <Bar options={options} data={data} width={700} height={300} />}</div>
        </div>
        <div className="flex flex-col justify-center items-center">
          <div className="flex flex-wrap items-center justify-between">
            <div className="card w-56 h-40 bg-blue-900 shadow-xl mx-8">
              <div className="card-body">
                <h2 className="card-title text-white">Handwriting</h2>
                <div className="flex flex-wrap">
                  <label className="text-white font-semibold">Total Car Count:</label>
                  <label className="pl-5 text-white text-right">{hwcount}</label>
                </div>
              </div>
            </div>
            <div>{classdataamount.length > 0 && <Bar options={options4} data={data4} width={700} height={300} />}</div>
          </div>
        </div>

        {gateCode === "PORTAL" ? (
          <div className="flex justify-between mt-20 gap-5">
            <button className="btn btn-primary btn-md w-24" type="submit" onClick={() => navigate("gate_detail?gatecode=3Jun")}>
              3Jun
            </button>
            <button className="btn btn-primary btn-md w-24" type="submit" onClick={() => navigate("gate_detail?gatecode=PHYU")}>
              PHYU
            </button>
            <button className="btn btn-primary btn-md w-24" type="submit" onClick={() => navigate("gate_detail?gatecode=CJun")}>
              CJun
            </button>
            <button className="btn btn-primary btn-md w-24" type="submit" onClick={() => navigate("gate_detail?gatecode=MTL")}>
              MTL
            </button>
            <button className="btn btn-primary btn-md w-24" type="submit" onClick={() => navigate("gate_detail?gatecode=SKI")}>
              SKI
            </button>
            <button className="btn btn-primary btn-md w-24" type="submit" onClick={() => navigate("gate_detail?gatecode=TGT")}>
              TGT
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
