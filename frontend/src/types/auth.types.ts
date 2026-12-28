export interface ApiResponse<T> {
  status: string;
  message: string;
  data: T | null;
}

export interface LoginRequest {
  id: string;
  password: string;
}

export interface LoginResponse {
  accessToken: string;
  expiresAtUtc: string;
  userId: string;
  displayName: string | null;
}

export interface UserProfile {
  userId: string;
  idDepartment: string | null;
  displayName: string | null;
  displayNameVn: string | null;
}

export type SupportedLocale = "vi-VN" | "en-US" | "zh-TW";
