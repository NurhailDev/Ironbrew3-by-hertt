export const SAMPLE = `-- Selamat datang di Ironbrew3.
-- Kode Anda. Tetap milik Anda.

local Players = game:GetService("Players")
local player = Players.LocalPlayer

local function greet(name: string)
    local message = "Hello, " .. name .. "!"
    print(message)
    return message
end

if player then
    greet(player.Name)
else
    greet("world")
end`;

export function validateSourceFile(name: string, size: number): string | null {
  if (!/\.(lua|luau)$/i.test(name)) return "Gunakan berkas .lua atau .luau.";
  if (size > 1024 * 1024) return "Ukuran berkas maksimal 1 MB.";
  return null;
}
export function sourceStats(source: string) {
  return { lines: source.split("\n").length, bytes: new TextEncoder().encode(source).length };
}
