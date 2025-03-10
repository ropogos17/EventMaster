import { configureStore } from "@reduxjs/toolkit";
import userReducer from "./user/slice";
import eventsReducer from "./events/slice";

const store = configureStore({
  reducer: {
    user: userReducer, // minden adata a bejelentkezett felhasználónak
    //organizers: organizersReducer, // értékelésekkel együtt
    events: eventsReducer, // csak saját
  },
});

export type RootState = ReturnType<typeof store.getState>;
export type AppDispatch = typeof store.dispatch;

export default store;
