"use client";

import Link from "next/link";
import { usePathname, useRouter } from "next/navigation";
import { clearStoredEmail } from "@/lib/session";

export function Header() {
  const pathname = usePathname();
  const router = useRouter();

  if (pathname === "/login") return null;

  function handleLogout() {
    clearStoredEmail();
    router.push("/login");
  }

  return (
    <header className="app-header">
      <nav>
        <Link href="/books">Böcker</Link>
        <Link href="/loans">Mina lån</Link>
        <Link href="/toplist">Topplista</Link>
        <Link href="/qr">QR-kod</Link>
      </nav>
      <button onClick={handleLogout}>Logga ut</button>
    </header>
  );
}
