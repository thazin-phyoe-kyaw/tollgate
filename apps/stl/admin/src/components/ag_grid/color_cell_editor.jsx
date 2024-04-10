import React, { forwardRef, memo, useEffect, useImperativeHandle, useRef, useState } from "react";
import ReactDOM from "react-dom";
import ColorPickerAgGrid from "../color_picker_aggrid";

const ColorCellEditor = memo(
  forwardRef((props, ref) => {
    const [value, setValue] = useState(props.value);
    const refContainer = useRef(null);
    const refButton = useRef(null);

    useEffect(() => {
      // ReactDOM.findDOMNode(refContainer.current).focus();
      // refButton.current.click();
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

    return <ColorPickerAgGrid value={value} onChange={setValue} show={true} api={props.api} ref={refContainer} />;
  })
);

export default ColorCellEditor;
