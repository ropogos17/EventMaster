import { createAsyncThunk, createSlice, PayloadAction } from "@reduxjs/toolkit";
import { axiosInstance } from "../../src/utils/axiosInstance.ts";

export const fetchEventTypes = createAsyncThunk(
  "events/fetchEventTypes",
  async (accessToken: string, { dispatch }) => {
    try {
      const res = await axiosInstance.get("/api/user/event-types", {
        headers: {
          Authorization: `Bearer ${accessToken}`,
        },
      });

      dispatch(
        setEventTypes(
          res.data?.eventTypes?.map(
            (eventType: { id: number; name: string }) => eventType.name,
          ),
        ),
      );
    } catch (e) {
      console.warn(e);
    }
  },
);

type EventsState = {
  eventTypes: string[] | null;
};

const initialState: EventsState = {
  eventTypes: null,
};

export const eventsSlice = createSlice({
  name: "events",
  initialState,
  reducers: {
    setEventTypes: (state, action: PayloadAction<string[]>) => {
      state.eventTypes = action.payload;
    },
  },
});

export const { setEventTypes } = eventsSlice.actions;
export default eventsSlice.reducer;
