import { createSlice, PayloadAction } from "@reduxjs/toolkit";

type Billing = {
  id: string;
  name: string;
  country?: string;
  zip?: string;
  city?: string;
  address?: string;
};

type User = {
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
  gender?: string;
};

type UserState = {
  user: User | null;
  accessToken: string | null;
};

const initialState: UserState = {
  user: null,
  accessToken: null,
};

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
