/* eslint-disable no-unused-vars */
/* eslint-disable react-refresh/only-export-components */
import React, { useState, useEffect, useRef } from "react";
import { useNavigate, useParams } from "react-router-dom";
import withUser from "../../hocs/with_user";
import paths from "../../routes/paths";
import UserEditor from "./user_editor";
import { cloneDeep } from "lodash";
import { useAuth } from "../../auth/auth_provider";
import { createUser, getUserById, updateUser } from "../../couchdb/user";

const initialData = {
  name: "",
  password: "",
  role: "",
  active: "",
};

const UpsertUserPage = (props) => {
  const { id: userId } = useParams();
  const auth = useAuth();
  const navigate = useNavigate();
  const [user, setUser] = useState(initialData);
  const [userBackup, setUserBackup] = useState(initialData);

  const loadUser = async () => {
    const tempUser = await getUserById(userId);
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
    const user = {
      name: data.name,
      password: data.password,
      role: data.role,
      active: data.active ? data.active : true,
    };

    if (userId) {
      const ret = await updateUser(user);
    } else {
      const ret = await createUser(user);
    }
    navigate(-1);
  };

  const handleBack = () => {
    navigate(-1);
  };

  return (
    <div className="p-2 flex flex-col">
      <div className="px-4 text-2xl font-bold">{userId ? "Edit" : "New"} User</div>
      <UserEditor isCreateForm={userId ? false : true} initialData={user} formSchema={{}} handleSave={handleSave} handleBack={handleBack} />
    </div>
  );
};

export default withUser(UpsertUserPage);
