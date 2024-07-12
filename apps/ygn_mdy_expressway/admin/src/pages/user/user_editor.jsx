import React, { useCallback, useEffect, useState } from "react";
import { useForm } from "react-hook-form";
import { useAuth } from "../../auth/auth_provider";
import { userRoles } from "../../constants";
import { GetGates, GetTollFares, GetVehicleClasses } from "../../data";

const UserEditor = (props) => {
  const { isCreateForm, initialData, handleSave, handleBack } = props;

  const [vehicleClasses, setVehicleClasses] = useState([]);
  const [gates, setGates] = useState([]);
  const [tollfares, setTollFares] = useState([]);
  const [errorMessage, setErrorMessage] = useState("");

  const auth = useAuth();

  const {
    register,
    handleSubmit,
    reset,
    setValue,
    formState: { errors, isDirty, isValid },
  } = useForm({
    defaultValues: {
      name: initialData?.name,
      tollGateName: initialData?.tollGateName,
      status: String(initialData?.status),
    },
  });

  const onSubmit = (data) => {
    if (data.name !== initialData?.name) {
      setErrorMessage("Name cannot be changed.");
      return;
    }
    handleSave(data, initialData);
  };

  const handleReset = () => {
    reset({
      name: initialData?.name,
      tollGateName: initialData?.tollGateName,
      status: String(initialData?.status),
    });
    setErrorMessage("");
  };

  const fetchData = useCallback(async () => {
    const data = await GetVehicleClasses();
    setVehicleClasses(data);
  }, []);

  useEffect(() => {
    fetchData().catch(console.error);
  }, [fetchData]);

  useEffect(() => {
    const fetchData = async () => {
      try {
        const data = await GetGates();
        setGates(data);
      } catch (error) {
        console.error("Error Fetching Gates in user_editor.js", error);
      }
    };

    fetchData();
  }, []);

  useEffect(() => {
    const fetchData = async () => {
      try {
        const data = await GetTollFares();
        setTollFares(data);
      } catch (error) {
        console.error("Error Fetching TollFares in user_editor.js", error);
      }
    };

    fetchData();
  }, []);

  useEffect(() => {
    setValue("name", initialData?.name);
    if (typeof initialData.tollGateName === 'string') {
      setValue("tollGateName", initialData.tollGateName?.split(","));
    }
    setValue("status", String(initialData?.status));
  }, [initialData, setValue]);

  const tollGatesOptions = [
    { value: "3Jun", label: "3Jun" },
    { value: "PHYU", label: "PHYU" },
    { value: "CJun", label: "CJun" },
    { value: "MTL", label: "MTL" },
    { value: "SKI", label: "SKI" },
    { value: "TGT", label: "TGT" },
  ];
  const statusOptions = [
    { value: "true", label: "Active" },
    { value: false, label: "Inactive" },
  ];

  const ErrorMessage = (props) => {
    const { field } = props;
    if (field)
      return <span className="text-sm text-red-500 mx-2">{field.message}</span>;
    else return <></>;
  };

  return (
    <div>
      <div className="w-full flex flex-wrap p-1 pb-2"></div>
      <form autoComplete="off" onSubmit={handleSubmit(onSubmit)}>
        <div className="form-control">
          <div className="flex flex-nowrap">
            <div className="w-48 p-2 m-2 label">Name</div>
            <div className="p-2 m-2 mx-4 flex flex-col">
              <input
                type="text"
                name="name"
                placeholder="Name"
                className="w-64 input input-primary input-md"
                readOnly={!isCreateForm}
                {...register("name", { required: true })}
              />
              <ErrorMessage field={errors.name} />
              {errorMessage && <span className="text-sm text-red-500 mx-2">{errorMessage}</span>}
            </div>
          </div>
          <div className="flex flex-nowrap w-full">
            <div className="w-48 p-2 m-2 label">Toll Gates</div>
            <div className="p-2 m-2 flex flex flex-wrap">
              {tollGatesOptions.map((option) => (
                <label key={option.value} className="flex items-center space-x-2 mx-4">
                  <input
                    type="checkbox"
                    value={option.value}
                    {...register("tollGateName", { required: true })}
                  />
                  <span>{option.label}</span>
                </label>
              ))}
              {errors.tollGates && <span className="text-red-500">Please select at least one toll gate</span>}
            </div>
          </div>
          
          <div className="flex flex-nowrap w-full">
            <div className="w-48 p-2 m-2 label">Status</div>
            <div className="p-2 m-2 flex flex-wrap">
              {statusOptions.map((option) => (
                <label key={option.value} className="flex items-center space-x-2 mx-4">
                  <input
                    type="radio"
                    name="status"
                    value={option.value}
                    {...register("status", { required: true })}
                  />
                  <span>{option.label}</span>
                </label>
              ))}
              {errors.status && <span className="text-red-500">Please select a status</span>}
            </div>
          </div>
          <div className="flex flex-nowrap p-3">
            <button
              aria-label="back"
              onClick={handleBack}
              className="mx-1 lg:mx-6 py-3 h-12 w-24 btn"
            >
              Back
            </button>
            <button
              type="submit"
              disabled={!(isDirty && isValid)}
              className="mx-1 lg:mx-6 py-3 h-12 w-24 btn btn-primary"
            >
              Save
            </button>
            <button
              disabled={!isDirty}
              className="mx-1 lg:mx-6 py-3 h-12 w-24 btn btn-primary"
              onClick={handleReset}
            >
              Clear
            </button>
          </div>
        </div>
      </form>
    </div>
  );
};

export default UserEditor;
