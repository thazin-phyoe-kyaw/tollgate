import React from "react";

const LinkCellRenderer = (props) => {
  const { data, value, colDef } = props;

  if (!data.imagePath || data.imagePath === "MANUAL") {
    return <span>{value}</span>;
  } else {
    console.log(window._env_.IMAGE_BASE);
    const imageUrl = `${window._env_.IMAGE_BASE}/${data.imagePath}`;
    return (
      <a
        href={imageUrl}
        className=" link link-primary"
        target="_blank"
        rel="noopener noreferrer"
      >
        {value}
      </a>
    );
  }
};

export default LinkCellRenderer;
// import React from "react";

// const LinkCellRenderer = (props) => {
//   const { data, value, colDef } = props;
//   if (!data.imagePath || data.imagePath === "MANUAL") {
//     return <span>{value}</span>;
//   } else {
//     let frontSting =
//       "http://firebasestorage.googleapis.com/v0/b/iv-tgms.appspot.com/o/images%2F";
//     let endString = "?alt=media";
//     let imagepathfull = data.imagePath;
//     let imagepath = imagepathfull.split("\\");
//     let path = `${frontSting}${imagepath[0]}%2F${imagepath[1]}${endString}`;
//     const imageUrl = `${window._env_.IMAGE_BASE}/${data.imagePath}`;
//     return (
//       <a
//         href={path}
//         className=" link link-primary"
//         target="_blank"
//         rel="noopener noreferrer"
//       >
//         {value}
//       </a>
//     );
//   }
// };

// export default LinkCellRenderer;
