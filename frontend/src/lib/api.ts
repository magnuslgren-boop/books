import { getStoredEmail } from "@/lib/session";

const API_BASE_URL = process.env.NEXT_PUBLIC_API_BASE_URL ?? "http://localhost:5080";

export class ApiError extends Error {
  constructor(message: string, public readonly status: number) {
    super(message);
  }
}

export interface BookSummary {
  id: string;
  isbn: string;
  title: string;
  author: string;
  description: string;
  genre: string;
  availableCount: number;
  borrowedCount: number;
  estimatedReadDays: number | null;
}

export interface Loan {
  bookId: string;
  bookTitle: string;
  author: string;
  stockItemId: string;
  startDate: string;
  expireDate: string;
  returnDate: string | null;
}

async function request<T>(path: string, init?: RequestInit): Promise<T> {
  const headers = new Headers(init?.headers);
  const email = getStoredEmail();
  if (email) headers.set("UserName", email);

  const response = await fetch(`${API_BASE_URL}${path}`, { ...init, headers });

  if (!response.ok) {
    const body: { message?: string } | null = await response.json().catch(() => null);
    throw new ApiError(body?.message ?? response.statusText, response.status);
  }

  return response.status === 204 ? (undefined as T) : ((await response.json()) as T);
}

export const api = {
  get: <T>(path: string) => request<T>(path),
  post: <T>(path: string) => request<T>(path, { method: "POST" }),
};
