import React, { useEffect, useState } from "react";
import ItemDetailPopUpPage from "../../controls/item_detail_popup";

const itemDetailRenderer = (props) => {
  const { id, onClose, value } = props;
  console.log(props);
  return (
    <div className="w-full flex justify-center">
      <div className="p-[1px] bg-white rounded-md cursor-pointer inline-block shadow-sm">
        <div className="w-14 h-9 rounded-sm text-center">
          <ItemDetailPopUpPage id={id} onClose={onClose} value={value} />
        </div>
      </div>
    </div>
  );
};

export default itemDetailRenderer;
