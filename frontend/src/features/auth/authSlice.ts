import { createSlice, PayloadAction } from '@reduxjs/toolkit';

type AuthState = { token: string | null; tenantId: string | null; darkMode: boolean };
const initialState: AuthState = { token: null, tenantId: null, darkMode: true };

const authSlice = createSlice({
  name: 'auth',
  initialState,
  reducers: {
    setAuth(state, action: PayloadAction<{ token: string; tenantId: string }>) {
      state.token = action.payload.token;
      state.tenantId = action.payload.tenantId;
    },
    toggleTheme(state) {
      state.darkMode = !state.darkMode;
    }
  }
});

export const { setAuth, toggleTheme } = authSlice.actions;
export default authSlice.reducer;
