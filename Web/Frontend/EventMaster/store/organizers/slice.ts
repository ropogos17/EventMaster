import { createAsyncThunk, createSlice, PayloadAction } from "@reduxjs/toolkit";
import { axiosInstance } from "../../src/utils/axiosInstance.ts";

// Fetches and updates the list of organizers, handling errors.
export const fetchOrganizers = createAsyncThunk(
  "organizers/fetchOrganizers",
  async (_, { dispatch }) => {
    try {
      const res = await axiosInstance.get("/api/organizers");
      dispatch(
        setOrganizers(
          res.data?.organizers.map((organizer) => organizer?.result),
        ),
      );
    } catch (e) {
      console.warn(e);
    }
  },
);

export type Organizer = {
  id: number;
  rating: number;
  userName: string;
  avatarUrl?: string;
  description?: string;
  allEvents?: number;
  eventTypes?: string[];
  userId: string;
  contact: {
    email: string;
    phoneNumber: string;
    location: string;
  };
  reviews: {
    rating: number;
    ratings: {
      id: number;
      userName: string;
      ratingValue: number;
      comment?: string;
      createdAt: Date;
    }[];
  };
};

type OrganizersState = {
  organizers: Organizer[] | null;
};

const initialState: OrganizersState = {
  organizers: null,
};

export const organizersSlice = createSlice({
  name: "organizers",
  initialState,
  reducers: {
    setOrganizers: (state, action: PayloadAction<Organizer[]>) => {
      state.organizers = action.payload;
    },
  },
  extraReducers: (builder) => {
    builder.addCase("LOGOUT", () => initialState);
  },
});

export const { setOrganizers } = organizersSlice.actions;
export default organizersSlice.reducer;
