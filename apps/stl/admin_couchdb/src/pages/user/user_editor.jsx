

import React, { useCallback, useEffect, useState } from "react";
import { Controller, useForm } from "react-hook-form";
import { useAuth } from "../../auth/auth_provider";
import { userRoles } from "../../constants";
import { GetGates, GetTollFares, GetVehicleClasses } from "../../data";
import Select from "react-select";
const UserEditor = (props) => {
  const { isCreateForm, initialData, formSchema, handleSave, handleBack } =
    props;

  const [vehicleClasses, setVehicleClasses] = useState([]);
  const [gates, setGates] = useState([]);
  const [tollfares, setTollFares] = useState([]);
  const [vehicle, setVehicle] = useState("");
  const [from, setFrom] = useState("");
  const [to, setTo] = useState("");
  const [fromCode, setFromCode] = useState("");
  const [toCode, setToCode] = useState("");
  const [fare, setFare] = useState("");
  const [user, setUser] = useState({
    name: initialData.name,
    status: initialData.status,
    tollGateName: initialData?.tollGateName,
    password: initialData.password,
    role: initialData.role,
  });

  const auth = useAuth();
  const {
    register,
    handleSubmit,
    reset,
    setValue,
    control,
    formState: { errors, isDirty, isValid, dirtyFields },
  } = useForm({
    defaultValues: {
      name: initialData?.name,
      password: initialData.password,
      role: initialData.role,
      type: initialData.type,
      tollGateName: initialData?.tollGateName,
      status: initialData?.status,
    },
  });
  console.log(initialData, "INI")

  const onSubmit = (data) => {
    console.log(data, "cd");
    handleSave(data, initialData);
  };

  const handleReset = () => {
    reset(user);
  };

  const fetchData = useCallback(async () => {
    const data = await GetVehicleClasses();
    setVehicleClasses(data);
  }, []);

  useEffect(() => {
    fetchData().catch(console.error);
  }, []);

  useEffect(() => {
    const fetchData = async () => {
      try {
        const data = await GetGates();
        setGates(data);
      } catch (error) {
        console.error(error, "Error Fetching Gates in user_editor.js");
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
        console.error(error, "Error Fetching TollFares in user_editor.js");
      }
    };

    fetchData();
  }, []);

  useEffect(() => {
    // Set the form values based on the passed-in initialValues prop
    setValue("name", initialData?.name);
    setValue("password",initialData?.password)
    if (typeof initialData.tollGateName === 'string') {
      setValue("tollGateName", initialData.tollGateName?.split(","));
    }
    setValue("status", String(initialData?.status))
    // setValue("role", initialData.role);
    // setValue("password", initialData.password);
  }, [initialData, setValue]);

  const tollGatesOptions = [
    { value: "YT", label: "ရွာသစ် တိုးဂိတ်" },
    { value: "PYG", label: "ဘုရားကြီး တိုးဂိတ်" },
    { value: "TPK", label: "သပြေကန် တိုးဂိတ်" },
    { value: "TTT", label: "သံတံတား တိုးဂိတ်" },
    { value: "KP", label: "ကြာပန်း တိုးဂိတ် " },
    { value: "KK", label: "ကွင်းကူး တိုးဂိတ်" },
  ];
  const statusOptions = [
    { value: "true", label: "Active" },
    { value: false, label: "Inactive" },
  ];

  const filteredRoles = () => {
    let user_roles = [...userRoles];
    // try {
    //   if (auth?.user) {
    //     const user = auth?.user;
    //     const authorizedRoles = getAuthorizedRoles(user.role);
    //     user_roles = userRoles.filter((r) => authorizedRoles.includes(r.value));
    //   }
    // } catch (err) {
    //   console.log(err);
    // }

    // //console.log(user_roles);
    return user_roles;
  };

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
                className="w-64  input input-primary input-md"
                {...register("name", { required: true })}
              // readOnly={!isCreateForm}
              />
              <ErrorMessage field={errors.name} />
            </div>
          </div>
          <div className="flex flex-nowrap">
            <div className="w-16 md:w-48 p-2 m-2 label">Password</div>
            <div className="p-2 m-2 mx-4 flex flex-col">
              <input
                type={isCreateForm ? "text" : "password"}  // Temporarily showing the password in text for editing
                name="password"
                placeholder="Password"
                className="w-64 input input-primary input-md"
                {...register("password", { required: true })}
                defaultValue={initialData?.password}  // Ensuring initial value is set
              />
              <ErrorMessage field={errors.password} />
            </div>
          </div>

          {/* <div className="flex flex-nowrap">
            <div className="w-16 md:w-48 p-2 m-2 label">Password</div>
            <div className="p-2 m-2 mx-4 flex flex-col">
              <input
                type="text"
                name="password"
                placeholder="Password"
                className="w-64 input input-primary input-md"
                {...register("password", { required: true })}
              />
              <ErrorMessage field={errors.password} />
            </div>
          </div> */}
          <div className="flex flex-nowrap w-full">
            <div className="w-48 p-2 m-2 label">Toll Gates</div>
            <div className="p-2 m-2 flex  flex-wrap">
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
          {/* <div className="flex flex-nowrap">
            <div className="w-24 md:w-48 p-2 m-2 label">Role</div>
            <div className="p-2 mx-4 m-2 md:mx-2 flex flex-col">
              <select
                className="select select-primary w-64 "
                name="role"
                {...register("role")}
              >
                <option value="">Select Role</option>
                {userRoles &&
                  userRoles?.map((r) => (
                    <option key={r.value} value={r.value}>
                      {r.label}
                    </option>
                  ))}
              </select>
              <ErrorMessage field={errors.role} />
            </div>
          </div> */}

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
              className="mx-1 lg:mx-6  py-3 h-12 w-24 btn btn-primary"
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
          {/* <div>{loginError && <span className="text-sm text-red-500">{loginError}</span>}</div> */}
        </div>
      </form>
    </div>
  );
};

export default UserEditor;




