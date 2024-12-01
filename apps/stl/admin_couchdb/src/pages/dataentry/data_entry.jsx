import React, { useEffect, useState } from "react";
import { useForm } from "react-hook-form";
import DatePicker from "react-datepicker";
import "react-datepicker/dist/react-datepicker.css";

const DataEntry = () => {
  const [sdate, setSdate] = useState(null);
  console.log(sdate);

  const onSubmit = (data) => {
    console.log(data, "cd");
  };

  const ErrorMessage = (props) => {
    const { field } = props;
    if (field)
      return <span className="text-sm text-red-500 mx-2">{field.message}</span>;
    else return <></>;
  };

  const {
    register,
    handleSubmit,
    reset,
    setValue,
    control,
    formState: { errors, isDirty, isValid, dirtyFields },
  } = useForm({
    defaultValues: {},
  });

  return (
    <div className="flex flex-col">
      <div className="flex flex-col">
        {/* First Block */}
        <div className="flex justify-between p-5">
          <p className="font-bold">Lane-1 UP</p>
          <p className="font-bold text-2xl">Tollgate Management System v5.1</p>
          <p className="font-bold">operator</p>
        </div>

        {/* Second Block */}
        <div className="p-5 my-4">
          <div className="grid grid-cols-4 gap-2 border border-sky-500 p-4">
            <div className="bg-green-500 text-center py-10">
              <p className="font-semibold text-lg text-white">PHYU</p>
            </div>
            <div className="bg-red-300 text-center py-10">
              <p className="font-semibold text-lg">CJun</p>
            </div>
            <div className="bg-green-500 text-center py-10">
              <p className="font-semibold text-lg text-white">MTL</p>
            </div>
            <div className="bg-green-500 text-center py-10">
              <p className="font-semibold text-lg text-white">SKI</p>
            </div>
            <div className="bg-sky-300 text-center py-10">
              <p className="font-semibold text-lg">01</p>
            </div>
            <div className="bg-sky-300 text-center py-10">
              <p className="font-semibold text-lg">02</p>
            </div>
            <div className="bg-sky-300 text-center py-10">
              <p className="font-semibold text-lg">03</p>
            </div>
            <div className="bg-sky-300 text-center py-10">
              <p className="font-semibold text-lg">04</p>
            </div>
            <div className="bg-sky-300 text-center py-10">
              <p className="font-semibold text-lg">5(5T)</p>
            </div>
            <div className="bg-sky-300 text-center py-10">
              <p className="font-semibold text-lg">6(6T)</p>
            </div>
            <div className="bg-sky-300 text-center py-10">
              <p className="font-semibold text-lg">7(9T)</p>
            </div>
            <div className="bg-sky-300 text-center py-10">
              <p className="font-semibold text-lg">8(12T)</p>
            </div>
            <div className="bg-sky-300 text-center py-10">
              <p className="font-semibold text-lg">9(16T)</p>
            </div>
            <div className="bg-sky-300 text-center py-10">
              <p className="font-semibold text-lg">10(21T)</p>
            </div>
            <div className="bg-sky-300 text-center py-10">
              <p className="font-semibold text-lg">11(23T)</p>
            </div>
            <div className="bg-sky-300 text-center py-10">
              <p className="font-semibold text-lg">THEE</p>
            </div>
          </div>
        </div>

        {/* Third Block */}
        <div>
          <form autoComplete="off" onSubmit={handleSubmit(onSubmit)}>
            <div className="grid grid-cols-4 gap-4 mx-4 my-4">
              <div className="flex items-center">
                <label className="w-28 p-2">Date:</label>
                <DatePicker
                  id="Time"
                  name="Time"
                  placeholderText="Pick a Date"
                  selected={sdate}
                  maxDate={new Date()}
                  showTimeSelect
                  timeFormat="HH:mm"
                  onChange={(date) => setSdate(date)}
                  autoComplete="off"
                  dateFormat="dd/MM/yyyy HH:mm"
                  className="form-input w-64 peer rounded-lg border border-slate-300 bg-transparent p-2"
                />
              </div>
              {[
                { label: "Lane", name: "lane" },
                { label: "Section", name: "section" },
                { label: "License No", name: "licenseNo" },
                { label: "From", name: "from" },
                { label: "To", name: "to" },
                { label: "Class", name: "class" },
                { label: "Weight", name: "weight" },
              ].map(({ label, name }) => (
                <div key={name} className="flex items-center">
                  <label className="w-28 p-2">{label}:</label>
                  <div className="flex flex-col">
                    <input
                      type="text"
                      name={name}
                      placeholder=""
                      className="w-64 input input-primary input-md"
                      {...register(name, { required: true })}
                    />
                    <ErrorMessage field={errors[name]} />
                  </div>
                </div>
              ))}

              <div className="flex mx-28">
                <button
                  type="submit"
                  disabled={!(isDirty && isValid)}
                  className="py-3 h-12 w-24 btn btn-primary"
                >
                  Save
                </button>
              </div>
            </div>
          </form>
        </div>
      </div>
    </div>
  );
};

export default DataEntry;



