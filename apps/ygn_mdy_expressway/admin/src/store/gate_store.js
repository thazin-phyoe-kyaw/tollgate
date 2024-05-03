import { createWithEqualityFn } from "zustand/traditional";
import { create } from "zustand";
import { persist, createJSONStorage, devtools } from "zustand/middleware";
import _ from "lodash";
import { persistant_store_name } from "../constants";
import { produce } from "immer";

const useGateStore = create(
  persist(
    (set, get) => ({
      gate: null,
      setGate: (gate) => {
        console.log("setGate", gate);
        set(
          produce((state) => {
            state.gate = gate ? _.cloneDeep(gate) : null;
          })
        );
      },
    }),
    {
      name: persistant_store_name + ".gate",
      //storage: createJSONStorage(() => localStorage),
      //whitelist: ["user"],
      onRehydrateStorage: () => (state, error) => {
        if (error) {
          console.error("Rehydration-GateStore error:", error);
        }
        console.log("onRehydrateStorage-GateStore", state);
      },
    }
  )
);

export default useGateStore;
