import React, { forwardRef, memo, useEffect, useImperativeHandle, useRef, useState } from "react";
import ReactDOM from "react-dom";

const PictureSelectorCellEditor = memo(
  forwardRef((props, ref) => {
    const [value, setValue] = useState(props.value);
    const [image, setImage] = useState();
    const refContainer = useRef(null);
    const refButton = useRef(null);

    useEffect(() => {
      if (value) {
        if (typeof value.name == "string") {
          setImage(URL.createObjectURL(value));
        } else {
          setImage(value);
        }
      }
      refContainer.current.focus();
      refButton.current.click();
    }, []);

    useImperativeHandle(ref, () => {
      return {
        getValue() {
          return value;
        },
      };
    });

    const getGui = () => {
      return refContainer.current;
    };

    const afterGuiAttached = () => {
      //
    };

    const getValue = () => {
      console.log(value);
      return value;
    };

    const destroy = () => {};

    const isPopup = () => {
      return true;
    };

    const handleSelectFile = (e) => {
      if (e.target.files.length > 0) {
        setValue(e.target.files[0]);
        setTimeout(() => props.api.stopEditing(), 100);
      }
    };

    return (
      <div className="w-full h-full flex justify-center" ref={refContainer}>
        <img src={image} style={{ height: props.eGridCell.offsetHeight - 2 }}></img>
        <input type="file" accept="image/png, image/jpeg" className="hidden" ref={refButton} onChange={handleSelectFile} />
      </div>
    );
  })
);

export default PictureSelectorCellEditor;
