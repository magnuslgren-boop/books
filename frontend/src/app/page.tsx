"use client";

import { useEffect } from "react";
import { useRouter } from "next/navigation";
import { getStoredEmail } from "@/lib/session";

export default function Home() {
  const router = useRouter();

  useEffect(() => {
    router.replace(getStoredEmail() ? "/books" : "/login");
  }, [router]);

  return null;
}
