/* eslint-disable no-unused-vars */
import React, { useEffect, useState } from "react";
import { useForm, Controller } from "react-hook-form";
import { useAuth } from "../../auth/auth_provider";
import { userRoles } from "../../constants";

const UserEditor = (props) => {
  const { isCreateForm, initialData, formSchema, handleSave, handleBack } = props;
  console.log(initialData);
  const [user, setUser] = useState({ name: initialData.name, password: initialData.password, role: initialData.role });
  console.log(user);
  const auth = useAuth();

  const {
    register,
    handleSubmit,
    reset,
    setValue,
    control,
    formState: { errors, isDirty, isValid, dirtyFields },
  } = useForm({
    defaultValues: { name: initialData.name, password: initialData.password, role: initialData.role },
  });

  const onSubmit = (data) => {
    console.log(data);
    handleSave(data, initialData);
  };

  const handleReset = () => {
    reset(user);
  };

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
    if (field) return <span className="text-sm text-red-500 mx-2">{field.message}</span>;
    else return <></>;
  };

  return (
    <form autoComplete="off" onSubmit={handleSubmit(onSubmit)}>
      <div className="form-control">
        <div className="flex flex-nowrap">
          <div className="w-48 p-2 m-2 label">Name</div>
          <div className="p-2 m-2 flex flex-col">
            <input type="text" name="name" placeholder="Name" className="w-64  input input-primary input-md" {...register("name", { required: true })} />
            <ErrorMessage field={errors.name} />
          </div>
        </div>
        <div className="flex flex-nowrap">
          <div className="w-24 md:w-48 p-2 m-2 label">Role</div>
          <div className="p-2 mx-4 m-2 md:mx-2 flex flex-col">
            <select className="select select-primary w-64 " name="role" {...register("role")}>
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
          <button aria-label="back" onClick={handleBack} className="mx-1 lg:mx-6 py-3 h-12 w-24 btn">
            Back
          </button>
          <button type="submit" disabled={!(isDirty && isValid)} className="mx-1 lg:mx-6  py-3 h-12 w-24 btn btn-primary">
            Save
          </button>
          <button disabled={!isDirty} className="mx-1 lg:mx-6 py-3 h-12 w-24 btn btn-primary" onClick={handleReset}>
            Clear
          </button>
        </div>
        {/* <div>{loginError && <span className="text-sm text-red-500">{loginError}</span>}</div> */}
      </div>
    </form>
  );
};

export default UserEditor;
