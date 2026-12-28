import { redirect } from "next/navigation";
import { ROUTES } from "@/constants/auth.constants";

export default function HomePage() {
  redirect(ROUTES.LOGIN);
}
