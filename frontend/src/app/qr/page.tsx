"use client";

import { useState, type FormEvent } from "react";
import QRCode from "qrcode";
import { jsPDF } from "jspdf";

export default function QrCodePage() {
  const [text, setText] = useState("");
  const [qrDataUrl, setQrDataUrl] = useState<string | null>(null);
  const [error, setError] = useState<string | null>(null);

  async function handleGenerate(event: FormEvent) {
    event.preventDefault();
    const trimmed = text.trim();
    if (!trimmed) {
      setError("Skriv in en text först.");
      setQrDataUrl(null);
      return;
    }

    try {
      const dataUrl = await QRCode.toDataURL(trimmed, { width: 512, margin: 2 });
      setQrDataUrl(dataUrl);
      setError(null);
    } catch {
      setError("Kunde inte skapa QR-koden. Prova en kortare text.");
      setQrDataUrl(null);
    }
  }

  function downloadPng() {
    if (!qrDataUrl) return;
    const link = document.createElement("a");
    link.href = qrDataUrl;
    link.download = "qr-kod.png";
    link.click();
  }

  function downloadPdf() {
    if (!qrDataUrl) return;
    const pdf = new jsPDF({ orientation: "portrait", unit: "mm", format: "a4" });
    const size = 120;
    const x = (pdf.internal.pageSize.getWidth() - size) / 2;
    const y = (pdf.internal.pageSize.getHeight() - size) / 2;
    pdf.addImage(qrDataUrl, "PNG", x, y, size, size);
    pdf.save("qr-kod.pdf");
  }

  return (
    <main>
      <h1>Skapa QR-kod</h1>
      <form onSubmit={handleGenerate} className="login-form">
        <label htmlFor="qr-text">Text</label>
        <textarea
          id="qr-text"
          rows={4}
          value={text}
          onChange={(event) => setText(event.target.value)}
        />
        <button type="submit">Skapa QR-kod</button>
      </form>

      {error && <p role="alert">{error}</p>}

      {qrDataUrl && (
        <div className="qr-result">
          {/* eslint-disable-next-line @next/next/no-img-element -- data URL, not an optimizable asset */}
          <img src={qrDataUrl} alt={`QR-kod för texten: ${text}`} width={256} height={256} />
          <div className="qr-actions">
            <button type="button" onClick={downloadPng}>
              Ladda ned som bild (PNG)
            </button>
            <button type="button" onClick={downloadPdf}>
              Ladda ned som PDF
            </button>
          </div>
        </div>
      )}
    </main>
  );
}
