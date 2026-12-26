"use client";

import { useEffect, useState } from "react";
import { AUTH_STORAGE_KEYS } from "@/constants/auth.constants";
import { LOCALE_DICTIONARIES } from "@/constants/locale.constants";
import type { SupportedLocale } from "@/types/auth.types";

const DEFAULT_LOCALE: SupportedLocale = "vi-VN";

export function useLocale() {
  const [locale, setLocaleState] = useState<SupportedLocale>(DEFAULT_LOCALE);

  useEffect(() => {
    try {
      const saved = localStorage.getItem(AUTH_STORAGE_KEYS.LOCALE) as SupportedLocale | null;
      if (saved && saved in LOCALE_DICTIONARIES) {
        setLocaleState(saved);
      }
    } catch {
      // Ignore storage access errors
    }
  }, []);

  function setLocale(nextLocale: SupportedLocale) {
    setLocaleState(nextLocale);
    try {
      localStorage.setItem(AUTH_STORAGE_KEYS.LOCALE, nextLocale);
    } catch {
      // Ignore storage access errors
    }
  }

  return {
    locale,
    setLocale,
    labels: LOCALE_DICTIONARIES[locale],
  };
}
