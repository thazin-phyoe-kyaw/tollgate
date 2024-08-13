import { useEffect, useState } from "react";

//const defaultImageUrl = `${window._env_.IMAGE_BASE}/default-car.png`;
const defaultImageUrl = "data:image/png;base64,iVBORw0KGgoAAAANSUhEUgAAAAEAAAABCAYAAAAfFcSJAAAADUlEQVR42mP8z/C/HgAGgwJ/lK3Q6wAAAABJRU5ErkJggg==";

const cx = (mods) => {
  const cns = [];

  for (const k in mods) {
    if (mods[k]) {
      cns.push(k);
    }
  }

  return cns.join(" ");
};

const checkImage = (url, callback) => {
  const img = new Image();
  img.onload = () => callback(true);
  img.onerror = () => callback(false);
  img.src = url;
};

const checkImageExists = (url) => {
  return new Promise((resolve) => {
    const img = new Image();
    img.onload = () => resolve(true);
    img.onerror = () => resolve(false);
    img.src = url;
  });
};

const VehicleNumberImageCellRenderer = (props) => {
  const { value, data } = props;

  // const [imageExists, setImageExists] = useState(true);
  // const [imageUrl, setImageUrl] = useState(data.imagePath);

  // useEffect(() => {
  //   console.log("VehicleNumberImageCellRenderer:value", value);
  //   console.log("VehicleNumberImageCellRenderer:data", data);
  //   if (value) {
  //     const imgUrl = `${window._env_.IMAGE_BASE}/${data.imagePath}`;
  //     console.log("VehicleNumberImageCellRenderer:imgUrl", imgUrl);
  //     setImageUrl(imgUrl);
  //     // checkImage(imageUrl, (exists) => {
  //     //   setImageUrl(exists ? imageUrl : defaultImageUrl);
  //     //   setImageExists(exists);
  //     // });
  //   }
  //   //else {
  //   //   setImageUrl(defaultImageUrl);
  //   // }
  // }, [value]);

  const handleImageClick = () => {
    props.onButtonClick(props.data);
  };

  const imageContainerStyle = {
    width: "100px",
    height: "100px", //data.imagePath != "MANUAL" && imageExists ? "150px" : "50px",
    display: "flex",
    justifyContent: "center",
    alignItems: "center",
    overflow: "hidden",
  };

  const imageStyle = {
    maxWidth: "100%",
    maxHeight: "100%",
    objectFit: "contain",
  };

  const handleImageError = (event) => {
    event.target.onerror = null;
    event.target.src = defaultImageUrl;
  };

  return (
    <div className="flex flex-col" style={imageContainerStyle}>
      <div className="font-semibold text-base">{value}</div>
      {data?.imagePath != "MANUAL" && (
        <img src={data?.imagePath} alt="thumbnail" style={imageStyle} loading="lazy" onError={handleImageError} onClick={handleImageClick} />
      )}
    </div>
  );
};

export default VehicleNumberImageCellRenderer;
