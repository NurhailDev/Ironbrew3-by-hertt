import { createFileRoute } from "@tanstack/react-router";
import { useCallback, useEffect, useRef, useState, type DragEvent } from "react";
import {
  ArrowDownToLine,
  ArrowRight,
  BookOpen,
  Check,
  ChevronRight,
  CircleHelp,
  Code2,
  Copy,
  FileCode2,
  LockKeyhole,
  Maximize2,
  Minus,
  RefreshCw,
  RotateCcw,
  ShieldCheck,
  Terminal,
  Upload,
} from "lucide-react";
import { getEngineHealth, obfuscateScript, type EngineHealth } from "@/lib/ironbrew";
import { SAMPLE, sourceStats, validateSourceFile } from "@/lib/workspace";
import {
  Dialog,
  DialogContent,
  DialogDescription,
  DialogHeader,
  DialogTitle,
} from "@/components/ui/dialog";

export const Route = createFileRoute("/")({
  head: () => ({
    meta: [
      { title: "Ironbrew3 — Terminal Luau Obfuscator" },
      {
        name: "description",
        content:
          "Ruang kerja Ironbrew3 untuk menyiapkan dan melindungi skrip Luau. Editor kode dengan antarmuka terminal.",
      },
      { property: "og:title", content: "Ironbrew3 — Terminal Luau Obfuscator" },
      {
        property: "og:description",
        content: "Kode Anda. Tetap milik Anda. Ruang kerja terminal untuk skrip Luau.",
      },
      { property: "og:type", content: "website" },
      { name: "twitter:card", content: "summary_large_image" },
    ],
  }),
  component: Workspace,
});

const features = [
  ["Virtualisasi bytecode", "VM khusus untuk setiap skrip"],
  ["Enkripsi string", "XOR & string wrapping"],
  ["Opcode polimorfik", "Variasi instruksi virtual"],
  ["Superoperators", "Penggabungan instruksi"],
  ["Minifikasi", "Penamaan acak & kode ringkas"],
];

function Highlight({ source }: { source: string }) {
  if (source.length > 40000) {
    return <>{source}</>;
  }
  const tokens = source.split(
    /(--[^\n]*|"(?:[^"\\]|\\.)*"|'(?:[^'\\]|\\.)*'|\b(?:local|function|end|if|then|else|return|nil|true|false)\b|\b\d+\b)/g,
  );
  return (
    <>
      {tokens.map((token, i) => (
        <span
          key={i}
          className={
            token.startsWith("--")
              ? "syntax-comment"
              : /^["']/.test(token)
                ? "syntax-string"
                : /^(local|function|end|if|then|else|return|nil|true|false)$/.test(token)
                  ? "syntax-keyword"
                  : /^\d+$/.test(token)
                    ? "syntax-number"
                    : ""
          }
        >
          {token}
        </span>
      ))}
    </>
  );
}

function Workspace() {
  const [source, setSource] = useState(SAMPLE);
  const [output, setOutput] = useState("");
  const [outputMeta, setOutputMeta] = useState<{
    durationMs: number;
    outputBytes: number;
  } | null>(null);
  const [filename, setFilename] = useState("main.luau");
  const [active, setActive] = useState<"input" | "output">("input");
  const [ready, setReady] = useState(false);
  const [running, setRunning] = useState(false);
  const [checkingEngine, setCheckingEngine] = useState(true);
  const [engine, setEngine] = useState<EngineHealth | null>(null);
  const [modal, setModal] = useState<"docs" | "engine" | "license" | null>(null);
  const [expanded, setExpanded] = useState(false);
  const [dragging, setDragging] = useState(false);
  const [copied, setCopied] = useState(false);
  const [logs, setLogs] = useState([
    { type: "ok", text: "Ruang kerja Ironbrew3 berhasil dimuat." },
    { type: "info", text: "Memeriksa koneksi ke layanan .NET 9 & compiler Luau 0.685..." },
  ]);
  const fileInput = useRef<HTMLInputElement>(null);
  const highlight = useRef<HTMLPreElement>(null);
  const numbers = useRef<HTMLDivElement>(null);
  const copyTimer = useRef<ReturnType<typeof setTimeout> | null>(null);

  const displayedCode = active === "input" ? source : output;
  const stats = sourceStats(displayedCode);
  const inputStats = sourceStats(source);

  const log = useCallback((type: string, text: string) => {
    setLogs((prev) => [...prev.slice(-29), { type, text }]);
  }, []);

  const refreshHealth = useCallback(
    async (announce = true) => {
      setCheckingEngine(true);
      try {
        const health = await getEngineHealth();
        setEngine(health);
        if (announce) {
          if (health.connected) {
            log(
              "ok",
              `Mesin ${health.engine} (${health.runtime} + Luau ${health.luauCompiler}) terhubung.`,
            );
          } else {
            log(
              "warn",
              health.error ?? "Mesin belum terhubung. Obfuscation menunggu layanan .NET 9.",
            );
          }
        }
        return health;
      } catch {
        const fallback: EngineHealth = {
          connected: false,
          engine: "ironbrew3",
          runtime: ".NET 9",
          luauCompiler: "0.685",
          luauCompilerReady: false,
          version: "Free",
          error: "Gagal memeriksa status layanan backend.",
        };
        setEngine(fallback);
        if (announce) {
          log("warn", fallback.error ?? "Mesin belum terhubung.");
        }
        return fallback;
      } finally {
        setCheckingEngine(false);
      }
    },
    [log],
  );

  useEffect(() => {
    setReady(true);
    void refreshHealth(true);
    return () => {
      if (copyTimer.current) clearTimeout(copyTimer.current);
    };
  }, [refreshHealth]);

  async function loadFile(file?: File) {
    if (!file) return;
    const error = validateSourceFile(file.name, file.size);
    if (error) {
      log("error", error);
      return;
    }
    try {
      const text = await file.text();
      setSource(text);
      setFilename(file.name);
      setOutput("");
      setOutputMeta(null);
      setActive("input");
      log("ok", `Berkas ${file.name} dimuat (${file.size} byte).`);
    } catch {
      log("error", "Berkas tidak dapat dibaca. Coba unggah kembali.");
    }
  }

  function onDrop(event: DragEvent) {
    event.preventDefault();
    setDragging(false);
    void loadFile(event.dataTransfer.files[0]);
  }

  async function run() {
    if (running) return;
    if (!source.trim()) {
      log("error", "Kode sumber kosong. Masukkan skrip Luau terlebih dahulu.");
      return;
    }
    if (inputStats.bytes > 1024 * 1024) {
      log("error", "Ukuran berkas maksimal 1 MB.");
      return;
    }

    setRunning(true);
    log("info", `Mengompilasi ${filename} dengan Luau 0.685 dan memvirtualisasi di .NET 9...`);

    try {
      const res = await obfuscateScript({ data: { source, filename } });
      if (res.ok) {
        setOutput(res.output);
        setOutputMeta({ durationMs: res.durationMs, outputBytes: res.outputBytes });
        setActive("output");
        setEngine((prev) =>
          prev
            ? { ...prev, connected: true, luauCompilerReady: true }
            : {
                connected: true,
                engine: "ironbrew3",
                runtime: ".NET 9",
                luauCompiler: "0.685",
                luauCompilerReady: true,
                version: "Free",
              },
        );
        log(
          "ok",
          `Obfuscation selesai (${res.durationMs} ms · ${res.outputBytes.toLocaleString("en-US")} bytes).`,
        );
      } else {
        log("error", res.error);
        if (res.disconnected) {
          await refreshHealth(false);
          setModal("engine");
        }
      }
    } catch {
      log("error", "Gagal menghubungi server aplikasi saat menjalankan obfuscation.");
      await refreshHealth(false);
    } finally {
      setRunning(false);
    }
  }

  async function copy() {
    const content = active === "input" ? source : output;
    if (!content) return;
    try {
      await navigator.clipboard.writeText(content);
      setCopied(true);
      if (copyTimer.current) clearTimeout(copyTimer.current);
      copyTimer.current = setTimeout(() => setCopied(false), 2000);
      log(
        "info",
        active === "input"
          ? "Kode sumber disalin ke papan klip."
          : "Hasil obfuscation disalin ke papan klip.",
      );
    } catch {
      log("error", "Tidak dapat menyalin. Pilih kode dan salin secara manual.");
    }
  }

  function downloadOutput() {
    if (!output) return;
    const baseName = filename.replace(/\.(lua|luau)$/i, "") || "script";
    const downloadName = `${baseName}-obfuscated.lua`;
    const blob = new Blob([output], { type: "text/plain;charset=utf-8" });
    const url = URL.createObjectURL(blob);
    const link = document.createElement("a");
    link.href = url;
    link.download = downloadName;
    document.body.appendChild(link);
    link.click();
    link.remove();
    URL.revokeObjectURL(url);
    log("ok", `Mengunduh ${downloadName} (${output.length.toLocaleString("en-US")} karakter).`);
  }

  const outputFilename = `${filename.replace(/\.(lua|luau)$/i, "") || "output"}-obfuscated.lua`;
  const isConnected = Boolean(engine?.connected);

  return (
    <div className="app-shell">
      <header className="site-header">
        <a className="brand" href="/" aria-label="Ironbrew3 beranda">
          <span className="brand-icon">
            <Terminal size={22} strokeWidth={2.5} />
          </span>
          <span>
            ironbrew<span className="brand-number">3</span>
            <span className="brand-dot">_</span>
          </span>
        </a>
        <span className="header-divider" />
        <span className="header-label">LUAU OBFUSCATOR</span>
        <nav>
          <span className="nav-active">
            <Terminal size={14} /> Workspace
          </span>
          <button onClick={() => setModal("docs")}>
            <BookOpen size={14} />
            <span>Dokumentasi</span>
            <ArrowRight size={13} />
          </button>
        </nav>
        <span className="release">
          v3.0 <span>FREE</span>
        </span>
      </header>
      <main>
        <section className="intro">
          <div>
            <div className="eyebrow">
              <span /> PROTECT WHAT YOU CREATE
            </div>
            <h1>
              Kode Anda.
              <br className="mobile-break" /> <span>Tetap milik Anda.</span>
              <span className="cursor-block" />
            </h1>
            <p>Proteksi skrip Luau Anda. Lebih sulit dibaca, lebih tenang berkarya.</p>
          </div>
          <div className="intro-mark" aria-hidden="true">
            <span>01 /</span>
            <Code2 size={58} strokeWidth={1} />
            <span>SECURE BY DESIGN</span>
          </div>
        </section>
        <div className="workspace-heading">
          <div>
            <span className="prompt">~/</span> workspace <ChevronRight size={13} />
            <span className="muted">obfuscator</span>
          </div>
          <button className="engine-status" onClick={() => setModal("engine")}>
            <span className={`status-dot ${isConnected ? "connected" : ""}`} />
            {checkingEngine
              ? "Memeriksa mesin..."
              : isConnected
                ? `Mesin terhubung · ${engine?.runtime ?? ".NET 9"}`
                : "Mesin belum terhubung"}
            <CircleHelp size={13} />
          </button>
        </div>
        <section
          className={`workspace ${expanded ? "expanded" : ""}`}
          aria-label="Ruang kerja Luau"
        >
          <div className="window-bar">
            <div className="window-dots" aria-hidden="true">
              <i />
              <i />
              <i />
            </div>
            <span>ironbrew3 — terminal workspace</span>
            <div className="window-right">
              <LockKeyhole size={12} />
              <span>{isConnected ? "NET9 ENGINE" : "LOCAL SESSION"}</span>
            </div>
          </div>
          <div className="work-grid">
            <div
              className="editor-panel"
              onDragOver={(e) => {
                e.preventDefault();
                setDragging(true);
              }}
              onDragLeave={() => setDragging(false)}
              onDrop={onDrop}
            >
              <div className="editor-tabs">
                <div className="tab-group" role="tablist" aria-label="Berkas kode">
                  <button
                    role="tab"
                    aria-selected={active === "input"}
                    onClick={() => setActive("input")}
                    className={active === "input" ? "selected" : ""}
                  >
                    <FileCode2 size={14} />
                    {filename}
                    <span className="file-dot" />
                  </button>
                  <button
                    role="tab"
                    aria-selected={active === "output"}
                    onClick={() => setActive("output")}
                    className={active === "output" ? "selected" : ""}
                  >
                    <Code2 size={14} />
                    {output ? outputFilename : "output.lua"}
                    {output ? <span className="file-dot" /> : <span className="tab-empty">—</span>}
                  </button>
                </div>
                <button
                  className="icon-button expand-button"
                  aria-label={expanded ? "Kecilkan editor" : "Perbesar editor"}
                  onClick={() => setExpanded(!expanded)}
                >
                  <Maximize2 size={14} />
                </button>
              </div>
              <div className="editor-subbar">
                <span>
                  {active === "input" ? "SUMBER" : "HASIL"}
                  <span className="slash">/</span>
                  <span className="muted">
                    {active === "input"
                      ? "Luau"
                      : output
                        ? `Ironbrew3 Free${outputMeta ? ` · ${outputMeta.durationMs} ms` : ""}`
                        : isConnected
                          ? "Siap diproses"
                          : "Menunggu mesin"}
                  </span>
                </span>
                <div>
                  <button
                    disabled={active === "input" ? !source : !output}
                    onClick={() => void copy()}
                    aria-label={
                      active === "input" ? "Salin kode sumber" : "Salin hasil obfuscation"
                    }
                  >
                    {copied ? <Check size={14} /> : <Copy size={14} />}
                  </button>
                  <button
                    aria-label={active === "input" ? "Kosongkan kode" : "Kosongkan hasil"}
                    disabled={active === "input" ? !source : !output}
                    onClick={() => {
                      if (active === "input") {
                        setSource("");
                        log("info", "Editor dikosongkan.");
                      } else {
                        setOutput("");
                        setOutputMeta(null);
                        log("info", "Hasil obfuscation dibersihkan.");
                      }
                    }}
                  >
                    <RotateCcw size={14} />
                  </button>
                </div>
              </div>
              {active === "input" || output ? (
                <div className="code-area">
                  <div className="line-numbers" ref={numbers} aria-hidden="true">
                    {Array.from({ length: stats.lines }, (_, i) => (
                      <div key={i}>{i + 1}</div>
                    ))}
                  </div>
                  <div className="code-content">
                    <pre ref={highlight} aria-hidden="true">
                      <Highlight source={displayedCode} />
                      {"\n"}
                    </pre>
                    <textarea
                      aria-label={
                        active === "input" ? "Kode sumber Luau" : "Hasil obfuscation Luau"
                      }
                      spellCheck={false}
                      readOnly={active === "output"}
                      value={displayedCode}
                      onChange={active === "input" ? (e) => setSource(e.target.value) : undefined}
                      onScroll={(e) => {
                        if (highlight.current) {
                          highlight.current.scrollTop = e.currentTarget.scrollTop;
                          highlight.current.scrollLeft = e.currentTarget.scrollLeft;
                        }
                        if (numbers.current) {
                          numbers.current.scrollTop = e.currentTarget.scrollTop;
                        }
                      }}
                      onKeyDown={
                        active === "input"
                          ? (e) => {
                              if (e.key === "Tab") {
                                e.preventDefault();
                                const el = e.currentTarget,
                                  start = el.selectionStart,
                                  end = el.selectionEnd;
                                setSource(source.slice(0, start) + "    " + source.slice(end));
                                requestAnimationFrame(() => {
                                  el.selectionStart = el.selectionEnd = start + 4;
                                });
                              }
                              if ((e.ctrlKey || e.metaKey) && e.key === "Enter") {
                                e.preventDefault();
                                void run();
                              }
                            }
                          : undefined
                      }
                    />
                  </div>
                </div>
              ) : (
                <div className="output-empty">
                  <div className="empty-glyph">
                    <Terminal size={30} strokeWidth={1.4} />
                  </div>
                  <h3>Hasil Anda akan muncul di sini</h3>
                  <p>
                    {isConnected
                      ? "Klik Obfuscate script atau tekan Ctrl + Enter untuk memproses skrip melalui mesin Ironbrew3."
                      : "Hubungkan mesin Ironbrew3 untuk menghasilkan skrip yang sudah di-obfuscate."}
                  </p>
                  {isConnected ? (
                    <button
                      className="text-button"
                      onClick={() => void run()}
                      disabled={running || !source.trim()}
                    >
                      Jalankan obfuscation sekarang <ArrowRight size={13} />
                    </button>
                  ) : (
                    <button className="text-button" onClick={() => setModal("engine")}>
                      Lihat kebutuhan mesin <ArrowRight size={13} />
                    </button>
                  )}
                </div>
              )}
              {dragging && (
                <div className="drop-overlay">
                  <Upload size={30} />
                  <span>Lepaskan berkas .lua atau .luau</span>
                </div>
              )}
              <div className="editor-bottom">
                <span>
                  <span className="tiny-dot" /> Luau
                </span>
                <span>
                  UTF-8 <span>LF</span> {stats.lines} baris
                </span>
              </div>
              <div className="file-actions">
                <button className="secondary-button" onClick={() => fileInput.current?.click()}>
                  <Upload size={14} /> Unggah berkas
                </button>
                <button
                  className="text-button sample-button"
                  onClick={() => {
                    setSource(SAMPLE);
                    setFilename("main.luau");
                    setOutput("");
                    setOutputMeta(null);
                    setActive("input");
                    log("info", "Contoh skrip dimuat.");
                  }}
                >
                  Muat contoh <ArrowRight size={13} />
                </button>
                <span>
                  .lua, .luau <span>·</span> maks. 1 MB
                </span>
                <input
                  ref={fileInput}
                  type="file"
                  accept=".lua,.luau"
                  className="sr-only"
                  aria-label="Unggah berkas Luau"
                  onChange={(e) => {
                    void loadFile(e.target.files?.[0]);
                    e.target.value = "";
                  }}
                />
              </div>
            </div>
            <aside className="config-panel">
              <div className="panel-heading">
                <span>
                  <ShieldCheck size={15} /> Konfigurasi
                </span>
                <span className="mini-label">FREE</span>
              </div>
              <div className="config-body">
                <div className="field-label">
                  PROFIL PROTEKSI <span>01</span>
                </div>
                <div className="profile">
                  <div className="profile-icon">
                    <ShieldCheck size={19} />
                  </div>
                  <div>
                    Ironbrew3 Free<span>Profil bawaan mesin</span>
                  </div>
                  <LockKeyhole size={13} />
                </div>
                <div className="features-title">
                  LAPISAN PROTEKSI <span>5 AKTIF</span>
                </div>
                <div className="features">
                  {features.map(([name, description]) => (
                    <div className="feature" key={name}>
                      <span className="feature-check">
                        <Check size={11} />
                      </span>
                      <div>
                        {name}
                        <span>{description}</span>
                      </div>
                    </div>
                  ))}
                </div>
                <div className="config-note">
                  <LockKeyhole size={13} />
                  <span>Opsi mengikuti konfigurasi asli Ironbrew3 Free.</span>
                </div>
                <div className="watermark">
                  <span>Watermark Ironbrew3</span>
                  <span className="included">
                    TERMASUK <Check size={11} />
                  </span>
                </div>
                <button
                  className="run-button"
                  onClick={() => void run()}
                  disabled={!ready || running}
                >
                  <Terminal size={17} />
                  {running ? "Memproses..." : "Obfuscate script"}
                  <ArrowRight size={17} />
                </button>
                <div className="shortcut">
                  <kbd>Ctrl</kbd> + <kbd>Enter</kbd>
                  <span>untuk menjalankan</span>
                </div>
                <button className="download-button" disabled={!output} onClick={downloadOutput}>
                  <ArrowDownToLine size={15} /> Unduh hasil{" "}
                  {output ? <Check size={12} /> : <LockKeyhole size={12} />}
                </button>
              </div>
            </aside>
          </div>
          <div className="console">
            <div className="console-heading">
              <div>
                <Terminal size={13} />
                <span>TERMINAL</span>
                <span className="console-count">{logs.length}</span>
              </div>
              <button onClick={() => setLogs([])}>
                Bersihkan <Minus size={13} />
              </button>
            </div>
            <div className="console-logs" role="log" aria-label="Log terminal" aria-live="polite">
              {logs.map((entry, i) => (
                <div className={`log-line log-${entry.type}`} key={i}>
                  <span className="log-prefix">
                    [
                    {entry.type === "ok"
                      ? " OK "
                      : entry.type === "warn"
                        ? "WARN"
                        : entry.type === "error"
                          ? " ERR"
                          : "INFO"}
                    ]
                  </span>
                  <span>{entry.text}</span>
                </div>
              ))}
              <div className="console-prompt">
                <ChevronRight size={13} />
                <span className="terminal-cursor" />
                {ready && <span className="sr-only">Terminal siap</span>}
              </div>
            </div>
          </div>
          <div className="workspace-status">
            <span>
              <span className="tiny-dot" />
              {isConnected ? (
                <>
                  Layanan .NET 9 aktif <span className="status-separator">/</span> Ironbrew3 siap
                </>
              ) : (
                <>
                  Sesi lokal <span className="status-separator">/</span> Tidak ada kode yang dikirim
                </>
              )}
            </span>
            <span>
              {stats.bytes.toLocaleString("en-US")} bytes{" "}
              <span className="status-separator">|</span> Luau {engine?.luauCompiler ?? "0.685"}
            </span>
          </div>
        </section>
        <section className="trust-row">
          <div>
            <LockKeyhole size={17} />
            <span>
              <strong>Diproses privat di layanan Anda</strong>
              <small>Tidak disimpan permanen oleh editor.</small>
            </span>
          </div>
          <div>
            <Code2 size={18} />
            <span>
              <strong>Dibuat untuk Luau</strong>
              <small>Mesin Ironbrew3 + luau-compile 0.685.</small>
            </span>
          </div>
          <div>
            <ShieldCheck size={18} />
            <span>
              <strong>Gratis. Tanpa paywall.</strong>
              <small>Sesuai lisensi asli Ironbrew3.</small>
            </span>
          </div>
        </section>
        <div className="engine-notice">
          <span className="notice-icon">i</span>
          <p>
            {isConnected ? (
              <>
                <strong>Mesin Ironbrew3 aktif.</strong> Terhubung ke layanan backend{" "}
                {engine?.runtime ?? ".NET 9"} dengan compiler Luau {engine?.luauCompiler ?? "0.685"}
                .
              </>
            ) : (
              <>
                <strong>Satu langkah sebelum siap.</strong> Mesin Ironbrew3 memerlukan .NET 9 dan
                compiler Luau pada layanan backend.
              </>
            )}
          </p>
          <button onClick={() => setModal("engine")}>
            Detail koneksi <ArrowRight size={13} />
          </button>
        </div>
      </main>
      <footer>
        <span className="footer-brand">
          ironbrew3<span> / </span>
          <span>Built to protect your craft.</span>
        </span>
        <div>
          <button onClick={() => setModal("license")}>Lisensi</button>
          <span>© Ironbrew3 Project 2026</span>
          <span className="footer-end">[ END OF TRANSMISSION ]</span>
        </div>
      </footer>
      <Dialog
        open={modal !== null}
        onOpenChange={(open) => {
          if (!open) setModal(null);
        }}
      >
        <DialogContent className="terminal-dialog">
          <DialogHeader>
            <DialogTitle>
              {modal === "engine"
                ? isConnected
                  ? "Status mesin Ironbrew3"
                  : "Hubungkan mesin Ironbrew3"
                : modal === "license"
                  ? "Lisensi Ironbrew3"
                  : "Panduan ruang kerja"}
            </DialogTitle>
            <DialogDescription>
              {modal === "engine"
                ? isConnected
                  ? "Layanan backend .NET 9 dan compiler Luau siap memproses skrip Anda."
                  : "Antarmuka siap. Mesin obfuscation asli belum terhubung."
                : modal === "license"
                  ? "Copyright © Ironbrew3 Project 2026. All Rights Reserved."
                  : "Siapkan skrip Anda melalui ruang kerja terminal."}
            </DialogDescription>
          </DialogHeader>
          {modal === "engine" ? (
            <div className="dialog-body">
              <div className={`dialog-status ${isConnected ? "connected" : ""}`}>
                <span className={`status-dot ${isConnected ? "connected" : ""}`} />
                {isConnected ? "LAYANAN TERHUBUNG" : "MENUNGGU LAYANAN"}
              </div>
              {isConnected ? (
                <>
                  <p>
                    Antarmuka terminal terhubung ke layanan <code>Ironbrew3.Server</code> (
                    <code>{engine?.runtime ?? ".NET 9"}</code>) dan compiler native{" "}
                    <code>luau-compile</code> versi <code>{engine?.luauCompiler ?? "0.685"}</code>.
                  </p>
                  <div className="dialog-note">
                    Profil aktif: Ironbrew3 Free · Endpoint server: <code>/health</code> &amp;{" "}
                    <code>/obfuscate</code>
                  </div>
                </>
              ) : (
                <>
                  <p>
                    Arsip Anda menggunakan C# / .NET 9 dan program native <code>luau-compile</code>.
                    Jalankan layanan <code>Ironbrew3.Server</code> agar antarmuka dapat melakukan
                    obfuscation asli.
                  </p>
                  <ol>
                    <li>
                      Jalankan <code>npm run engine:start</code> untuk menyalakan layanan{" "}
                      <code>Ironbrew3.Server</code> secara lokal di port <code>5050</code>.
                    </li>
                    <li>
                      Atau set variabel lingkungan <code>IRONBREW3_SERVICE_URL</code> ke URL layanan
                      .NET 9 eksternal Anda.
                    </li>
                  </ol>
                  <div className="dialog-note">
                    {engine?.error ?? "Saat ini layanan backend tidak merespons."} Tidak ada hasil
                    obfuscation simulasi.
                  </div>
                </>
              )}
              <div style={{ marginTop: "16px" }}>
                <button
                  className="secondary-button"
                  onClick={() => void refreshHealth(true)}
                  disabled={checkingEngine}
                >
                  <RefreshCw size={14} />{" "}
                  {checkingEngine ? "Memeriksa..." : "Periksa ulang koneksi"}
                </button>
              </div>
            </div>
          ) : modal === "license" ? (
            <div className="dialog-body">
              <p>
                Ironbrew3 harus tetap gratis dan dapat diakses publik. Dilarang menjual, menyewakan,
                memberi sublisensi, atau mengenakan biaya akses maupun langganan untuk layanan yang
                menggunakan perangkat lunak ini.
              </p>
              <p>
                Redistribusi harus menyertakan lisensi dan pemberitahuan hak cipta asli. Perangkat
                lunak disediakan “AS IS”, tanpa jaminan.
              </p>
              <p>
                Pemilik mempertahankan hak untuk menentukan penyalahgunaan dan mencabut izin
                penggunaan. Teks asli lengkap dipertahankan bersama kode mesin di proyek.
              </p>
              <small>Ditulis oleh tim pengembang Ironbrew3, Maret 2023–2026.</small>
            </div>
          ) : (
            <div className="dialog-body">
              <ol>
                <li>
                  Tempel skrip Luau Anda di tab sumber, atau unggah berkas .lua / .luau (maksimal 1
                  MB).
                </li>
                <li>
                  Klik <code>Obfuscate script</code> atau tekan <kbd>Ctrl + Enter</kbd> untuk
                  mengirim skrip ke mesin .NET 9 Ironbrew3.
                </li>
                <li>
                  Tinjau hasil pada tab output, salin kode, atau klik <code>Unduh hasil</code>.
                </li>
              </ol>
              <p>
                <kbd>Tab</kbd> memasukkan empat spasi. <kbd>Ctrl + Enter</kbd> menjalankan
                obfuscation.
              </p>
              <div className="dialog-note">
                Skrip diproses menggunakan Ironbrew3.Core (.NET 9) dan compiler Luau 0.685.
              </div>
            </div>
          )}
        </DialogContent>
      </Dialog>
    </div>
  );
}
