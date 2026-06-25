"use client";

import { useCallback } from "react";
import { ApiError } from "@/lib/api";
import { useErrorModal } from "@/components/ErrorModalProvider";

export function useApiCall() {
  const { showError } = useErrorModal();

  return useCallback(
    async function callApi<T>(fn: () => Promise<T>): Promise<T | undefined> {
      try {
        return await fn();
      } catch (error) {
        if (error instanceof ApiError) {
          showError(error.message);
          return undefined;
        }
        throw error;
      }
    },
    [showError],
  );
}
