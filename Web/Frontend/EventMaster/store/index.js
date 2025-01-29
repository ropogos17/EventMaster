import { configureStore } from "@reduxjs/toolkit";
import userReducer from "./user/slice";

const store = configureStore({
  reducer: {
    user: userReducer, // minden adata a bejelentkezett felhasználónak
    organizers: organizersReducer, // értékelésekkel együtt
    events: eventsReducer, // csak saját
  },
});
