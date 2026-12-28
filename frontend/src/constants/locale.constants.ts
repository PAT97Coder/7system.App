import type { SupportedLocale } from "@/types/auth.types";

interface LocaleDictionary {
  loginTitle: string;
  userIdPlaceholder: string;
  passwordPlaceholder: string;
  rememberMe: string;
  loginSubmit: string;
  loggingIn: string;
  loginErrorEmpty: string;
  loginErrorFailed: string;
  profileTitle: string;
  profileSubtitle: string;
  logout: string;
  changeLanguage: string;
  loadingProfile: string;
  departmentLabel: string;
}

export const LOCALE_DICTIONARIES: Record<SupportedLocale, LocaleDictionary> = {
  "vi-VN": {
    loginTitle: "FHS 7SYSTEM",
    userIdPlaceholder: "Mã nhân viên",
    passwordPlaceholder: "Mật khẩu",
    rememberMe: "Ghi nhớ đăng nhập",
    loginSubmit: "Đăng nhập",
    loggingIn: "Đang đăng nhập...",
    loginErrorEmpty: "Vui lòng nhập mã nhân viên và mật khẩu.",
    loginErrorFailed: "Sai tài khoản hoặc mật khẩu.",
    profileTitle: "Hồ sơ cá nhân",
    profileSubtitle: "Hệ thống quản lý FHS 7System",
    logout: "Đăng xuất",
    changeLanguage: "Ngôn ngữ",
    loadingProfile: "Đang tải thông tin tài khoản...",
    departmentLabel: "Bộ phận",
  },
  "en-US": {
    loginTitle: "FHS 7SYSTEM",
    userIdPlaceholder: "Employee ID",
    passwordPlaceholder: "Password",
    rememberMe: "Remember me",
    loginSubmit: "Sign in",
    loggingIn: "Signing in...",
    loginErrorEmpty: "Please enter employee ID and password.",
    loginErrorFailed: "Invalid employee ID or password.",
    profileTitle: "Profile",
    profileSubtitle: "FHS 7System Management",
    logout: "Sign out",
    changeLanguage: "Language",
    loadingProfile: "Loading account information...",
    departmentLabel: "Department",
  },
  "zh-TW": {
    loginTitle: "FHS 7SYSTEM",
    userIdPlaceholder: "員工編號",
    passwordPlaceholder: "密碼",
    rememberMe: "記住登入",
    loginSubmit: "登入",
    loggingIn: "登入中...",
    loginErrorEmpty: "請輸入員工編號和密碼。",
    loginErrorFailed: "帳號或密碼錯誤。",
    profileTitle: "個人資料",
    profileSubtitle: "FHS 7System 管理系統",
    logout: "登出",
    changeLanguage: "語言",
    loadingProfile: "正在載入帳號資訊...",
    departmentLabel: "部門",
  },
};
