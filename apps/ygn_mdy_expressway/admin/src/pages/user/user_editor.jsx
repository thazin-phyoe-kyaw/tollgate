import React, { useCallback, useEffect, useState } from "react";
import { useForm } from "react-hook-form";
import { useAuth } from "../../auth/auth_provider";
import { userRoles } from "../../constants";
import { GetGates, GetTollFares, GetVehicleClasses } from "../../data";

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
    password: initialData.password,
    role: initialData.role,
  });
  const auth = useAuth();
  console.log(vehicleClasses);
  console.log(gates);
  console.log(tollfares);
  const {
    register,
    handleSubmit,
    reset,
    setValue,
    control,
    formState: { errors, isDirty, isValid, dirtyFields },
  } = useForm({
    defaultValues: {
      name: initialData.name,
      password: initialData.password,
      role: initialData.role,
    },
  });

  const onSubmit = (data) => {
    console.log(data);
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
    setValue("name", initialData.name);
    setValue("role", initialData.role);
    setValue("password", initialData.password);
  }, [initialData, setValue]);

  // const getAuthorizedRoles = (role) => {
  //   const currentRole = userRoles.find((r) => r.value === role);
  //   if (currentRole) {
  //     return currentRole.creatable;
  //   }
  // };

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
      <div className="w-full flex flex-wrap p-1 pb-2">
        <div className="flex flex-wrap">
          <div className="flex flex-nowrap mx-0 md:mx-2 mt-2">
            <select
              id="vehicleClass"
              className=" p-2 w-24 h-10 select select-primary select-sm rounded-lg border border-slate-300 bg-transparent  hover:border-slate-400 focus:z-10 focus:border-primary dark:border-navy-450 dark:hover:border-navy-400 dark:focus:border-accent text-left"
              onChange={(e) => setVehicle(e.target.value)}
            >
              {vehicleClasses &&
                vehicleClasses.map((vc) => (
                  <option key={vc.Id} value={vc.Id}>
                    {vc?.Name}
                  </option>
                ))}
            </select>
          </div>
          <div className="flex flex-nowrap mx-0 md:mx-2 mt-2">
            <select
              id="lane"
              className=" p-2 w-20 h-10 select select-primary select-sm rounded-lg border border-slate-300 bg-transparent  hover:border-slate-400 focus:z-10 focus:border-primary dark:border-navy-450 dark:hover:border-navy-400 dark:focus:border-accent text-left"
              onChange={(e) => setFrom(parseInt(e.target.value))}
            >
              <option value="">From</option>

              {tollfares.map((r) => (
                <option key={r._id} value={r._id}>
                  {r.From}
                </option>
              ))}
            </select>
          </div>
          <div className="flex flex-nowrap mx-0 md:mx-2 mt-2">
            <select
              id="lane"
              className=" p-2 w-20 h-10 select select-primary select-sm rounded-lg border border-slate-300 bg-transparent  hover:border-slate-400 focus:z-10 focus:border-primary dark:border-navy-450 dark:hover:border-navy-400 dark:focus:border-accent text-left"
              onChange={(e) => setTo(parseInt(e.target.value))}
            >
              <option value="">To</option>

              {tollfares.map((r) => (
                <option key={r._id} value={r._id}>
                  {r.To}
                </option>
              ))}
            </select>
          </div>
          <div className="flex flex-nowrap mx-0 md:mx-2 mt-2">
            <select
              id="lane"
              className=" p-2 w-28 h-10 select select-primary select-sm rounded-lg border border-slate-300 bg-transparent  hover:border-slate-400 focus:z-10 focus:border-primary dark:border-navy-450 dark:hover:border-navy-400 dark:focus:border-accent text-left"
              onChange={(e) => setFromCode(parseInt(e.target.value))}
            >
              <option value="">From Code</option>
              {tollfares.map((r) => (
                <option key={r._id} value={r._id}>
                  {r.FromCode}
                </option>
              ))}
            </select>
          </div>
          <div className="flex flex-nowrap mx-0 md:mx-2 mt-2">
            <select
              id="lane"
              className=" p-2 w-24 h-10 select select-primary select-sm rounded-lg border border-slate-300 bg-transparent  hover:border-slate-400 focus:z-10 focus:border-primary dark:border-navy-450 dark:hover:border-navy-400 dark:focus:border-accent text-left"
              onChange={(e) => setToCode(parseInt(e.target.value))}
            >
              <option value="">To Code</option>

              {tollfares.map((r) => (
                <option key={r._id} value={r._id}>
                  {r.ToCode}
                </option>
              ))}
            </select>
          </div>
          <div className="flex flex-nowrap mx-2 mt-2">
            <input
              type="number"
              className="form-input w-20 peer rounded-lg border border-slate-300 bg-transparent p-2 placeholder:text-slate-400/70 hover:z-10 hover:border-slate-400 focus:z-10 focus:border-primary dark:border-navy-450 dark:hover:border-navy-400 dark:focus:border-accent text-left"
              placeholder="Fare"
              // onChange={handleNumberPlate}
            ></input>
          </div>
        </div>
      </div>
      <form autoComplete="off" onSubmit={handleSubmit(onSubmit)}>
        <div className="form-control">
          <div className="flex flex-nowrap">
            <div className="w-48 p-2 m-2 label">Name</div>
            <div className="p-2 m-2 flex flex-col">
              <input
                type="text"
                name="name"
                placeholder="Name"
                className="w-64  input input-primary input-md"
                {...register("name", { required: true })}
              />
              <ErrorMessage field={errors.name} />
            </div>
          </div>
          <div className="flex flex-nowrap">
            <div className="w-24 md:w-48 p-2 m-2 label">Role</div>
            <div className="p-2 mx-4 m-2 md:mx-2 flex flex-col">
              <select
                className="select select-primary w-64 "
                name="role"
                {...register("role")}
              >
                <option value="">Select Role</option>
                {userRoles &&
                  userRoles.map((r) => (
                    <option key={r.value} value={r.value}>
                      {r.label}
                    </option>
                  ))}
              </select>
              <ErrorMessage field={errors.role} />
            </div>
          </div>
          <div className="flex flex-nowrap">
            <div className="w-16 md:w-48 p-2 m-2 label">Password</div>
            <div className="p-2 m-2 flex flex-col">
              <input
                type="text"
                name="password"
                placeholder="Password"
                className="w-64 input input-primary input-md"
                {...register("password", { required: true })}
              />
              <ErrorMessage field={errors.password} />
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
