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
  organizerId?: number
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
  partner: User
};

type UserState = {
  user: User | null;
  detailedUserData: DetailedUserDataType | null;
  accessToken: string | null;
  chats: Chat[] | null;
};

const initialState: UserState = {
  user: null,
  detailedUserData: null,
  accessToken: null,
  chats: null,
};

export const fetchChats = createAsyncThunk(
  "user/fetchChats",
  async (accessToken: string, { dispatch }) => {
    try {
      const res = await axiosInstance.get("/api/chat", {
        headers: {
          Authorization: `Bearer ${accessToken}`,
        },
      });
      dispatch(setChats(res?.data?.chats));
    } catch (e) {
      console.error(e);
    }
  },
);

export const fetchUserProfile = createAsyncThunk(
  "user/fetchUserProfile",
  async (accessToken: string, { dispatch }) => {
    try {
      const res = await axiosInstance.get("/api/user/profile", {
        headers: {
          Authorization: `Bearer ${accessToken}`,
        },
      });

      dispatch(setUser({ ...res?.data?.user, role: res?.data.roles[0] }));
      return { status: res.status, data: res.data };
    } catch (e) {
      console.error(e);
    }
  },
);

export const fetchDetailedUserData = createAsyncThunk(
  "user/fetchDetailedUserData",
  async (
    { accessToken, role }: { accessToken: string; role: string },
    { dispatch },
  ) => {
    try {
      let res = null;
      if (role === "Client") {
        res = await axiosInstance.get("/api/client/profile", {
          headers: {
            Authorization: `Bearer ${accessToken}`,
          },
        });
        dispatch(setDetailedUserData(res?.data?.client));
      } else if (role === "Organizer") {
        res = await axiosInstance.get("/api/organizer/profile", {
          headers: {
            Authorization: `Bearer ${accessToken}`,
          },
        });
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
    login: (state, action: PayloadAction<string>) => {
      state.accessToken = action.payload;
    },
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
  },
  extraReducers: (builder) => {
    builder.addCase("LOGOUT", () => initialState);
  },
});

export const { login, setUser, setDetailedUserData, setChats } =
  userSlice.actions;
export default userSlice.reducer;
