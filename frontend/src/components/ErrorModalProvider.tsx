"use client";

import { createContext, useCallback, useContext, useState, type ReactNode } from "react";

interface ErrorModalContextValue {
  showError: (message: string) => void;
}

const ErrorModalContext = createContext<ErrorModalContextValue | null>(null);

export function ErrorModalProvider({ children }: { children: ReactNode }) {
  const [message, setMessage] = useState<string | null>(null);
  const dismiss = useCallback(() => setMessage(null), []);

  return (
    <ErrorModalContext.Provider value={{ showError: setMessage }}>
      {children}
      {message && (
        <div className="modal-overlay" onClick={dismiss}>
          <div className="modal" onClick={(event) => event.stopPropagation()}>
            <p>{message}</p>
            <button onClick={dismiss}>OK</button>
          </div>
        </div>
      )}
    </ErrorModalContext.Provider>
  );
}

export function useErrorModal(): ErrorModalContextValue {
  const context = useContext(ErrorModalContext);
  if (!context) throw new Error("useErrorModal must be used within an ErrorModalProvider");
  return context;
}
