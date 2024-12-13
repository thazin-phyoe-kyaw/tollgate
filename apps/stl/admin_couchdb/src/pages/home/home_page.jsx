

import React, { useEffect, useState } from "react";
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
import { CarIcon, MoneyIcon } from "../../assets/icons/svg_icons";
import { formatMoney } from "../../helpers/number_helper";
import { GetGates, GetTollRecordByGate } from "../../data/toll_records_couchdb";
import { useNavigate } from "react-router-dom";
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
  const dbs = ["pyg_tolls", "yt_tolls", "ttt_tolls", "kp_tolls", "kk_tolls", "tpk_tolls"]
  const tollSummariesBase = dbs.map((db) => {
    return {
      dbName: db,
      totalCount: 0,
      totalAmount: 0,
      freePassCount: 0,
    }
  })

  const [gateSummaries, setGateSummaries] = useState(tollSummariesBase);
  const navigate = useNavigate()
  const getTollRecords = async () => {
    let starttime = new Date();
    starttime.setHours(0, 0, 0, 0);
    let endtime = new Date();
    endtime.setHours(23, 59, 59, 999);

    try {
      const tollRecords = await Promise.all(
        dbs.map(async db => ({
          dbName: db,
          records: await GetTollRecordByGate(db, starttime, endtime)
        }))
      );
  
      const transformedData = tollRecords.map(({ dbName, records }) => {

        let totalCount = 0;
        let totalAmount = 0;
        let freePassCount = 0;

        records.forEach(record => {
          totalCount += 1;

          if (record.IsFreePass) {
            freePassCount += 1;
          } else {
            totalAmount += record.TollFare;
          }
        });

        return {
          dbName,
          totalCount,
          totalAmount,
          freePassCount,
        };
      });
      setGateSummaries(transformedData)

    } catch (error) {
      console.error("Error fetching toll records:", error);
    }
  };
  const Refetch = async () => {
    getTollRecords();
  };

  useEffect(() => {
    RefetchForTimer();
    const intervalId = setInterval(RefetchForTimer, 100000);

    return () => clearInterval(intervalId);
  }, []);
  const RefetchForTimer = () => {
    Refetch();
  }


  const gateNames = {
    yt_tolls: "ရွာသစ် တိုးဂိတ်",
    pyg_tolls: "ဘုရားကြီး တိုးဂိတ်",
    tpk_tolls: "သပြေကန် တိုးဂိတ်",
    ttt_tolls: "သံတံတား တိုးဂိတ်",
    kp_tolls: "ကြာပန်း တိုးဂိတ်",
    kk_tolls: "ကွင်းကူး တိုးဂိတ်",
  };

  function codetoName(gateCode) {
    return gateNames[gateCode];
  }


  return (
    <div className="p-2  flex-col h-full grid grid-cols-1 md:grid-cols-2 xl:grid-cols-3 gap-4 overflow-y-scroll">
      {gateSummaries?.map((gate) => (
        <div
          className="flex flex-col justify-center items-center"
          key={gate.dbName}
          onClick={() => navigate(`gate_detail?gatecode=${gate?.dbName}`)}
        >
          <div className="card w-80 sm:w-72 xl:w-72 h-54 bg-[#6d9fa8] shadow-xl">
            <div className="card-body">
              <h2 className="card-title text-white mb-4">
                {codetoName(gate?.dbName)}
              </h2>
              <div className="flex flex-row">
                <CarIcon />
                <label className="pl-5 text-white">
                  Total Count: {gate.totalCount}
                </label>
              </div>
              <div className="flex flex-row">
                <MoneyIcon />
                <label className="pl-5 text-white">
                  Amount: {formatMoney(gate.totalAmount)} K
                </label>
              </div>
              <div className="flex flex-row">
                <CarIcon />
                <label className="pl-5 text-white">
                  Free Pass: {gate.freePassCount}
                </label>
              </div>
            </div>
          </div>
        </div>
      ))}

    </div>

  );
};

export default HomePage;
// 2024-11-28T10:05:23.677
// 2024-11-29T13:16:24.4