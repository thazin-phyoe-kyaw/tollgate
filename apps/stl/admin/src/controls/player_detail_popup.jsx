import React, { useState, useEffect, useMemo } from "react";
import { useQuery, useMutation, useLazyQuery } from "@apollo/client";
import { useNavigate } from "react-router-dom";
import LoadingIndicator from "../components/loading_indicator";
import withUser from "../hocs/with_user";
import { get_wallet_pouches } from "../data/graphql/wallet_pouch";

const PlayerDetailPage = (props) => {
  const { id, value, onClose } = props;
  const [loadData, { loading: dataLoading, data: allData, refetch }] = useLazyQuery(get_wallet_pouches, {
    variables: {
      where: {
        wallet_id: {
          equals: value,
        },
      },
    },
  });
  const [walletpouch, setWalletPouch] = useState([]);
  const [rowCount, setRowCount] = useState(0);
  let [loading, setLoading] = useState(true);
  const navigate = useNavigate();

  useEffect(() => {
    loadData();
  }, []);

  useEffect(() => {
    setLoading(dataLoading);
    if (!dataLoading && allData) {
      console.log(allData);
      let dataRecord = allData.walletPouches;
      if (dataRecord) {
        setWalletPouch(dataRecord);
        setRowCount(dataRecord.length);
      }
    }
  }, [dataLoading]);

  return (
    <>
      <input type="checkbox" id={id} className="modal-toggle" />
      <div className="modal w-full">
        <div className="modal-box relative w-11/12 max-w-3xl">
          <label htmlFor={id} className="btn btn-sm btn-circle absolute right-2 top-2">
            ✕
          </label>
          <div>
            {/* <h3 className="text-lg font-bold">{roomName}</h3> */}
            <div className="p-2 w-full h-[calc(100vh-300px)]">
              {walletpouch &&
                walletpouch.map((w) => {
                  <div className="card w-96 bg-base-100 shadow-xl">
                    <div className="card-body">
                      <div className="card-actions justify-end"></div>
                      <h2 className="card-title">{w.name}</h2>
                      <p>{w.currency}</p>
                      <p>{w.amount}</p>
                    </div>
                  </div>;
                })}
            </div>
            <LoadingIndicator loading={loading} color="#000099" />
          </div>
        </div>
      </div>
    </>
  );
};

export default withUser(PlayerDetailPage);
