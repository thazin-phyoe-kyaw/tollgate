import React, { useState } from 'react';
import Zoom from 'react-medium-image-zoom';
import 'react-medium-image-zoom/dist/styles.css';
import Modal from 'react-modal';

Modal.setAppElement('#root'); // Set your root element for accessibility

const ImageLinkCellRenderer = (props) => {
  const { data, value } = props;
  const [isOpen, setIsOpen] = useState(false);

  if (!data.imagePath || data.imagePath === "MANUAL") {
    return <span>{value}</span>;
  } else {
    const imageUrl = `${window._env_.IMAGE_BASE}/${data.imagePath}`;
    return (
      <div>
        <a
          href="#"
          className="link link-primary"
          onClick={(e) => {
            e.preventDefault();
            setIsOpen(true);
          }}
        >
          {value}
        </a>
        <img
          src={imageUrl}
          alt={value}
          style={{ width: '320px', height: '200px', cursor: 'pointer' }}
          onClick={() => setIsOpen(true)}
        />
        <Modal
          isOpen={isOpen}
          onRequestClose={() => setIsOpen(false)}
          contentLabel="Image Zoom Modal"
          style={{
            content: {
              top: '50%',
              left: '50%',
              right: 'auto',
              bottom: 'auto',
              marginRight: '-50%',
              transform: 'translate(-50%, -50%)',
              padding: '0',
              border: 'none',
              background: 'none',
            },
            overlay: {
              backgroundColor: 'rgba(0, 0, 0, 0.75)',
            },
          }}
        >
          <Zoom>
            <img src={imageUrl} alt={value} style={{ width: '100%' }} />
          </Zoom>
        </Modal>
      </div>
    );
  }
};

export default ImageLinkCellRenderer;
