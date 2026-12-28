"use client";

import { useCallback, useEffect, useState } from "react";
import { useRouter } from "next/navigation";
import { ROUTES } from "@/constants/auth.constants";
import { authService } from "@/services/auth.service";
import type { UserProfile } from "@/types/auth.types";

export function useAuth() {
  const router = useRouter();
  const [user, setUser] = useState<UserProfile | null>(null);
  const [isLoading, setIsLoading] = useState(true);

  const loadCurrentUser = useCallback(async () => {
    setIsLoading(true);
    try {
      const profile = await authService.getCurrentUser();
      setUser(profile);
    } catch {
      setUser(null);
      router.replace(ROUTES.LOGIN);
    } finally {
      setIsLoading(false);
    }
  }, [router]);

  useEffect(() => {
    void loadCurrentUser();
  }, [loadCurrentUser]);

  async function handleLogout() {
    await authService.logout();
    setUser(null);
    router.replace(ROUTES.LOGIN);
  }

  return {
    user,
    isLoading,
    handleLogout,
    refreshUser: loadCurrentUser,
  };
}
