import { createWithEqualityFn } from "zustand/traditional";
import { persist, createJSONStorage } from "zustand/middleware";
import _ from "lodash";
import { persistant_store_name } from "../constants";

const useGateStore = createWithEqualityFn(
  persist(
    (set, get) => ({
      gate: null,
      setGate: (gate) => {
        console.log("gate", gate);
        let tempGate = null;
        if (gate) {
          tempGate = _.cloneDeep(gate);
        }
        set({ gate: tempGate });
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

export default useGateStore;