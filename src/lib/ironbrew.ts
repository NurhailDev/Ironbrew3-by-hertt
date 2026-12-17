import { createServerFn } from "@tanstack/react-start";
import { z } from "zod";

export type EngineHealth = {
  connected: boolean;
  engine: string;
  runtime: string;
  luauCompiler: string;
  luauCompilerReady: boolean;
  version: string;
  error?: string;
};

export type ObfuscateResponse =
  | {
      ok: true;
      output: string;
      profile: string;
      durationMs: number;
      inputBytes: number;
      outputBytes: number;
    }
  | {
      ok: false;
      error: string;
      disconnected?: boolean;
    };

const MAX_SOURCE_BYTES = 1024 * 1024;

function getServiceConfig(): { baseUrl: string; internalToken?: string } {
  const rawUrl =
    (typeof process !== "undefined" ? process.env["IRONBREW3_SERVICE_URL"] : undefined)?.trim() ||
    "http://127.0.0.1:5050";

  let parsed: URL;
  try {
    parsed = new URL(rawUrl);
  } catch {
    throw new Error("IRONBREW3_SERVICE_URL tidak valid.");
  }

  if (parsed.protocol !== "http:" && parsed.protocol !== "https:") {
    throw new Error("IRONBREW3_SERVICE_URL harus menggunakan protokol http atau https.");
  }

  const baseUrl = parsed.toString().replace(/\/+$/, "");
  const internalToken = (
    typeof process !== "undefined" ? process.env["IRONBREW3_INTERNAL_TOKEN"] : undefined
  )?.trim();

  return internalToken ? { baseUrl, internalToken } : { baseUrl };
}

export const getEngineHealth = createServerFn({ method: "GET" }).handler(
  async (): Promise<EngineHealth> => {
    try {
      const { baseUrl } = getServiceConfig();
      const response = await fetch(`${baseUrl}/health`, {
        method: "GET",
        signal: AbortSignal.timeout(3000),
      });

      if (!response.ok) {
        return {
          connected: false,
          engine: "ironbrew3",
          runtime: ".NET 9",
          luauCompiler: "0.685",
          luauCompilerReady: false,
          version: "Free",
          error: `Layanan mesin merespons HTTP ${response.status}.`,
        };
      }

      const data = (await response.json()) as Partial<{
        ok: boolean;
        engine: string;
        runtime: string;
        luauCompiler: string;
        luauCompilerReady: boolean;
        version: string;
      }>;

      const connected = Boolean(data.ok && data.luauCompilerReady);
      return {
        connected,
        engine: data.engine ?? "ironbrew3",
        runtime: data.runtime ?? ".NET 9",
        luauCompiler: data.luauCompiler ?? "0.685",
        luauCompilerReady: Boolean(data.luauCompilerReady),
        version: data.version ?? "Free",
        ...(connected ? {} : { error: "Compiler Luau 0.685 belum siap pada layanan .NET 9." }),
      };
    } catch {
      return {
        connected: false,
        engine: "ironbrew3",
        runtime: ".NET 9",
        luauCompiler: "0.685",
        luauCompilerReady: false,
        version: "Free",
        error: "Layanan backend .NET 9 belum aktif atau tidak dapat dijangkau.",
      };
    }
  },
);

const obfuscateInputSchema = z.object({
  source: z.string().min(1, "Kode sumber kosong. Masukkan skrip Luau terlebih dahulu."),
  filename: z.string().max(255).optional(),
});

export const obfuscateScript = createServerFn({ method: "POST" })
  .inputValidator(obfuscateInputSchema)
  .handler(async ({ data }): Promise<ObfuscateResponse> => {
    const inputBytes = new TextEncoder().encode(data.source).length;
    if (inputBytes > MAX_SOURCE_BYTES) {
      return { ok: false, error: "Ukuran skrip maksimal 1 MB." };
    }

    try {
      const { baseUrl, internalToken } = getServiceConfig();
      const headers: Record<string, string> = {
        "Content-Type": "application/json",
      };
      if (internalToken) {
        headers["Authorization"] = `Bearer ${internalToken}`;
      }

      const response = await fetch(`${baseUrl}/obfuscate`, {
        method: "POST",
        headers,
        body: JSON.stringify({
          source: data.source,
          filename: data.filename,
          profile: "Free",
        }),
        signal: AbortSignal.timeout(30000),
      });

      const payload = (await response.json().catch(() => null)) as Partial<{
        ok: boolean;
        output: string;
        profile: string;
        durationMs: number;
        inputBytes: number;
        outputBytes: number;
        error: string;
      }> | null;

      if (!response.ok || !payload?.ok || typeof payload.output !== "string") {
        return {
          ok: false,
          error: payload?.error ?? `Gagal menjalankan obfuscation (HTTP ${response.status}).`,
        };
      }

      return {
        ok: true,
        output: payload.output,
        profile: payload.profile ?? "Free",
        durationMs: payload.durationMs ?? 0,
        inputBytes: payload.inputBytes ?? inputBytes,
        outputBytes: payload.outputBytes ?? new TextEncoder().encode(payload.output).length,
      };
    } catch (error) {
      const message =
        error instanceof Error && error.name === "TimeoutError"
          ? "Waktu proses obfuscation habis (timeout 30 detik)."
          : "Layanan backend .NET 9 tidak dapat dijangkau.";
      return {
        ok: false,
        disconnected: true,
        error: message,
      };
    }
  });
