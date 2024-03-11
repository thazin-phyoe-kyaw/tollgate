import { create } from "zustand";
import { persist, createJSONStorage } from "zustand/middleware";

const useCssVarsStore = create(
  persist(
    (set, get) => ({
      css_vars: {},
      setCssVars: (css_vars) => set({ css_vars }),
    }),
    {
      name: "iv.saysaing",
      //storage: createJSONStorage(() => localStorage),
      onRehydrateStorage: () => (state, error) => {
        console.log("onRehydrateStorage", state);
      },
    }
  )
);

export default useCssVarsStore;
