import { format } from "date-fns";
import React, { useState } from "react";
import Lightbox from "yet-another-react-lightbox";
import Captions from "yet-another-react-lightbox/plugins/captions";
import Zoom from "yet-another-react-lightbox/plugins/zoom";
import "yet-another-react-lightbox/styles.css";
import "yet-another-react-lightbox/plugins/captions.css";
import "./vehicle_image_viewer.css";

const VehicleImageViewer = (props) => {
  const { data, isOpen, onClose } = props;
  return (
    <Lightbox
      open={isOpen}
      close={() => onClose()}
      slides={[
        {
          src: data.url,
          description: (
            <div className="card rounded-md w-auto bg-neutral/[0.4] text-neutral-content">
              <div className="card-body p-1 items-center text-center">
                <h2 className="card-title">{data.vehicleId}</h2>
                <p>Class : {data.vehicleClassCode}</p>
                <p>
                  {data.tollGateId}, {data.tollLaneName} at {format(data.createdAt, "dd/MM/yyyy HH:mm:ss")}
                </p>
                <p>
                  Route: {data.fromGateCode}-&gt;{data.toGateCode}
                </p>
              </div>
            </div>
          ),
        },
      ]}
      carousel={{
        finite: true,
        preload: 1,
        imageFit: "contain",
        padding: "8px",
        spacing: "30%",
      }}
      render={{
        buttonPrev: () => null,
        buttonNext: () => null,
      }}
      plugins={[Captions, Zoom]}
    />
  );
};

export default VehicleImageViewer;
