"use client";

import { useCallback, useEffect, useState } from "react";
import { useParams, useRouter } from "next/navigation";
import Link from "next/link";
import { api, type BookSummary, type Loan } from "@/lib/api";
import { useApiCall } from "@/lib/useApiCall";

export default function BookDetailsPage() {
  const { id } = useParams<{ id: string }>();
  const router = useRouter();
  const callApi = useApiCall();
  const [book, setBook] = useState<BookSummary | null>(null);
  const [related, setRelated] = useState<BookSummary[]>([]);
  const [borrowing, setBorrowing] = useState(false);

  const load = useCallback(async () => {
    const details = await callApi(() => api.get<BookSummary>(`/books/${id}/details`));
    if (details) setBook(details);

    const relatedBooks = await callApi(() => api.get<BookSummary[]>(`/books/${id}/related`));
    if (relatedBooks) setRelated(relatedBooks);
  }, [id, callApi]);

  useEffect(() => {
    // eslint-disable-next-line react-hooks/set-state-in-effect -- initial data fetch on mount
    void load();
  }, [load]);

  async function handleBorrow() {
    setBorrowing(true);
    const loan = await callApi(() => api.post<Loan>(`/books/${id}/borrow`));
    setBorrowing(false);
    if (loan) router.push("/loans");
  }

  if (!book) return <main>Laddar...</main>;

  return (
    <main>
      <h1>{book.title}</h1>
      <p>
        {book.author} · {book.genre}
      </p>
      <p>{book.description}</p>
      <p>
        {book.availableCount} lediga / {book.borrowedCount} utlånade
      </p>
      {book.estimatedReadDays != null && (
        <p>Andra har i snitt läst boken på {Math.round(book.estimatedReadDays)} dagar</p>
      )}
      <button onClick={handleBorrow} disabled={borrowing || book.availableCount === 0}>
        Låna
      </button>

      {related.length > 0 && (
        <section>
          <h2>Andra som lånade den här boken lånade också</h2>
          <ul className="book-list">
            {related.map((relatedBook) => (
              <li key={relatedBook.id}>
                <Link href={`/books/${relatedBook.id}`}>{relatedBook.title}</Link>
              </li>
            ))}
          </ul>
        </section>
      )}
    </main>
  );
}
