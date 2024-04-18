import {
  ref,
  uploadBytesResumable,
  getDownloadURL,
  deleteObject,
} from "firebase/storage";
import { storage } from "./firebase";

export const uploadImageToStorage = async (file, prefix, folder = "images") => {
  // Validate the prefix
  if (!prefix || prefix.includes("/") || prefix.includes(".")) {
    throw new Error("Invalid prefix provided for filename.");
  }

  // Extract file extension
  const fileExtension = file.name.split(".").pop();
  if (!fileExtension || fileExtension === file.name) {
    throw new Error("Unable to extract valid file extension.");
  }

  // Generate a unique name by appending a timestamp to the prefix
  const uniqueFileName = `${prefix}-${Date.now()}.${fileExtension}`;

  const storageRef = ref(storage, `${folder}/${uniqueFileName}`);
  const uploadTask = uploadBytesResumable(storageRef, file);

  return new Promise((resolve, reject) => {
    uploadTask.on(
      "state_changed",
      null,
      (error) => {
        reject(error);
      },
      async () => {
        const downloadURL = await getDownloadURL(uploadTask.snapshot.ref);
        resolve(downloadURL);
      }
    );
  });
};

export const deleteImageFromStorage = async (imageURL) => {
  // Extract the correct file path from the URL

  const path = decodeURIComponent(imageURL.split("/o/")[1].split("?")[0]);

  // Reference to the image in Firebase Storage using the extracted path
  const imageRef = ref(storage, path);

  try {
    await deleteObject(imageRef);
    return true;
  } catch (error) {
    console.error("Error deleting image:", error);
    return false;
  }
};

export const handleFileUpload = async (
  selectedFile,
  originalFileURL,
  prefix,
  fileInputChanged = false, // New parameter
  folder = "images"
) => {
  if (selectedFile && originalFileURL) {
    // A file was selected, and there's an original file.
    // Delete the original file and upload the new one.

    await deleteImageFromStorage(originalFileURL);
    return await uploadImageToStorage(selectedFile, nameToSlug(prefix), folder);
  } else if (selectedFile) {
    // A file was selected, and there's no original file.
    // Simply upload the new file.

    return await uploadImageToStorage(selectedFile, nameToSlug(prefix), folder);
  } else if (!selectedFile && originalFileURL && fileInputChanged) {
    // Only delete if there's an original file, no new file, and the file input was changed

    await deleteImageFromStorage(originalFileURL);
  }
  return null;
};

function nameToSlug(name) {
  return name
    .toLowerCase()
    .replace(/\s+/g, "_") // Replace spaces with underscores
    .replace(/[^a-z0-9_]/g, "_"); // Replace all non-alphanumeric characters (excluding underscores) with underscores
}
