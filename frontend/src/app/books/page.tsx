"use client";

import { useCallback, useEffect, useState, type FormEvent } from "react";
import Link from "next/link";
import { api, type BookSummary } from "@/lib/api";
import { useApiCall } from "@/lib/useApiCall";

export default function BooksPage() {
  const [books, setBooks] = useState<BookSummary[]>([]);
  const [query, setQuery] = useState("");
  const callApi = useApiCall();

  const loadList = useCallback(async () => {
    const result = await callApi(() => api.get<BookSummary[]>("/books/list"));
    if (result) setBooks(result);
  }, [callApi]);

  useEffect(() => {
    // eslint-disable-next-line react-hooks/set-state-in-effect -- initial data fetch on mount
    void loadList();
  }, [loadList]);

  async function handleSearch(event: FormEvent) {
    event.preventDefault();
    const trimmed = query.trim();

    if (!trimmed) {
      void loadList();
      return;
    }

    const result = await callApi(() =>
      api.get<BookSummary[]>(`/books/search?queryString=${encodeURIComponent(trimmed)}`),
    );
    if (result) setBooks(result);
  }

  return (
    <main>
      <h1>Bibliotekets böcker</h1>
      <form onSubmit={handleSearch} className="search-form">
        <input
          placeholder="Sök på titel, författare eller ISBN"
          value={query}
          onChange={(event) => setQuery(event.target.value)}
        />
        <button type="submit">Sök</button>
      </form>
      <ul className="book-list">
        {books.map((book) => (
          <li key={book.id}>
            <Link href={`/books/${book.id}`}>
              <strong>{book.title}</strong> av {book.author}
            </Link>
            <p>
              {book.genre} · {book.availableCount} lediga / {book.borrowedCount} utlånade
            </p>
            {book.estimatedReadDays != null && (
              <p>Andra har i snitt läst boken på {Math.round(book.estimatedReadDays)} dagar</p>
            )}
          </li>
        ))}
      </ul>
    </main>
  );
}
