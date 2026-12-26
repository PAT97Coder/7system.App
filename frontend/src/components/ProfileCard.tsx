"use client";

import { LogOut, Pencil } from "lucide-react";
import { useAuth } from "@/hooks/useAuth";
import { useLocale } from "@/hooks/useLocale";
import { AppHeader } from "./AppHeader";
import { LanguageSwitcher } from "./LanguageSwitcher";

export function ProfileCard() {
  const { user, isLoading, handleLogout } = useAuth();
  const { locale, setLocale, labels } = useLocale();

  const displayName = user?.displayNameVn || user?.displayName || "";
  const employeeCode = user?.userId ? `@${user.userId}` : "";
  const department = user?.idDepartment ?? "";

  return (
    <main className="min-h-dvh bg-[var(--background)]">
      <AppHeader title={labels.profileTitle} />
      <div className="mx-auto w-[min(100%-32px,760px)] px-0 pb-20 pt-2">
        {isLoading ? (
          <div className="flex flex-col items-center pt-16 text-center text-sm text-slate-500">
            {labels.loadingProfile}
          </div>
        ) : (
          <>
            <div className="flex flex-col items-center pt-4 text-center">
              <div className="relative">
                <div className="flex h-24 w-24 items-center justify-center rounded-3xl bg-white p-3 shadow-sm ring-1 ring-slate-200/80">
                  {/* eslint-disable-next-line @next/next/no-img-element */}
                  <img src="/icons/logo.svg" alt="FHS 7System" className="h-full w-full object-contain" />
                </div>
                <span
                  aria-hidden="true"
                  className="absolute -bottom-1 -right-1 flex h-8 w-8 items-center justify-center rounded-full bg-slate-500 text-white shadow"
                >
                  <Pencil size={14} />
                </span>
              </div>

              {displayName ? (
                <h1 className="mt-5 text-lg font-bold text-[#142033]">{displayName}</h1>
              ) : null}
              <p className="mt-1 text-sm font-semibold text-[#379aa0]">{employeeCode}</p>
              {department ? (
                <p className="mt-1 text-sm text-slate-500">
                  {labels.departmentLabel}: {department}
                </p>
              ) : null}

              <button
                type="button"
                onClick={handleLogout}
                className="mt-6 inline-flex items-center gap-2 rounded-full bg-[#1f2328] px-7 py-3 text-sm font-semibold text-white transition-transform active:scale-95"
              >
                <LogOut size={16} aria-hidden="true" />
                <span>{labels.logout}</span>
              </button>

              <div className="mt-10 space-y-1.5 text-xs text-slate-500">
                <p className="m-0">{labels.profileSubtitle}</p>
                <p className="m-0">Version 1.0.0</p>
              </div>
            </div>

            <section className="mt-10 border-t border-slate-200 pt-6">
              <h2 className="flex items-center gap-2 text-base font-bold text-[#142033]">
                <span className="inline-block h-4 w-1 rounded-full bg-[#379aa0]" aria-hidden="true" />
                <span>{labels.changeLanguage}</span>
              </h2>
              <div className="mt-4">
                <LanguageSwitcher locale={locale} onChange={setLocale} />
              </div>
            </section>
          </>
        )}
      </div>
    </main>
  );
}
