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

export const fetchLocations = createAsyncThunk(
  "events/locations",
  async (accessToken: string, { dispatch }) => {
    try {
      const res = await axiosInstance.get("/api/user/locations", {
        headers: {
          Authorization: `Bearer ${accessToken}`,
        },
      });
      if (res?.status === 200) {
        dispatch(setLocations(res.data?.locations));
      }
    } catch (e) {
      console.warn(e);
    }
  },
);

export const fetchEvents = createAsyncThunk(
  "events/fetchEvents",
  async (
    { accessToken, role }: { accessToken: string; role: string },
    { dispatch },
  ) => {
    try {
      let res;

      if (role === "Client") {
        res = await axiosInstance.get("/api/client/events", {
          headers: {
            Authorization: `Bearer ${accessToken}`,
          },
        });
        dispatch(setEvents(res.data));
      } else {
        res = await axiosInstance.get("/api/organizer/events", {
          headers: {
            Authorization: `Bearer ${accessToken}`,
          },
        });
        dispatch(setEvents(res.data.events));
      }
    } catch (e) {
      console.warn(e);
    }
  },
);

export type Location = {
  id: number;
  name: string;
  address: string;
  capacity: number;
};

type EventService = {
  id: number;
  name: string;
  isCoupon: boolean;
  price?: number;
  isGift?: boolean;
  eventState?: {
    id: number;
    name: number;
  };
};

type BaseEvent = {
  id: number;
  name: string;
  date?: Date;
  description: string;
  location?: string;
  eventServices?: EventService[];
  services?: EventService[];
};

export type PendingEvent = BaseEvent & {
  clientName?: string;
  eventType?: string;
  topData?: {
    name: string;
  };
  placeAndDate: {
    date: string;
    preferredCity?: string;
    preferredCapacity?: number;
  };
};

export type SignedEvent = BaseEvent & {
  location: Location;
  isPaid: boolean;
  eventType: string;
  payDate?: string;
  requestedCancel: boolean;
  requestedCancelAt?: Date;
  hadUploadedInvoiceUrlAction?: string;
  hasReviewed?: boolean;
  allPrice?: number;
  topData?: {
    name: string;
    date: Date;
    allPrice: number;
    isPaid: boolean;
    organizer?: {
      id: number;
      userName: string;
    };
  };
  client: {
    id: string;
    userName: string;
  };
  otherInformation: {
    createdAt: string;
    payDate?: string;
    organizerPhoneNumber?: string;
  };
};

type Events = {
  pendingEvents: PendingEvent[];
  signedEvents: SignedEvent[];
};

type EventsState = {
  eventTypes: string[] | null;
  events: Events | null;
  locations: Location[] | null;
};

const initialState: EventsState = {
  eventTypes: null,
  events: null,
  locations: null,
};

export const eventsSlice = createSlice({
  name: "events",
  initialState,
  reducers: {
    setEventTypes: (state, action: PayloadAction<string[]>) => {
      state.eventTypes = action.payload;
    },
    setEvents: (state, action: PayloadAction<Events>) => {
      state.events = action.payload;
    },
    setLocations: (state, action: PayloadAction<Location[]>) => {
      state.locations = action.payload;
    },
  },
  extraReducers: (builder) => {
    builder.addCase("LOGOUT", () => initialState);
  },
});

export const { setEventTypes, setEvents, setLocations } = eventsSlice.actions;
export default eventsSlice.reducer;
