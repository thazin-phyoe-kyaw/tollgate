import React, { useEffect, useState } from "react";

const ColorCellRenderer = (props) => {
  const { value, eGridCell } = props;

  return (
    <div className="w-full flex justify-center">
      <div className="p-[1px] bg-white rounded-md cursor-pointer inline-block shadow-sm">
        <div className="w-14 h-9 rounded-sm text-center" style={{ background: value }}>
          <span className="invert text-xs w-full">{value}</span>
        </div>
      </div>
    </div>
  );
};

export default ColorCellRenderer;
