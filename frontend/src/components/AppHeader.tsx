"use client";

import { ArrowLeft } from "lucide-react";

interface AppHeaderProps {
  title: string;
  showBack?: boolean;
  onBack?: () => void;
}

export function AppHeader({ title, showBack = false, onBack }: AppHeaderProps) {
  return (
    <header className="relative z-20 flex min-h-[58px] select-none items-center justify-between bg-[var(--background)] px-6">
      {showBack ? (
        <button
          type="button"
          onClick={onBack}
          aria-label="Back"
          className="grid h-9 w-9 place-items-center rounded-full text-[var(--foreground)] hover:bg-[#e8f5f6]"
        >
          <ArrowLeft size={20} aria-hidden="true" />
        </button>
      ) : (
        <span className="h-9 w-9" aria-hidden="true" />
      )}

      <div className="absolute left-1/2 -translate-x-1/2 whitespace-nowrap">
        <span className="truncate text-base font-bold text-[var(--foreground)]">{title}</span>
      </div>

      <span className="h-9 w-9" aria-hidden="true" />
    </header>
  );
}
