import React, { useEffect, useState } from "react";
import "chart.js/auto";
import { produce } from "immer";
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
import { CarIcon, MoneyIcon } from "../../assets/icons/svg_icons";
import { ClipLoader } from "react-spinners";
import { format } from "date-fns";
import { formatMoney } from "../../helpers/number_helper";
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
  const gateCodes = ["YT", "PYGBGO", "TPK", "TTT", "KYP", "KK"];
  const tollSummariesBase = gateCodes.reduce((acc, gc) => {
    acc[gc] = [
      { VehicleCount: 0, Fare: "0", IsFreePass: false },
      { VehicleCount: 0, Fare: "0", IsFreePass: true },
    ];
    return acc;
  }, {});

  const [gateSummaries, setGateSummaries] = useState(tollSummariesBase);

  const [loading, setLoading] = useState(false);

  useEffect(() => {
    console.log("object");

    const fetchData = async () => {
      setLoading(true);
      try {
        const currentDate = new Date();
        const formattedDate = format(currentDate, "yyyy-MM-dd");
        const response = await fetch(
          `http://localhost:4000/gatesymmaries?date=${formattedDate}`
        );

        const result = await response.json();
        console.log(result);
        setGateSummaries(
          produce((draft) => {
            gateCodes.forEach((gc) => {
              const tollSummaryData = result[gc];
              if (tollSummaryData) {
                draft[gc] = tollSummaryData;
              }
            });
          })
        );
      } catch (error) {
        console.error("Error fetching data:", error);
      } finally {
        setLoading(false);
      }
    };

    fetchData();
    const interval = setInterval(fetchData, 60000);

    return () => {
      clearInterval(interval);
    };
  }, []);

  let transformedData = {};
  if (gateSummaries) {
    for (const [key, value] of Object.entries(gateSummaries)) {
      const count = value.reduce(
        (acc, item) => acc + (item.IsFreePass ? 0 : item.VehicleCount),
        0
      );
      const amount = value.reduce(
        (acc, item) => acc + (item.IsFreePass ? 0 : parseInt(item.Fare)),
        0
      );
      const freePassCount = value
        .filter((item) => item.IsFreePass)
        .reduce((acc, item) => acc + item.VehicleCount, 0);
      const freePassFare = value
        .filter((item) => item.IsFreePass)
        .reduce((acc, item) => acc + parseInt(item.Fare), 0);
      transformedData[key] = { count, amount, freePassCount, freePassFare };
    }
  } else {
    console.log("gateSummaries is null or undefined");
  }
  const gateNames = {
    YT: "ရွာသစ် တိုးဂိတ်",
    PYGBGO: "ဘုရားကြီး တိုးဂိတ်",
    TPK: "သပြေကန် တိုးဂိတ်",
    TTT: "သံတံတား တိုးဂိတ်",
    KYP: "ကြာပန်း တိုးဂိတ်",
    KK: "ကွင်းကူး တိုးဂိတ်",
  };
  console.log(gateSummaries)
  console.log(tollSummariesBase)

  function codetoName(gateCode) {
    return gateNames[gateCode];
  }

  return (
    <div className="p-2 flax flex-col h-full grid grid-cols-1 md:grid-cols-2 xl:grid-cols-3 gap-4 overflow-y-scroll">
      {gateSummaries ? (
        Object.entries(transformedData).map(([stationCode, data]) => (
          <div
            className="flex flex-col justify-center items-center"
            key={stationCode}
          >
            <div className="card w-80 sm:w-72 xl:w-72 h-54 bg-[#6d9fa8]  shadow-xl">
              <div className="card-body">
                <h2 className="card-title text-white mb-4">
                  {codetoName(stationCode)}
                </h2>
                <div className="flex flex-row">
                  <CarIcon></CarIcon>
                  <label className="pl-5 text-white">
                    Total Count: {data.count}
                  </label>
                </div>
                <div className="flex flex-row">
                  <MoneyIcon></MoneyIcon>
                  <label className="pl-5 text-white">
                    {" "}
                    Amount: {formatMoney(data.amount)} K
                  </label>
                </div>
                <div className="flex flex-row">
                  <CarIcon></CarIcon>
                  <label className="pl-5 text-white">
                    Free Pass: {data.freePassCount}
                  </label>
                </div>
              </div>
            </div>
          </div>
        ))
      ) : (
        <div className="flex justify-center ">
          <ClipLoader />
        </div>
      )}
    </div>
  );
};

export default HomePage;
