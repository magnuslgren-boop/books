import type { Metadata } from "next";
import "./globals.css";
import { ErrorModalProvider } from "@/components/ErrorModalProvider";
import { Header } from "@/components/Header";

export const metadata: Metadata = {
  title: "Bokbiblioteket",
  description: "Låna och lämna tillbaka böcker",
};

export default function RootLayout({ children }: Readonly<{ children: React.ReactNode }>) {
  return (
    <html lang="sv">
      <body>
        <ErrorModalProvider>
          <Header />
          {children}
        </ErrorModalProvider>
      </body>
    </html>
  );
}
