import type { Metadata } from "next";
import "./globals.css";

export const metadata: Metadata = {
  title: "FHS 7System",
  description: "FHS 7System Management Application",
};

export default function RootLayout({
  children,
}: Readonly<{
  children: React.ReactNode;
}>) {
  return (
    <html lang="vi">
      <body>{children}</body>
    </html>
  );
}
