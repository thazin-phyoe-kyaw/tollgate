/** @type {import('tailwindcss').Config} */
import daisyui from "daisyui";
import themes from "daisyui/src/theming/themes";
import tailwindcssAnimate from "tailwindcss-animate";

export default {
  content: ["./src/**/*.{html,js,jsx}"],
  theme: {
    extend: {
      colors: {
        "primary-muted": "oklch(var(--primary-muted) / <alpha-value>)",
      },
    },
  },
  daisyui: {
    themes: [
      {
        light: {
          ...themes["light"],
          "--primary-muted": "259 94% 71%",
        },
      },
      {
        cupcake: {
          ...themes["cupcake"],
          "--primary-muted": "183 47% 79%",
        },
      },
      {
        dark: {
          ...themes["dark"],
          "--primary-muted": "262 80% 30%",
        },
      },
    ],
  },
  darkMode: ["class", '[data-mode="dark"]'],
  plugins: [daisyui, tailwindcssAnimate],
};
