import { createAsyncThunk, createSlice, PayloadAction } from "@reduxjs/toolkit";
import { axiosInstance } from "../../src/utils/axiosInstance.ts";
import { SignedEvent } from "../events/slice.ts";

type Billing = {
  id: string;
  name: string;
  country?: string;
  zip?: string;
  city?: string;
  address?: string;
};

export type User = {
  address?: string;
  billing?: Billing;
  birthDate?: Date;
  email: string;
  hasAvatar: boolean;
  id: string;
  isAuthenticated: boolean;
  lastPasswordChange: Date;
  phoneNumber: string;
  userName: string;
  role: string;
  gender?: number;
  organizerId?: number;
  twoFA: {
    id: number;
    authenticator: boolean;
    mobileApp: boolean;
    smsAuth: boolean;
    userId: string;
  };
};

export type DetailedUserDataType = {
  data: {
    userName?: string;
    description?: string;
    email?: string;
    phoneNumber?: string;
    eventTypes?: {
      id: number;
      name: string;
    }[];
    location?: string;
    birthDate?: Date;
    gender?: number;
  };
  roles?: string[];
  security: {
    lastPasswordChange?: Date;
    twoFactorEnabled?: boolean;
    twoFa?: {
      mobileApp?: boolean;
      smsAuth?: boolean;
      authenticator?: boolean;
    };
  };
  billing?: Billing;
  coupons?: {
    id: number;
    name?: string;
    value?: number;
  }[];
  otherInfos?: {
    registrated: Date;
    allSpends?: number;
    allEvents?: string;
    eventTypes?: {
      id: number;
      name?: string;
    }[];
    reviewsCount?: number;
    messagesCount?: number;
    chatsCount?: number;
    favouriteService?: string;
    mostExpensiveEvent?: SignedEvent;
  };
};

type Chat = {
  id: number;
  hasSeenLastMessage: boolean;
  isSupport: boolean;
  lastMessage: {
    id: number;
    createdAt: Date;
    messageText: string;
    seenAt?: Date;
    senderId: string;
    sender: User;
  };
  partner: User;
};

export type Dictionary = {
  id: number;
  key: string;
  value: string;
};

type UserState = {
  user: User | null;
  detailedUserData: DetailedUserDataType | null;
  chats: Chat[] | null;
  isLoading: boolean;
  lang: string;
  dictionary: Dictionary[] | null;
};

const initialState: UserState = {
  user: null,
  detailedUserData: null,
  chats: null,
  isLoading: false,
  lang: "hu",
  dictionary: null,
};

// Fetches user chats and updates state, handling errors.
export const fetchChats = createAsyncThunk(
  "user/fetchChats",
  async (_, { dispatch }) => {
    try {
      const res = await axiosInstance.get("/api/chat");
      dispatch(setChats(res?.data?.chats));
    } catch (e) {
      console.error(e);
    }
  },
);

// Fetches user profile, updates state with user data and role, handles errors.
export const fetchUserProfile = createAsyncThunk(
  "user/fetchUserProfile",
  async (_, { dispatch }) => {
    try {
      const res = await axiosInstance.get("/api/user/profile");

      dispatch(setUser({ ...res?.data?.user, role: res?.data.roles[0] }));
      return { status: res.status, data: res.data };
    } catch (e) {
      console.error(e);
    }
  },
);

// Fetches and updates detailed user data based on role, handling errors.
export const fetchDetailedUserData = createAsyncThunk(
  "user/fetchDetailedUserData",
  async ({ role }: { role: string }, { dispatch }) => {
    try {
      let res = null;
      if (role === "Client") {
        res = await axiosInstance.get("/api/client/profile");
        dispatch(setDetailedUserData(res?.data?.client));
      } else if (role === "Organizer") {
        res = await axiosInstance.get("/api/organizer/profile");
        dispatch(setDetailedUserData(res?.data?.organizer));
      } else {
        return "Invalid role";
      }
    } catch (e) {
      console.error(e);
    }
  },
);

export const userSlice = createSlice({
  name: "user",
  initialState,
  reducers: {
    setUser: (state, action: PayloadAction<User | null>) => {
      state.user = action.payload;
    },
    setDetailedUserData: (
      state,
      action: PayloadAction<DetailedUserDataType>,
    ) => {
      state.detailedUserData = action.payload;
    },
    setChats: (state, action: PayloadAction<Chat[] | null>) => {
      state.chats = action.payload;
    },
    setIsLoading: (state, action: PayloadAction<boolean>) => {
      state.isLoading = action.payload;
    },
    setLang: (state, action: PayloadAction<string>) => {
      localStorage.setItem("lang", action.payload);
      state.lang = action.payload;
    },
    setDictionary: (state, action: PayloadAction<Dictionary[] | null>) => {
      state.dictionary = action.payload;
    },
  },
  extraReducers: (builder) => {
    builder.addCase("LOGOUT", (state) => {
      state.user = null;
      state.detailedUserData = null;
      state.chats = null;
      state.isLoading = false;
    });
  },
});

export const {
  setUser,
  setDetailedUserData,
  setChats,
  setIsLoading,
  setLang,
  setDictionary,
} = userSlice.actions;
export default userSlice.reducer;
