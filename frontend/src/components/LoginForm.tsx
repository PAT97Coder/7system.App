"use client";

import { useEffect, useState } from "react";
import { useRouter } from "next/navigation";
import { Eye, EyeOff, User } from "lucide-react";
import { AUTH_STORAGE_KEYS, ROUTES } from "@/constants/auth.constants";
import { useLocale } from "@/hooks/useLocale";
import { authService } from "@/services/auth.service";
import { normalizeUserId } from "@/utils/username.util";
import { LanguageSwitcher } from "./LanguageSwitcher";

export function LoginForm() {
  const router = useRouter();
  const { locale, setLocale, labels } = useLocale();
  const [userId, setUserId] = useState("");
  const [password, setPassword] = useState("");
  const [isPasswordVisible, setIsPasswordVisible] = useState(false);
  const [isRemembered, setIsRemembered] = useState(false);
  const [isSubmitting, setIsSubmitting] = useState(false);
  const [errorMessage, setErrorMessage] = useState("");

  useEffect(() => {
    try {
      const savedUserId = localStorage.getItem(AUTH_STORAGE_KEYS.REMEMBERED_USER_ID);
      if (savedUserId) {
        setUserId(savedUserId);
        setIsRemembered(true);
      }
    } catch {
      // Ignore storage access errors
    }
  }, []);

  useEffect(() => {
    if (!errorMessage) return;
    const timer = window.setTimeout(() => {
      setErrorMessage("");
    }, 4000);
    return () => window.clearTimeout(timer);
  }, [errorMessage]);

  async function handleSubmit(event: React.FormEvent<HTMLFormElement>) {
    event.preventDefault();
    const trimmedId = userId.trim();
    if (!trimmedId || !password) {
      setErrorMessage(labels.loginErrorEmpty);
      return;
    }

    setErrorMessage("");
    setIsSubmitting(true);

    try {
      await authService.login({ id: trimmedId, password });

      try {
        if (isRemembered) {
          localStorage.setItem(AUTH_STORAGE_KEYS.REMEMBERED_USER_ID, trimmedId);
        } else {
          localStorage.removeItem(AUTH_STORAGE_KEYS.REMEMBERED_USER_ID);
        }
      } catch {
        // Ignore storage access errors
      }

      router.replace(ROUTES.PROFILE);
    } catch (error) {
      const message = error instanceof Error ? error.message : labels.loginErrorFailed;
      setErrorMessage(message || labels.loginErrorFailed);
    } finally {
      setIsSubmitting(false);
    }
  }

  return (
    <div className="flex w-full max-w-sm flex-col justify-center">
      <div className="mb-6 flex flex-col items-center text-center">
        {/* eslint-disable-next-line @next/next/no-img-element */}
        <img src="/icons/logo.svg" alt="FHS 7System" className="h-28 w-28 object-contain" />
        <h1 className="mt-3 text-2xl font-extrabold tracking-wide text-[#379aa0]">{labels.loginTitle}</h1>
      </div>

      <form onSubmit={handleSubmit} className="flex flex-col gap-4">
        <div className="relative">
          <input
            id="userId"
            name="userId"
            value={userId}
            onChange={(event) => setUserId(normalizeUserId(event.target.value))}
            placeholder={labels.userIdPlaceholder}
            autoComplete="username"
            className="w-full rounded-full border border-[#379aa0]/50 bg-white px-5 py-3 pr-11 text-sm text-slate-800 placeholder:text-slate-400 focus:border-[#379aa0] focus:outline-none focus:ring-2 focus:ring-[#379aa0]/20"
          />
          <User size={18} className="pointer-events-none absolute right-4 top-1/2 -translate-y-1/2 text-[#379aa0]" aria-hidden="true" />
        </div>

        <div className="relative">
          <input
            id="password"
            name="password"
            type={isPasswordVisible ? "text" : "password"}
            value={password}
            onChange={(event) => setPassword(event.target.value)}
            placeholder={labels.passwordPlaceholder}
            autoComplete="current-password"
            className="w-full rounded-full border border-[#379aa0]/50 bg-white px-5 py-3 pr-11 text-sm text-slate-800 placeholder:text-slate-400 focus:border-[#379aa0] focus:outline-none focus:ring-2 focus:ring-[#379aa0]/20"
          />
          <button
            type="button"
            onClick={() => setIsPasswordVisible((prev) => !prev)}
            aria-label={isPasswordVisible ? "Hide password" : "Show password"}
            className="absolute right-4 top-1/2 -translate-y-1/2 text-[#379aa0] hover:text-[#2b7e83]"
          >
            {isPasswordVisible ? <EyeOff size={18} aria-hidden="true" /> : <Eye size={18} aria-hidden="true" />}
          </button>
        </div>

        <div className="flex items-center justify-between px-1">
          <label className="inline-flex cursor-pointer items-center gap-2 text-sm text-[#379aa0]">
            <input
              type="checkbox"
              checked={isRemembered}
              onChange={(event) => setIsRemembered(event.target.checked)}
              className="h-4 w-4 rounded-full border-[#379aa0]/50 accent-[#379aa0]"
            />
            <span>{labels.rememberMe}</span>
          </label>
        </div>

        <div className="my-1">
          <LanguageSwitcher locale={locale} onChange={setLocale} />
        </div>

        {errorMessage ? (
          <p className="rounded-xl bg-red-50 px-4 py-2.5 text-center text-xs font-medium text-red-600" role="alert">
            {errorMessage}
          </p>
        ) : null}

        <button
          type="submit"
          disabled={isSubmitting}
          className="mt-1 w-full rounded-full bg-[#379aa0] py-3 text-sm font-semibold text-white shadow-md shadow-[#379aa0]/25 transition-all hover:bg-[#2b7e83] active:scale-[0.98] disabled:cursor-not-allowed disabled:opacity-60"
        >
          {isSubmitting ? labels.loggingIn : labels.loginSubmit}
        </button>
      </form>

      <p className="mt-6 text-center text-xs text-slate-500">Version 1.0.0</p>
    </div>
  );
}
