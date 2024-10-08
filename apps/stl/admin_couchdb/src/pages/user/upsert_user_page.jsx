/* eslint-disable no-unused-vars */
/* eslint-disable react-refresh/only-export-components */
import React, { useState, useEffect, useRef } from "react";
import { useNavigate, useParams } from "react-router-dom";
import withUser from "../../hocs/with_user";
import paths from "../../routes/paths";
import UserEditor from "./user_editor";
import { cloneDeep } from "lodash";
import { useAuth } from "../../auth/auth_provider";
import { CreateUser, GetUserById, UpdateUser } from "../../data";
import LoadingIndicator from "../../components/loading_indicator";
import cuid from "cuid";

const initialData = {
  name: "",
  // password: "",
  // role: "",
  status: [],
  tollGateName:[]
};

const UpsertUserPage = (props) => {
  const { id: userId } = useParams();
  const auth = useAuth();
  const navigate = useNavigate();
  const [processing, setProcessing] = useState(false);
  const [user, setUser] = useState(initialData);
  const [userBackup, setUserBackup] = useState(initialData);

  const loadUser = async () => {
    const tempUser = await GetUserById(userId);
    console.log(tempUser);
    if (tempUser) {
      console.log(tempUser);
      setUser(tempUser);
      setUserBackup(cloneDeep(tempUser));
    }
  };

  useEffect(() => {
    if (userId) {
      const loadUserTemp = async () => loadUser();
      loadUserTemp();
    }
  }, []);

  const handleSave = async (data) => {
    console.log(data.status)
    console.log(data.status[0])
  console.log(Boolean(data.status),"SAVEDATA")
    setProcessing(true);
    const user = {
      Id:cuid(),
      _id:`org.couchdb.user:${data.name}`,
      name: data.name,
      type:"user",
      
      // password: data.password,
      roles: ["portal"],
      status:data?.status,
      tollGateName:data?.tollGateName?.join(',')
    };

    if (userId) {
      const ret = await UpdateUser(user);
    } else {
      const ret = await CreateUser(user);
    }
    // navigate(-1);
    navigate(paths.mobile_user);
  };

  const handleBack = () => {
    // navigate(-1);
    navigate(paths.mobile_user);
  };

  return (
    <div className="p-2 flex flex-col">
      <div className="px-4 text-2xl font-bold">{userId ? "Edit" : "New"} User</div>
      <UserEditor isCreateForm={userId ? false : true} initialData={user} formSchema={{}} handleSave={handleSave} handleBack={handleBack} />
      <LoadingIndicator loading={processing} color="#4f46e5" />
    </div>
  );
};

export default withUser(UpsertUserPage);
