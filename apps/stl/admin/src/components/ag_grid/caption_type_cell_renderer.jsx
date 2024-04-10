import React from "react";
import { captionTypes } from "../../constants";

const CaptionTypeCellRenderer = (props) => {
  const { value } = props;

  return (
    <div className="w-full h-9 flex items-center">
      <span className="text-sm w-full">{captionTypes[value]}</span>
    </div>
  );
};

export default CaptionTypeCellRenderer;
