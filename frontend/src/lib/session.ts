const STORAGE_KEY = "userEmail";

export function getStoredEmail(): string | null {
  return typeof window === "undefined" ? null : window.localStorage.getItem(STORAGE_KEY);
}

export function setStoredEmail(email: string): void {
  window.localStorage.setItem(STORAGE_KEY, email);
}

export function clearStoredEmail(): void {
  window.localStorage.removeItem(STORAGE_KEY);
}
