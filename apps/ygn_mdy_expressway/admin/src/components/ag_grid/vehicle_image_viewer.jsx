import { format } from "date-fns";
import React, { useState } from "react";
import Lightbox from "yet-another-react-lightbox";
import Captions from "yet-another-react-lightbox/plugins/captions";
import Zoom from "yet-another-react-lightbox/plugins/zoom";
import "yet-another-react-lightbox/styles.css";
import "yet-another-react-lightbox/plugins/captions.css";
import "./vehicle_image_viewer.css";
import { numberWithCommas } from "../../helpers/number_helper";

const VehicleImageViewer = (props) => {
  const { data, gate, isOpen, onClose } = props;

  return (
    <Lightbox
      open={isOpen}
      close={() => onClose()}
      slides={[
        {
          src: data.imagePath,
          description: (
            <div className="card rounded-sm w-auto bg-neutral/[0.8] text-neutral-content">
              <div className="card-body p-1 items-center text-center">
                <div className="flex flex-row place-items-center">
                  <h2 className="card-title">{data.vehicleId}</h2>
                  <h4 className="pl-2">(Class : {data.vehicleClassCode})</h4>
                </div>

                <p>
                  {data.tollGateName}, {data.tollLaneName}
                </p>
                <p>{format(data.createdAt, "dd/MM/yyyy HH:mm:ss")}</p>
                <div className="flex flex-row place-items-center">
                  <div>
                    Route: {data.fromGateCode}-&gt;{data.toGateCode}
                  </div>
                  <div className="pl-3">Toll Fare: {numberWithCommas(data.tollFare)}</div>
                </div>
              </div>
            </div>
          ),
        },
      ]}
      carousel={{
        finite: true,
        preload: 1,
        imageFit: "contain",
        padding: "2px",
        spacing: "30%",
      }}
      render={{
        buttonPrev: () => null,
        buttonNext: () => null,
      }}
      plugins={[Captions, Zoom]}
      styles={{
        container: {
          width: "60%",
          height: "80%",
          margin: "0 auto",
          position: "absolute",
          top: "160px",
        },
        // Adjust overlay and background if necessary
        overlay: {
          backgroundColor: "rgba(0, 0, 0)",
        },
        // Adjust content styles as per your requirement
        content: {
          maxWidth: "100%",
          maxHeight: "100%",
        },
      }}
    />
  );
};

export default VehicleImageViewer;
