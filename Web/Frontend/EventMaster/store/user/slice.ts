import { createAsyncThunk, createSlice, PayloadAction } from "@reduxjs/toolkit";
import { axiosInstance } from "../../src/utils/axiosInstance.ts";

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
};

type UserState = {
  user: User | null;
  accessToken: string | null;
};

const initialState: UserState = {
  user: null,
  accessToken: null,
};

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

export const userSlice = createSlice({
  name: "user",
  initialState,
  reducers: {
    login: (state, action: PayloadAction<string>) => {
      state.accessToken = action.payload;
    },
    setUser: (state, action: PayloadAction<User>) => {
      state.user = action.payload;
    },
    logout: (state) => {
      state.user = null;
      state.accessToken = null;
    },
  },
});

export const { login, setUser, logout } = userSlice.actions;
export default userSlice.reducer;
