"use client";

import { useCallback, useEffect, useState } from "react";
import { api, type Loan } from "@/lib/api";
import { useApiCall } from "@/lib/useApiCall";

export default function LoansPage() {
  const [loans, setLoans] = useState<Loan[]>([]);
  const callApi = useApiCall();

  const load = useCallback(async () => {
    const result = await callApi(() => api.get<Loan[]>("/loans"));
    if (result) setLoans(result);
  }, [callApi]);

  useEffect(() => {
    // eslint-disable-next-line react-hooks/set-state-in-effect -- initial data fetch on mount
    void load();
  }, [load]);

  async function handleReturn(stockItemId: string) {
    const result = await callApi(() => api.post<Loan>(`/books/${stockItemId}/return`));
    if (result) void load();
  }

  return (
    <main>
      <h1>Mina lån</h1>
      <ul className="loan-list">
        {loans.map((loan) => (
          <li key={loan.stockItemId}>
            <strong>{loan.bookTitle}</strong> av {loan.author}
            <p>
              Lånad: {new Date(loan.startDate).toLocaleDateString("sv-SE")} · Förfaller:{" "}
              {new Date(loan.expireDate).toLocaleDateString("sv-SE")}
            </p>
            {loan.returnDate ? (
              <p>Återlämnad: {new Date(loan.returnDate).toLocaleDateString("sv-SE")}</p>
            ) : (
              <button onClick={() => handleReturn(loan.stockItemId)}>Lämna tillbaka</button>
            )}
          </li>
        ))}
      </ul>
    </main>
  );
}
