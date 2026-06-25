"use client";

import { useCallback, useEffect, useState } from "react";
import Link from "next/link";
import { api, type BookSummary } from "@/lib/api";
import { useApiCall } from "@/lib/useApiCall";

export default function TopListPage() {
  const [books, setBooks] = useState<BookSummary[]>([]);
  const callApi = useApiCall();

  const load = useCallback(async () => {
    const result = await callApi(() => api.get<BookSummary[]>("/books/toplist"));
    if (result) setBooks(result);
  }, [callApi]);

  useEffect(() => {
    // eslint-disable-next-line react-hooks/set-state-in-effect -- initial data fetch on mount
    void load();
  }, [load]);

  return (
    <main>
      <h1>Mest lånade böcker</h1>
      <ol className="book-list">
        {books.map((book) => (
          <li key={book.id}>
            <Link href={`/books/${book.id}`}>{book.title}</Link> av {book.author}
          </li>
        ))}
      </ol>
    </main>
  );
}
