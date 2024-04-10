import React, { forwardRef, memo, useEffect, useImperativeHandle, useRef, useState } from "react";
import ReactDOM from "react-dom";
import ItemDetailPopup from "../../controls/item_detail_popup";

const ItemDetailEditor = memo(
  forwardRef((props, ref) => {
    const [id, value, setValue] = useState(props.value);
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

    return <ItemDetailPopup id={id} value={value} onChange={setValue} show={true} api={props.api} ref={refContainer} />;
  })
);

export default ItemDetailEditor;
