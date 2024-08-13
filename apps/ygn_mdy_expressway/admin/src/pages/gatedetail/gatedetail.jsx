import React, { useEffect, useState } from "react";
import { useLocation, useNavigate } from "react-router-dom";
import { Line, Bar } from "react-chartjs-2";
import "chart.js/auto";
import { Chart as ChartJS, CategoryScale, LinearScale, PointElement, LineElement, Title, Tooltip, Legend } from "chart.js";
import { AllClasses, AllClassId } from "../../data/helpers";
import { GetTollRecordByDate } from "../../data/toll_records_couchdb";

ChartJS.register(CategoryScale, LinearScale, PointElement, LineElement, Title, Tooltip, Legend);

const GateDetail = () => {
  const location = useLocation();
  const queryParams = new URLSearchParams(location.search);
  const gateCode = queryParams.get("gatecode");
  const navigate = useNavigate();

  const [last7Days, setLast7Days] = useState([]);
  const [laneId, setLaneId] = useState();
  const [tollrecord, setTollRecords] = useState([]);
  const [totalCount, setTotalCount] = useState(0);
  const [totalAmount, setTotalAmount] = useState(0);
  const [freecount, setFreeCount] = useState(0);
  const [qrcount, setQRCount] = useState(0);
  const [classdatacount, setClassDataCount] = useState(Array(AllClassId.length).fill(0));
  const [qrdatacount, setQRDataCount] = useState(Array(AllClassId.length).fill(0));
  const [classdataamount, setClassDataAmount] = useState(Array(AllClassId.length).fill(0));
  const [datedatacount, setDateDataCount] = useState(Array(7).fill(0));
  const [datedataamount, setDateDataAmount] = useState(Array(7).fill(0));

  const getLast7Days = () => {
    const dates = [];
    for (let i = 7; i >= 1; i--) {
      const date = new Date();
      date.setDate(date.getDate() - i);
      dates.push(date.toLocaleDateString());
    }
    return dates;
  };

  const gates = [
    { name: "3Jun", id: 1 },
    { name: "PHYU", id: 2 },
    { name: "CJun", id: 3 },
    { name: "MTL", id: 4 },
    { name: "SKI", id: 5 },
    { name: "TGT", id: 6 },
  ];

  const getTollRecords = async () => {
    let starttime = new Date();
    starttime.setHours(6, 30, 0, 0);
    let etime = new Date();
    let endtime = new Date(etime.getTime() + (6 * 60 + 30) * 60000);
    console.log("Before get tollrecord");
    let code = "";
    if (gateCode) {
      let gatecode = gates.find((g) => g.name == gateCode);
      code = gatecode.id.toString();
      console.log(code);
    }
    const tollrecords = await GetTollRecordByDate(code, starttime, endtime, laneId);
    console.log("After get tollrecord");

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
          };
        }
        vehicleClassMap[vehicleclass].count += d.totalFare > 0 ? 1 : 0;
        vehicleClassMap[vehicleclass].freecount += d.totalFare <= 0 ? 1 : 0;
        vehicleClassMap[vehicleclass].qrcount += d.isQR ? 1 : 0;
        vehicleClassMap[vehicleclass].amount += d.totalFare > 0 ? d.totalFare : 0;
      });

      const result = Object.values(vehicleClassMap);
      const classes = AllClassId;

      let amounts = new Array(classes.length).fill(0);
      let counts = new Array(classes.length).fill(0);
      let freecounts = new Array(classes.length).fill(0);
      let qrcounts = new Array(classes.length).fill(0);

      result.forEach((record) => {
        const index = classes.indexOf(record.vclass);
        if (index !== -1) {
          amounts[index] = record.amount;
          counts[index] = record.count;
          freecounts[index] = record.freecount;
          qrcounts[index] = record.qrcount;
        }
      });

      const totalCarCount = tollrecords.length;
      const totalAmount = tollrecords.reduce((a, b) => a + (b.tollFare > 0 ? parseInt(b.tollFare) : 0), 0);
      const freeCount = tollrecords.filter((t) => t.tollFare <= 0).length;
      const qrCount = tollrecords.filter((t) => t.isQR).length;

      setFreeCount(freeCount);
      setQRCount(qrCount);
      setClassDataCount(counts);
      setDateDataCount(freecounts);
      setQRDataCount(qrcounts);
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
  const data = {
    labels: AllClasses,
    datasets: [
      {
        label: "Total Car Count",
        data: datedatacount,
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
        grid: {
          drawOnChartArea: false,
        },
      },
    },
  };

  const data2 = {
    labels: AllClasses,
    datasets: [
      {
        label: "Total Fare",
        data: classdataamount,
        fill: false,
        borderColor: "rgb(34,139,34)",
        backgroundColor: "rgb(34,139,34)",
        yAxisID: "y",
      },
      {
        label: "Total Car Count",
        data: classdatacount,
        fill: false,
        borderColor: "rgb(228, 208, 10)",
        backgroundColor: "rgb(228, 208, 10)",
        yAxisID: "y1",
      },
    ],
  };

  const data3 = {
    labels: AllClasses,
    datasets: [
      {
        label: "Free Car Count",
        data: classdatacount,
        fill: false,
        borderColor: "rgb(228, 208, 10)",
        backgroundColor: "rgb(228, 208, 10)",
        yAxisID: "y1",
      },
    ],
  };

  useEffect(() => {
    setLast7Days(getLast7Days());
    getTollRecords();
  }, []);

  const handleClick = () => {
    navigate("/");
  };

  return (
    <div className="flex flex-col">
      <div className=" justify-center align-middle text-center text-4xl font-bold ">{gateCode && <h4 className=" text-sky-700">{gateCode}</h4>}</div>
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
            <button className="btn btn-primary btn-md w-24" type="submit" onClick={() => navigate("gate_detail?gatecode=CJun")}>
              MTL
            </button>
            <button className="btn btn-primary btn-md w-24" type="submit" onClick={() => navigate("gate_detail?gatecode=CJun")}>
              SKI
            </button>
            <button className="btn btn-primary btn-md w-24" type="submit" onClick={() => navigate("gate_detail?gatecode=CJun")}>
              TGT
            </button>
          </div>
        ) : (
          <div className="flex justify-start mt-20 text-start w-full item">
            <button className="btn btn-primary btn-md w-24 " type="submit" onClick={handleClick}>
              Back
            </button>
          </div>
        )}
      </div>
    </div>
  );
};

export default GateDetail;
