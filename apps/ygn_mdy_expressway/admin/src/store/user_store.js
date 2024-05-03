import { createWithEqualityFn } from "zustand/traditional";
import { persist, createJSONStorage } from "zustand/middleware";
import _ from "lodash";
import { persistant_store_name } from "../constants";
import { produce } from "immer";

const useUserStore = createWithEqualityFn(
  persist(
    (set, get) => ({
      user: null,
      setUser: (user) => {
        console.log("user", user);
        let tempUser = null;
        if (user) {
          tempUser = _.cloneDeep(user);
        }
        set(
          produce((state) => {
            state.user = tempUser;
          })
        );
      },
    }),
    {
      name: persistant_store_name,
      //storage: createJSONStorage(() => localStorage),
      //whitelist: ["user"],
      onRehydrateStorage: () => (state, error) => {
        console.log("onRehydrateStorage-UserStore", state);
      },
    }
  )
);

export default useUserStore;
