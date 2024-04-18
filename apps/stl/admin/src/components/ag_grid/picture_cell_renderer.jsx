import React, { useEffect, useState } from "react";

const PictureCellRenderer = (props) => {
  const { value, eGridCell } = props;
  const [image, setImage] = useState();

  useEffect(() => {
    if (value) {
      if (typeof value.name == "string") {
        setImage(URL.createObjectURL(value));
      } else {
        setImage(value);
      }
    }
  }, []);

  return (
    <div className="w-full flex justify-center">
      <img src={image} style={{ height: eGridCell.offsetHeight - 2 }} />
    </div>
  );
};

export default PictureCellRenderer;
