import { API_ENDPOINTS } from "@/constants/auth.constants";
import type {
  ApiResponse,
  LoginRequest,
  LoginResponse,
  UserProfile,
} from "@/types/auth.types";

async function requestJson<T>(url: string, init?: RequestInit): Promise<T> {
  const response = await fetch(url, {
    ...init,
    credentials: "include",
    headers: {
      "Content-Type": "application/json",
      ...init?.headers,
    },
  });

  const payload = (await response.json().catch(() => null)) as ApiResponse<T> | null;

  if (!response.ok || !payload || payload.status !== "success" || payload.data === null) {
    throw new Error(payload?.message ?? "Request failed");
  }

  return payload.data;
}

export const authService = {
  login(credentials: LoginRequest): Promise<LoginResponse> {
    return requestJson<LoginResponse>(API_ENDPOINTS.LOGIN, {
      method: "POST",
      body: JSON.stringify(credentials),
    });
  },

  getCurrentUser(): Promise<UserProfile> {
    return requestJson<UserProfile>(API_ENDPOINTS.ME, {
      method: "GET",
    });
  },

  async logout(): Promise<void> {
    await fetch(API_ENDPOINTS.LOGOUT, {
      method: "POST",
      credentials: "include",
    });
  },
};
