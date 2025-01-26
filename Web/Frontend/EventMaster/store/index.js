import { configureStore } from "@reduxjs/toolkit";
import usersReducer from "./user/slice";

const store = configureStore({
  reducer: {
    user: usersReducer,
  },
});
