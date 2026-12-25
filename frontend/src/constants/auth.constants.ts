export const ROUTES = {
  HOME: "/",
  LOGIN: "/login",
  PROFILE: "/profile",
} as const;

export const AUTH_STORAGE_KEYS = {
  REMEMBERED_USER_ID: "fhs_remember_user_id",
  LOCALE: "fhs_locale",
} as const;

export const API_ENDPOINTS = {
  LOGIN: "/api/auth/login",
  LOGOUT: "/api/auth/logout",
  ME: "/api/auth/me",
} as const;
