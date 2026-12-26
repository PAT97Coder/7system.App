"use client";

import type { SupportedLocale } from "@/types/auth.types";

interface LanguageSwitcherProps {
  locale: SupportedLocale;
  onChange: (nextLocale: SupportedLocale) => void;
}

export function LanguageSwitcher({ locale, onChange }: LanguageSwitcherProps) {
  return (
    <div className="flex flex-wrap items-center justify-center gap-5">
      <button
        type="button"
        onClick={() => onChange("vi-VN")}
        className={`inline-flex items-center gap-1.5 border-0 bg-transparent p-0 text-sm transition-all ${
          locale === "vi-VN" ? "font-extrabold text-[#379aa0]" : "font-normal text-slate-500 hover:text-slate-800"
        }`}
      >
        <svg width="18" height="12" viewBox="0 0 20 14" className="rounded-[2px] shadow-xs" aria-hidden="true">
          <rect width="20" height="14" fill="#da251d" />
          <polygon points="10,2.5 11.1,6 14.8,6 11.8,8.1 12.9,11.5 10,9.4 7.1,11.5 8.2,8.1 5.2,6 8.9,6" fill="#ffff00" />
        </svg>
        <span className={locale === "vi-VN" ? "font-bold" : "font-normal"}>Tiếng Việt</span>
      </button>

      <button
        type="button"
        onClick={() => onChange("en-US")}
        className={`inline-flex items-center gap-1.5 border-0 bg-transparent p-0 text-sm transition-all ${
          locale === "en-US" ? "font-extrabold text-[#379aa0]" : "font-normal text-slate-500 hover:text-slate-800"
        }`}
      >
        <svg width="18" height="12" viewBox="0 0 20 14" className="rounded-[2px] shadow-xs" aria-hidden="true">
          <rect width="20" height="14" fill="#fff" />
          <rect width="20" height="2" y="0" fill="#b22234" />
          <rect width="20" height="2" y="4" fill="#b22234" />
          <rect width="20" height="2" y="8" fill="#b22234" />
          <rect width="20" height="2" y="12" fill="#b22234" />
          <rect width="9" height="8" fill="#3c3b6e" />
        </svg>
        <span className={locale === "en-US" ? "font-bold" : "font-normal"}>English</span>
      </button>

      <button
        type="button"
        onClick={() => onChange("zh-TW")}
        className={`inline-flex items-center gap-1.5 border-0 bg-transparent p-0 text-sm transition-all ${
          locale === "zh-TW" ? "font-extrabold text-[#379aa0]" : "font-normal text-slate-500 hover:text-slate-800"
        }`}
      >
        <svg width="18" height="12" viewBox="0 0 20 14" className="rounded-[2px] shadow-xs" aria-hidden="true">
          <rect width="20" height="14" fill="#fe0000" />
          <rect width="10" height="7" fill="#000095" />
          <circle cx="5" cy="3.5" r="2" fill="#fff" />
        </svg>
        <span className={locale === "zh-TW" ? "font-bold" : "font-normal"}>繁體中文</span>
      </button>
    </div>
  );
}
