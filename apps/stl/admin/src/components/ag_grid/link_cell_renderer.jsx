import React from "react";

const LinkCellRenderer = (props) => {
  const { data, value, colDef } = props;

  if (!data.imagePath || data.imagePath === "MANUAL") {
    return <span>{value}</span>;
  } else {
    const imageUrl = `${window._env_.IMAGE_BASE}/${data.imagePath}`;
    return (
      <a href={imageUrl} className=" link link-primary" target="_blank" rel="noopener noreferrer">
        {value}
      </a>
    );
  }
};

export default LinkCellRenderer;
