"use client";

import { useState, type FormEvent } from "react";
import { useRouter } from "next/navigation";
import { setStoredEmail } from "@/lib/session";

export default function LoginPage() {
  const [email, setEmail] = useState("");
  const router = useRouter();

  function handleSubmit(event: FormEvent) {
    event.preventDefault();
    setStoredEmail(email.trim());
    router.push("/books");
  }

  return (
    <div className="centered">
      <form onSubmit={handleSubmit} className="login-form">
        <h1>Inloggning</h1>
        <label htmlFor="email">E-postadress</label>
        <input
          id="email"
          type="email"
          required
          value={email}
          onChange={(event) => setEmail(event.target.value)}
        />
        <button type="submit">Logga in</button>
      </form>
    </div>
  );
}
