import { describe, expect, it } from "vitest";
import { sourceStats, validateSourceFile } from "@/lib/workspace";
describe("terminal workspace", () => {
  it("accepts Lua and Luau source files only", () => {
    expect(validateSourceFile("script.luau", 10)).toBeNull();
    expect(validateSourceFile("script.LUA", 10)).toBeNull();
    expect(validateSourceFile("script.lua.exe", 10)).not.toBeNull();
  });
  it("limits uploaded source to 1 MB", () => {
    expect(validateSourceFile("script.lua", 1024 * 1024)).toBeNull();
    expect(validateSourceFile("script.lua", 1024 * 1024 + 1)).not.toBeNull();
  });
  it("counts UTF-8 bytes and lines", () => {
    expect(sourceStats("é\nx")).toEqual({ lines: 2, bytes: 4 });
  });
});
