using System.Diagnostics;
using System.Runtime.InteropServices;
using System.Security.Cryptography;
using System.Text;
using Ironbrew3.Core;
using Version = Ironbrew3.Core.Obfuscator.Version;

var builder = WebApplication.CreateBuilder(args);

const int MaxSourceBytes = 1024 * 1024; // 1 MB
builder.WebHost.ConfigureKestrel(options =>
{
    options.Limits.MaxRequestBodySize = 2 * 1024 * 1024;
});

var configuredUrls = Environment.GetEnvironmentVariable("ASPNETCORE_URLS");
if (string.IsNullOrWhiteSpace(configuredUrls))
{
    var port = Environment.GetEnvironmentVariable("IRONBREW3_PORT") ?? "5050";
    builder.WebHost.UseUrls($"http://127.0.0.1:{port}");
}

var app = builder.Build();

// Ensure working directory is AppContext.BaseDirectory so ./Lua/luau-compile resolves cleanly.
var workDir = AppContext.BaseDirectory;
Directory.SetCurrentDirectory(workDir);

var luauCompilerPath = ResolveLuauCompilerPath(workDir);
var internalToken = Environment.GetEnvironmentVariable("IRONBREW3_INTERNAL_TOKEN")?.Trim();

// Ironbrew3.Core uses some static compilation counters and writes session files in CWD,
// so serialize obfuscation calls behind a single async gate.
var obfuscateGate = new SemaphoreSlim(1, 1);

if (!string.IsNullOrWhiteSpace(internalToken))
{
    app.Use(async (context, next) =>
    {
        if (context.Request.Path == "/health")
        {
            await next();
            return;
        }

        var authHeader = context.Request.Headers.Authorization.ToString();
        var expected = $"Bearer {internalToken}";
        var providedBytes = Encoding.UTF8.GetBytes(authHeader);
        var expectedBytes = Encoding.UTF8.GetBytes(expected);

        if (providedBytes.Length != expectedBytes.Length ||
            !CryptographicOperations.FixedTimeEquals(providedBytes, expectedBytes))
        {
            context.Response.StatusCode = StatusCodes.Status401Unauthorized;
            await context.Response.WriteAsJsonAsync(new { ok = false, error = "Unauthorized" });
            return;
        }

        await next();
    });
}

app.MapGet("/health", () =>
{
    var compilerReady = !string.IsNullOrEmpty(luauCompilerPath) && File.Exists(luauCompilerPath);
    return Results.Ok(new
    {
        ok = compilerReady,
        engine = "ironbrew3",
        runtime = $".NET {Environment.Version.Major}.{Environment.Version.Minor}",
        luauCompiler = "0.685",
        luauCompilerReady = compilerReady,
        version = "Free"
    });
});

app.MapPost("/obfuscate", async (ObfuscateRequest? request, CancellationToken cancellationToken) =>
{
    if (request is null || string.IsNullOrWhiteSpace(request.Source))
    {
        return Results.BadRequest(new
        {
            ok = false,
            error = "Kode sumber Luau tidak boleh kosong."
        });
    }

    var inputBytes = Encoding.UTF8.GetByteCount(request.Source);
    if (inputBytes > MaxSourceBytes)
    {
        return Results.BadRequest(new
        {
            ok = false,
            error = "Ukuran skrip melebihi batas maksimal 1 MB."
        });
    }

    if (string.IsNullOrEmpty(luauCompilerPath) || !File.Exists(luauCompilerPath))
    {
        return Results.Json(
            new { ok = false, error = "Compiler Luau 0.685 tidak ditemukan pada layanan." },
            statusCode: StatusCodes.Status503ServiceUnavailable);
    }

    var acquired = await obfuscateGate.WaitAsync(TimeSpan.FromSeconds(30), cancellationToken);
    if (!acquired)
    {
        return Results.Json(
            new { ok = false, error = "Mesin sedang sibuk. Coba lagi sebentar." },
            statusCode: StatusCodes.Status503ServiceUnavailable);
    }

    try
    {
        var sw = Stopwatch.StartNew();
        var (success, result) = await Task.Run(
            () => IB3.Obfuscate(request.Source, Version.Free),
            cancellationToken);
        sw.Stop();

        if (!success)
        {
            return Results.UnprocessableEntity(new
            {
                ok = false,
                error = result
            });
        }

        var outputBytes = Encoding.UTF8.GetByteCount(result);
        return Results.Ok(new
        {
            ok = true,
            output = result,
            profile = "Free",
            durationMs = sw.ElapsedMilliseconds,
            inputBytes,
            outputBytes
        });
    }
    catch (OperationCanceledException)
    {
        return Results.Json(
            new { ok = false, error = "Permintaan dibatalkan." },
            statusCode: StatusCodes.Status499ClientClosedRequest);
    }
    catch (Exception ex)
    {
        app.Logger.LogError(ex, "Ironbrew3 obfuscation failed");
        var message = ex is InvalidOperationException || ex is NotImplementedException
            ? ex.Message
            : "Gagal memproses skrip dengan Ironbrew3.";
        return Results.UnprocessableEntity(new
        {
            ok = false,
            error = message
        });
    }
    finally
    {
        obfuscateGate.Release();
    }
});

app.Run();

static string? ResolveLuauCompilerPath(string workDir)
{
    var isLinux = RuntimeInformation.IsOSPlatform(OSPlatform.Linux);
    var fileName = isLinux ? "luau-compile" : "luau-compile.exe";
    var localLuaDir = Path.Combine(workDir, "Lua");
    var localCompiler = Path.Combine(localLuaDir, fileName);

    if (!File.Exists(localCompiler))
    {
        var candidates = new[]
        {
            Environment.GetEnvironmentVariable("IRONBREW3_LUAU_COMPILE"),
            isLinux ? "/opt/luau/luau-compile" : null,
            isLinux ? "/usr/local/bin/luau-compile" : null
        };

        foreach (var candidate in candidates)
        {
            if (!string.IsNullOrWhiteSpace(candidate) && File.Exists(candidate))
            {
                Directory.CreateDirectory(localLuaDir);
                File.Copy(candidate, localCompiler, overwrite: true);
                break;
            }
        }
    }

    if (File.Exists(localCompiler) && isLinux)
    {
        try
        {
            File.SetUnixFileMode(
                localCompiler,
                UnixFileMode.UserRead | UnixFileMode.UserWrite | UnixFileMode.UserExecute |
                UnixFileMode.GroupRead | UnixFileMode.GroupExecute |
                UnixFileMode.OtherRead | UnixFileMode.OtherExecute);
        }
        catch
        {
            // Ignore if filesystem does not support chmod
        }
    }

    return File.Exists(localCompiler) ? localCompiler : null;
}

internal sealed record ObfuscateRequest(string Source, string? Filename = null, string? Profile = null);
