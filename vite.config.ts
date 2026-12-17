// @lovable.dev/vite-tanstack-config already includes the following — do NOT add them manually
// or the app will break with duplicate plugins:
//   - TanStack devtools (dev-only, first), tanstackStart, viteReact, tailwindcss, tsConfigPaths,
//     nitro (build-only using cloudflare as a default target), VITE_* env injection, @ path alias,
//     React/TanStack dedupe, error logger plugins, and sandbox detection (port/host/strictPort).
// Never set ssr.external or resolve.external: the Worker has no runtime module resolution, so
// the build fails. Never add compression (compressPublicAssets, vite-plugin-compression):
// hosting already compresses at the edge.
// You can pass additional config via defineConfig({ vite: { ... }, etc... }) if needed.
import { spawn, type ChildProcess } from "node:child_process";
import { existsSync } from "node:fs";
import path from "node:path";
import { defineConfig } from "@lovable.dev/vite-tanstack-config";
import type { Plugin } from "vite";

function ironbrew3DotnetServicePlugin(): Plugin {
  let child: ChildProcess | null = null;

  const stopChild = () => {
    if (child && !child.killed) {
      child.kill("SIGTERM");
      child = null;
    }
  };

  return {
    name: "ironbrew3:dotnet-service",
    apply: "serve",
    async configureServer(server) {
      const configuredUrl = process.env["IRONBREW3_SERVICE_URL"]?.trim();
      const targetUrl = configuredUrl || "http://127.0.0.1:5050";

      try {
        const parsed = new URL(targetUrl);
        const isLocal = parsed.hostname === "127.0.0.1" || parsed.hostname === "localhost";
        if (!isLocal) return;
      } catch {
        return;
      }

      try {
        const res = await fetch(`${targetUrl.replace(/\/+$/, "")}/health`, {
          signal: AbortSignal.timeout(800),
        });
        if (res.ok) return;
      } catch {
        // Not running yet — start the local .NET 9 backend service below.
      }

      const rootDir = process.cwd();
      const serverProject = path.join(
        rootDir,
        "engine/ironbrew3/src/Ironbrew3.Server/Ironbrew3.Server.csproj",
      );
      const releaseDll = path.join(
        rootDir,
        "engine/ironbrew3/src/Ironbrew3.Server/bin/Release/net9.0/Ironbrew3.Server.dll",
      );
      const dotnetBin = existsSync("/opt/dotnet/dotnet") ? "/opt/dotnet/dotnet" : "dotnet";

      const args = existsSync(releaseDll)
        ? [releaseDll]
        : ["run", "--project", serverProject, "-c", "Release"];

      child = spawn(dotnetBin, args, {
        cwd: rootDir,
        stdio: ["ignore", "pipe", "pipe"],
        env: {
          ...process.env,
          ASPNETCORE_URLS: "http://127.0.0.1:5050",
          DOTNET_CLI_TELEMETRY_OPTOUT: "1",
        },
      });

      child.stdout?.on("data", (chunk: Buffer) => {
        const line = chunk.toString().trim();
        if (line) server.config.logger.info(`[ironbrew3-server] ${line}`);
      });

      child.stderr?.on("data", (chunk: Buffer) => {
        const line = chunk.toString().trim();
        if (line) server.config.logger.warn(`[ironbrew3-server] ${line}`);
      });

      child.on("exit", () => {
        child = null;
      });

      server.httpServer?.once("close", stopChild);
      process.once("exit", stopChild);
    },
  };
}

export default defineConfig({
  plugins: [ironbrew3DotnetServicePlugin()],
  vite: {
    server: {
      host: "0.0.0.0",
      port: 3000,
      allowedHosts: true,
    },
  },
  tanstackStart: {
    // Redirect TanStack Start's bundled server entry to src/server.ts (our SSR error wrapper).
    // nitro/vite builds from this
    server: { entry: "server" },
  },
});
