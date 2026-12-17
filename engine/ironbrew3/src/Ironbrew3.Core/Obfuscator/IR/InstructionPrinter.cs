// This file is a part of the Ironbrew3 obfuscation software, see LICENSE for details.

using System.Text;
using System.Text.RegularExpressions;

namespace Ironbrew3.Core.Obfuscator.IR;

// Pretty-printer for Module / Prototype / Instruction.
//
// Output is laid out in fixed-width columns so the eye can scan vertically.
// Two glyph modes:
//   * Unicode (default): box-drawing borders, arrows, etc.
//   * ASCII-only: Print(..., ascii: true) for Windows consoles or anywhere
//     UTF-8 doesn't render. Uses |, -, +, <-, -> only.
// Colour is independent of glyphs.
internal static partial class InstructionPrinter
{
    // Column widths for the instruction table. Tuned for an 80-col terminal.
    private const int IndexColumnWidth = 7;     // "[   0] "
    private const int OpcodeColumnWidth = 17;   // "INTEGRITY_CHECK  "
    private const int OperandColumnWidth = 48;

    // --- Glyph sets ----------------------------------------------------

    private struct Glyphs
    {
        public string TopLeft, TopRight, BotLeft, BotRight;
        public string Horiz, Vert;
        public string ProtoTopLeft, ProtoBotLeft, ProtoVert, ProtoHoriz, ProtoCross;
        public string PanelTopLeft, PanelBotLeft, PanelHoriz, PanelVert;
        public string Arrow;
        public string ArrowR;
        public string Bullet;
        public string Marker;
        public string SecBadge;
        public string AuxBranch;
        public string LBrack;
        public string RBrack;
        public string Xor;
        public string Ellipsis;

        public static Glyphs Unicode() => new()
        {
            TopLeft = "╔", TopRight = "╗", BotLeft = "╚", BotRight = "╝",
            Horiz = "═", Vert = "║",
            ProtoTopLeft = "┏", ProtoBotLeft = "┗", ProtoVert = "┃",
            ProtoHoriz = "━", ProtoCross = "┣",
            PanelTopLeft = "┌", PanelBotLeft = "└", PanelHoriz = "─", PanelVert = "│",
            Arrow = "←", ArrowR = "→", Bullet = "·", Marker = "▶",
            SecBadge = "◈", AuxBranch = "└─", LBrack = "⟨", RBrack = "⟩",
            Xor = "⊕", Ellipsis = "…",
        };

        public static Glyphs Ascii() => new()
        {
            TopLeft = "+", TopRight = "+", BotLeft = "+", BotRight = "+",
            Horiz = "=", Vert = "|",
            ProtoTopLeft = "+", ProtoBotLeft = "+", ProtoVert = "|",
            ProtoHoriz = "-", ProtoCross = "+",
            PanelTopLeft = "+", PanelBotLeft = "+", PanelHoriz = "-", PanelVert = "|",
            Arrow = "<-", ArrowR = "->", Bullet = "*", Marker = ">",
            SecBadge = "*", AuxBranch = "`-", LBrack = "<", RBrack = ">",
            Xor = "^", Ellipsis = "...",
        };
    }

    // --- Colour palette ------------------------------------------------

    private struct Palette
    {
        public string Reset, Dim, Bold;
        public string Header, Index;
        public string Load, Arith, Logic, Jump, Call, Ret, TblFor;
        public string Sec, Aux, Comment, Closure, Warn;

        public static Palette Color() => new()
        {
            Reset = "\u001b[0m", Dim = "\u001b[2m", Bold = "\u001b[1m",
            Header = "\u001b[38;5;245m", Index = "\u001b[38;5;240m",
            Load = "\u001b[38;5;156m", Arith = "\u001b[38;5;81m",
            Logic = "\u001b[38;5;111m", Jump = "\u001b[38;5;215m",
            Call = "\u001b[38;5;213m", Ret = "\u001b[1;38;5;203m",
            TblFor = "\u001b[38;5;179m", Sec = "\u001b[1;38;5;160m",
            Aux = "\u001b[38;5;243m", Comment = "\u001b[38;5;108m",
            Closure = "\u001b[38;5;141m", Warn = "\u001b[1;38;5;226m",
        };

        public static Palette Plain() => new()
        {
            Reset = "", Dim = "", Bold = "", Header = "", Index = "",
            Load = "", Arith = "", Logic = "", Jump = "", Call = "",
            Ret = "", TblFor = "", Sec = "", Aux = "", Comment = "",
            Closure = "", Warn = ""
        };
    }

    // ANSI stripper used by visual-width helpers.
    private static readonly Regex AnsiPattern = MyRegex();

    private static int VisibleWidth(string s) => AnsiPattern.Replace(s, "").Length;

    private static string PadVisible(string s, int width)
    {
        var vw = VisibleWidth(s);
        if (vw >= width) return s;
        return s + new string(' ', width - vw);
    }

    private static string TruncateVisible(string s, int max, string ellipsis)
    {
        var plain = AnsiPattern.Replace(s, "");
        if (plain.Length <= max) return s;
        return plain.Substring(0, Math.Max(0, max - ellipsis.Length)) + ellipsis;
    }

    // --- Public entry points -------------------------------------------

    public static string Print(Module module, bool color = true, bool ascii = false)
    {
        var p = color ? Palette.Color() : Palette.Plain();
        var g = ascii ? Glyphs.Ascii() : Glyphs.Unicode();
        var sb = new StringBuilder();

        AppendModuleHeader(sb, module, p, g);
        AppendStringList(sb, module, p, g);
        AppendConstants(sb, module, p, g);

        for (var i = 0; i < module.Prototypes.Count; i++)
            AppendPrototype(sb, module.Prototypes[i], module, i == module.EntryPoint, i, p, g);

        return sb.ToString();
    }

    public static string Print(Prototype prototype, Module module, bool isEntry, int index = 0, bool color = true, bool ascii = false)
    {
        var p = color ? Palette.Color() : Palette.Plain();
        var g = ascii ? Glyphs.Ascii() : Glyphs.Unicode();
        var sb = new StringBuilder();
        AppendPrototype(sb, prototype, module, isEntry, index, p, g);
        return sb.ToString();
    }

    // --- Module-level sections -----------------------------------------

    private const int FrameWidth = 80;

    private static void AppendModuleHeader(StringBuilder sb, Module module, Palette p, Glyphs g)
    {
        var title = $" MODULE  {g.Bullet}  entry = proto[{module.EntryPoint}]  {g.Bullet}  {module.Prototypes.Count} prototype(s)  {g.Bullet}  {module.Constants.Count} constant(s) ";
        var width = Math.Max(VisibleWidth(title) + 2, FrameWidth);

        sb.Append(p.Header).Append(g.TopLeft);
        Repeat(sb, g.Horiz, width);
        sb.Append(g.TopRight).Append(p.Reset).Append('\n');

        sb.Append(p.Header).Append(g.Vert).Append(p.Reset);
        sb.Append(p.Bold).Append(title).Append(p.Reset);
        sb.Append(new string(' ', width - VisibleWidth(title)));
        sb.Append(p.Header).Append(g.Vert).Append(p.Reset).Append('\n');

        sb.Append(p.Header).Append(g.BotLeft);
        Repeat(sb, g.Horiz, width);
        sb.Append(g.BotRight).Append(p.Reset).Append('\n');
    }

    private static void AppendStringList(StringBuilder sb, Module module, Palette p, Glyphs g)
    {
        var strings = new List<(int idx, string preview)>();
        for (var i = 0; i < module.Constants.Count; i++)
        {
            if (module.Constants[i] is LuaString ls) strings.Add((i, SafePreview(ls.Value)));
            else if (module.Constants[i] is LuaEncryptedString es) strings.Add((i, "<enc> " + SafePreview(es.Value)));
        }
        if (strings.Count == 0) return;

        AppendPanelTop(sb, " String Pool ", FrameWidth, p, g);
        foreach (var (idx, preview) in strings)
        {
            sb.Append(p.Header).Append(g.PanelVert).Append(' ').Append(p.Reset);
            sb.Append(p.Index).Append($"K[{idx,4}]").Append(p.Reset).Append("  ");
            sb.Append('"').Append(p.Load).Append(preview).Append(p.Reset).Append('"').Append('\n');
        }
        AppendPanelBot(sb, FrameWidth, p, g);
    }

    private static void AppendConstants(StringBuilder sb, Module module, Palette p, Glyphs g)
    {
        if (module.Constants.Count == 0) return;

        AppendPanelTop(sb, " Constants ", FrameWidth, p, g);
        for (var i = 0; i < module.Constants.Count; i++)
        {
            var c = module.Constants[i];
            sb.Append(p.Header).Append(g.PanelVert).Append(' ').Append(p.Reset);
            sb.Append(p.Index).Append($"K[{i,4}]").Append(p.Reset).Append("  ");

            var (typeLabel, preview) = DescribeConstant(c);
            sb.Append(p.Comment).Append(typeLabel.PadRight(10)).Append(p.Reset);
            sb.Append("  ").Append(preview).Append('\n');
        }
        AppendPanelBot(sb, FrameWidth, p, g);
    }

    private static void AppendPanelTop(StringBuilder sb, string title, int width, Palette p, Glyphs g)
    {
        sb.Append(p.Header).Append(g.PanelTopLeft).Append(g.PanelHoriz).Append(title);
        var pad = width - VisibleWidth(title) - 3;
        Repeat(sb, g.PanelHoriz, Math.Max(0, pad));
        sb.Append(p.Reset).Append('\n');
    }

    private static void AppendPanelBot(StringBuilder sb, int width, Palette p, Glyphs g)
    {
        sb.Append(p.Header).Append(g.PanelBotLeft);
        Repeat(sb, g.PanelHoriz, width - 1);
        sb.Append(p.Reset).Append('\n');
    }

    private static void Repeat(StringBuilder sb, string s, int times)
    {
        for (var i = 0; i < times; i++) sb.Append(s);
    }

    private static void AppendPrototype(StringBuilder sb, Prototype proto, Module module, bool isEntry, int protoIdx, Palette p, Glyphs g)
    {
        var tag = isEntry ? "[ENTRY]" : $"[proto #{protoIdx}]";
        var paramList = BuildParamList(proto);
        var header = $"function {tag} {proto.DebugName ?? ""}({paramList})";

        sb.Append('\n');
        sb.Append(p.Header).Append(g.ProtoTopLeft);
        Repeat(sb, g.ProtoHoriz, FrameWidth - 1);
        sb.Append(p.Reset).Append('\n');

        sb.Append(p.Header).Append(g.ProtoVert).Append(' ').Append(p.Reset)
          .Append(p.Bold).Append(header).Append(p.Reset).Append('\n');

        if (proto.IsVirtual)
        {
            var meta = $"params={proto.ParameterCount} upvals={proto.UpvalueCount} stack={proto.StackSize} insts={proto.Instructions?.Count ?? 0}";
            sb.Append(p.Header).Append(g.ProtoVert).Append(' ').Append(p.Reset)
              .Append(p.Comment).Append(meta).Append(p.Reset).Append('\n');
        }

        sb.Append(p.Header).Append(g.ProtoCross);
        Repeat(sb, g.ProtoHoriz, FrameWidth - 1);
        sb.Append(p.Reset).Append('\n');

        if (proto.Instructions == null || proto.Instructions.Count == 0)
        {
            sb.Append(p.Header).Append(g.ProtoVert).Append(' ').Append(p.Reset)
              .Append(p.Comment).Append("<no instructions>").Append(p.Reset).Append('\n');
            sb.Append(p.Header).Append(g.ProtoBotLeft);
            Repeat(sb, g.ProtoHoriz, FrameWidth - 1);
            sb.Append(p.Reset).Append('\n');
            return;
        }

        var jumpsFrom = new Dictionary<int, int>();
        var jumpTargets = new HashSet<int>();
        for (var i = 0; i < proto.Instructions.Count; i++)
        {
            var inst = proto.Instructions[i];
            if (inst.JumpReference != null)
            {
                var dst = proto.Instructions.IndexOf(inst.JumpReference);
                if (dst >= 0)
                {
                    jumpsFrom[i] = dst;
                    jumpTargets.Add(dst);
                }
            }
        }

        for (var i = 0; i < proto.Instructions.Count; i++)
            AppendInstruction(sb, proto.Instructions[i], i, proto, module, jumpsFrom, jumpTargets, p, g);

        sb.Append(p.Header).Append(g.ProtoBotLeft);
        Repeat(sb, g.ProtoHoriz, FrameWidth - 1);
        sb.Append(p.Reset).Append('\n');
    }

    private static void AppendInstruction(StringBuilder sb, Instruction inst, int idx, Prototype proto, Module module, Dictionary<int, int> jumpsFrom, HashSet<int> jumpTargets, Palette p, Glyphs g) {

        var gutter = jumpTargets.Contains(idx) ? (p.Jump + g.Marker + p.Reset) : " ";
        var indexCell = p.Index + $"[{idx,4}]" + p.Reset;
        var opColor = ColorForOpcode(inst.Opcode, p);
        var opCell = opColor + inst.Opcode.ToString() + p.Reset;
        var operands = FormatOperands(inst, proto, module, p, g);

        var enumStr = inst.EnumOverride?.ToString() ?? "auto";
        var meta = new StringBuilder();
        meta.Append(p.Comment).Append("; enum=").Append(enumStr).Append(p.Reset);
        if (inst.AuxValues is { Count: > 0 } aux)
            meta.Append(' ').Append(p.Aux).Append("aux*").Append(aux.Count).Append(p.Reset);
        if (jumpsFrom.TryGetValue(idx, out var dst))
            meta.Append(' ').Append(p.Jump).Append(g.ArrowR).Append('@').Append(dst).Append(p.Reset);
        if (inst.Mutated)
            meta.Append(' ').Append(p.Sec).Append("[mut]").Append(p.Reset);

        sb.Append(p.Header).Append(g.ProtoVert).Append(p.Reset).Append(' ');
        sb.Append(gutter).Append(' ');
        sb.Append(PadVisible(indexCell, IndexColumnWidth)).Append(' ');
        sb.Append(PadVisible(opCell, OpcodeColumnWidth)).Append(' ');
        sb.Append(PadVisible(TruncateVisible(operands, OperandColumnWidth, g.Ellipsis), OperandColumnWidth)).Append(' ');
        sb.Append(meta);
        sb.Append('\n');

        // Aux value detail lines
        if (inst.AuxValues is { Count: > 0 } auxes)
        {
            var indent = 1 + 1 + 1 + 1 + IndexColumnWidth + 1 + OpcodeColumnWidth + 1;
            for (var ai = 0; ai < auxes.Count; ai++)
            {
                sb.Append(p.Header).Append(g.ProtoVert).Append(p.Reset);
                sb.Append(new string(' ', indent - 1));
                sb.Append(p.Aux).Append(g.AuxBranch).Append(" aux[").Append(ai).Append("] = 0x")
                  .Append(auxes[ai].Value.ToString("X8")).Append(p.Reset);

                if (IsImportOpcode(inst.Opcode))
                {
                    var resolved = DecodeImport(auxes[ai].Value, module);
                    if (resolved is not null)
                        sb.Append(p.Comment).Append("  ").Append(g.ArrowR).Append("  \"").Append(resolved).Append('"').Append(p.Reset);
                }
                sb.Append('\n');
            }
        }
    }


    private static string FormatOperands(Instruction inst, Prototype proto, Module module, Palette p, Glyphs g)
    {
        var sb = new StringBuilder();
        var op = inst.Opcode;
        var arrow = " " + g.Arrow + " ";

        switch (op)
        {
            case Opcode.LOADN:
                sb.Append(Reg(inst.A, p)).Append(arrow).Append(p.Arith).Append(inst.D).Append(p.Reset); break;
            case Opcode.LOADB:
                sb.Append(Reg(inst.A, p)).Append(arrow).Append(p.Arith).Append(inst.B != 0 ? "true" : "false").Append(p.Reset);
                if (inst.C != 0) sb.Append(p.Jump).Append(" +skip ").Append(inst.C).Append(p.Reset);
                break;
            case Opcode.LOADB_TRUE:
                sb.Append(Reg(inst.A, p)).Append(arrow).Append(p.Arith).Append("true").Append(p.Reset); break;
            case Opcode.LOADB_FALSE:
                sb.Append(Reg(inst.A, p)).Append(arrow).Append(p.Arith).Append("false").Append(p.Reset); break;
            case Opcode.LOADNIL:
                sb.Append(Reg(inst.A, p)).Append(arrow).Append(p.Arith).Append("nil").Append(p.Reset); break;
            case Opcode.LOADK:
                sb.Append(Reg(inst.A, p)).Append(arrow).Append(KRef(inst.D - 1, module, p, g)); break;
            case Opcode.MOVE:
                sb.Append(Reg(inst.A, p)).Append(arrow).Append(Reg(inst.B, p)); break;
            case Opcode.GETIMPORT:
            case Opcode.GETIMPORT_1:
            case Opcode.GETIMPORT_2:
            case Opcode.GETIMPORT_3:
                sb.Append(Reg(inst.A, p)).Append(arrow).Append(p.Closure).Append("Import[").Append(inst.D).Append(']').Append(p.Reset); break;
            case Opcode.GETGLOBAL:
                sb.Append(Reg(inst.A, p)).Append(arrow).Append(p.Closure).Append("_G[").Append(KRef(inst.D - 1, module, p, g)).Append(p.Closure).Append(']').Append(p.Reset); break;
            case Opcode.SETGLOBAL:
                sb.Append(p.Closure).Append("_G[").Append(KRef(inst.D - 1, module, p, g)).Append(p.Closure).Append(']').Append(p.Reset).Append(arrow).Append(Reg(inst.A, p)); break;
            case Opcode.GETUPVAL:
                sb.Append(Reg(inst.A, p)).Append(arrow).Append(p.Closure).Append("upv[").Append(inst.B).Append(']').Append(p.Reset); break;
            case Opcode.SETUPVAL:
                sb.Append(p.Closure).Append("upv[").Append(inst.B).Append(']').Append(p.Reset).Append(arrow).Append(Reg(inst.A, p)); break;

            case Opcode.GETTABLE:
                sb.Append(Reg(inst.A, p)).Append(arrow).Append(Reg(inst.B, p)).Append('[').Append(Reg(inst.C, p)).Append(']'); break;
            case Opcode.SETTABLE:
                sb.Append(Reg(inst.B, p)).Append('[').Append(Reg(inst.C, p)).Append(']').Append(arrow).Append(Reg(inst.A, p)); break;
            case Opcode.GETTABLEKS:
            case Opcode.SETTABLEKS:
            case Opcode.NAMECALL:
                sb.Append(Reg(inst.A, p)).Append(' ').Append(p.Closure).Append("<ks>").Append(p.Reset).Append(' ').Append(Reg(inst.B, p)); break;
            case Opcode.GETTABLEN:
                sb.Append(Reg(inst.A, p)).Append(arrow).Append(Reg(inst.B, p)).Append('[').Append(p.Arith).Append(inst.C).Append(p.Reset).Append(']'); break;
            case Opcode.SETTABLEN:
                sb.Append(Reg(inst.B, p)).Append('[').Append(p.Arith).Append(inst.C).Append(p.Reset).Append(']').Append(arrow).Append(Reg(inst.A, p)); break;

            case Opcode.ADD: case Opcode.SUB: case Opcode.MUL:
            case Opcode.DIV: case Opcode.MOD: case Opcode.POW:
            case Opcode.IDIV:
            {
                var sym = op switch
                {
                    Opcode.ADD => "+", Opcode.SUB => "-", Opcode.MUL => "*",
                    Opcode.DIV => "/", Opcode.MOD => "%", Opcode.POW => "^",
                    Opcode.IDIV => "//", _ => "?"
                };
                sb.Append(Reg(inst.A, p)).Append(arrow).Append(Reg(inst.B, p))
                  .Append(' ').Append(p.Arith).Append(sym).Append(p.Reset).Append(' ').Append(Reg(inst.C, p));
                break;
            }
            case Opcode.ADDK: case Opcode.SUBK: case Opcode.MULK:
            case Opcode.DIVK: case Opcode.MODK: case Opcode.POWK:
            case Opcode.IDIVK: case Opcode.ANDK: case Opcode.ORK:
            {
                var sym = op switch
                {
                    Opcode.ADDK => "+", Opcode.SUBK => "-", Opcode.MULK => "*",
                    Opcode.DIVK => "/", Opcode.MODK => "%", Opcode.POWK => "^",
                    Opcode.IDIVK => "//", Opcode.ANDK => "and", Opcode.ORK => "or",
                    _ => "?"
                };
                sb.Append(Reg(inst.A, p)).Append(arrow).Append(Reg(inst.B, p))
                  .Append(' ').Append(p.Arith).Append(sym).Append('K').Append(p.Reset).Append(' ').Append(KRef(inst.C - 1, module, p, g));
                break;
            }
            case Opcode.NOT: case Opcode.MINUS: case Opcode.LENGTH:
            {
                var sym = op switch
                {
                    Opcode.NOT => "not", Opcode.MINUS => "-", Opcode.LENGTH => "#", _ => "?"
                };
                sb.Append(Reg(inst.A, p)).Append(arrow).Append(p.Logic).Append(sym).Append(p.Reset).Append(' ').Append(Reg(inst.B, p));
                break;
            }
            case Opcode.CONCAT:
                sb.Append(Reg(inst.A, p)).Append(arrow).Append("concat(").Append(Reg(inst.B, p)).Append("..").Append(Reg(inst.C, p)).Append(')'); break;

            case Opcode.JUMP: case Opcode.JUMPBACK: case Opcode.JUMPX:
                sb.Append(p.Jump).Append("goto").Append(p.Reset); break;
            case Opcode.JUMPIF:
                sb.Append("if ").Append(Reg(inst.A, p)).Append(' ').Append(p.Jump).Append("goto").Append(p.Reset); break;
            case Opcode.JUMPIFNOT:
                sb.Append("if not ").Append(Reg(inst.A, p)).Append(' ').Append(p.Jump).Append("goto").Append(p.Reset); break;
            case Opcode.JUMPIFEQ: case Opcode.JUMPIFLE: case Opcode.JUMPIFLT:
            case Opcode.JUMPIFNOTEQ: case Opcode.JUMPIFNOTLE: case Opcode.JUMPIFNOTLT:
            {
                var sym = op switch
                {
                    Opcode.JUMPIFEQ => "==", Opcode.JUMPIFLE => "<=", Opcode.JUMPIFLT => "<",
                    Opcode.JUMPIFNOTEQ => "~=", Opcode.JUMPIFNOTLE => ">", Opcode.JUMPIFNOTLT => ">=",
                    _ => "?"
                };
                sb.Append("if ").Append(Reg(inst.A, p)).Append(' ').Append(p.Arith).Append(sym).Append(p.Reset)
                  .Append(" aux ").Append(p.Jump).Append("goto").Append(p.Reset);
                break;
            }

            case Opcode.CALL: case Opcode.CALL_MULTPARAMS:
            case Opcode.CALL_MULTRETURN: case Opcode.CALL_MULTRET:
            case Opcode.TAILCALL: case Opcode.FASTCALL:
            case Opcode.FASTCALL1: case Opcode.FASTCALL2: case Opcode.FASTCALL2K:
                sb.Append(p.Call).Append(Reg(inst.A, p)).Append(p.Call).Append("(args=").Append(inst.B - 1)
                  .Append(", ret=").Append(inst.C - 1).Append(')').Append(p.Reset);
                break;
            case Opcode.RETURN: case Opcode.RETURN_MULTRET:
                sb.Append(p.Ret).Append("return ").Append(Reg(inst.A, p)).Append(p.Ret)
                  .Append(", b=").Append(inst.B).Append(p.Reset);
                break;

            case Opcode.NEWTABLE: case Opcode.DUPTABLE:
                sb.Append(p.TblFor).Append("table ").Append(Reg(inst.A, p)).Append(p.Reset)
                  .Append(p.Comment).Append(" (sz=").Append(inst.B).Append(", aux=").Append(inst.D).Append(')').Append(p.Reset);
                break;
            case Opcode.SETLIST: case Opcode.SETLIST_MULTRET:
                sb.Append(p.TblFor).Append("setlist ").Append(Reg(inst.A, p)).Append(p.TblFor)
                  .Append(arrow).Append("regs[").Append(inst.B).Append("..").Append(inst.B + inst.C - 1).Append(']').Append(p.Reset);
                break;
            case Opcode.FORNPREP: case Opcode.FORNLOOP:
            case Opcode.FORGLOOP: case Opcode.FORGLOOP_DEFAULT: case Opcode.FORGLOOP_GENERIC:
            case Opcode.FORGPREP: case Opcode.FORGPREP_INEXT: case Opcode.FORGPREP_NEXT:
            case Opcode.FORGPREP_FUNCTION: case Opcode.FORGPREP_END:
                sb.Append(p.TblFor).Append("for ").Append(Reg(inst.A, p)).Append(p.Reset); break;

            case Opcode.NEWCLOSURE: case Opcode.NEWCLOSURENOUPS:
                sb.Append(Reg(inst.A, p)).Append(arrow).Append(p.Closure).Append("closure(proto[").Append(inst.D - 1).Append("])").Append(p.Reset); break;

            case Opcode.GETVARARGS:
                sb.Append(Reg(inst.A, p)).Append(arrow).Append(p.Closure).Append("...").Append(p.Reset);
                if (inst.B > 0) sb.Append(p.Comment).Append(" (b=").Append(inst.B).Append(')').Append(p.Reset);
                break;
            case Opcode.PREPVARARGS:
                sb.Append(p.Closure).Append("prep ...").Append(p.Reset).Append(p.Comment).Append(" (params=").Append(inst.A).Append(')').Append(p.Reset);
                break;

            case Opcode.DECODESTRINGS:
                sb.Append(p.Sec).Append(g.SecBadge).Append(" decode all ").Append(g.Xor).Append(" 0x").Append(inst.A.ToString("X2")).Append(p.Reset);
                break;
            case Opcode.SUPEROP:
                sb.Append(p.Sec).Append(g.SecBadge).Append(" superop").Append(p.Reset); break;
            case Opcode.POLYMORPHIC:
                sb.Append(p.Sec).Append(g.SecBadge).Append(" polymorphic next").Append(p.Reset); break;

            case Opcode.NOP: case Opcode.BREAK: case Opcode.COVERAGE:
            case Opcode.CAPTURE: case Opcode.DEPRECATED_NEXT:
            case Opcode.SUBRK: case Opcode.DIVRK: case Opcode.FASTCALL3:
                sb.Append(p.Dim).Append("(nop)").Append(p.Reset); break;

            default:
                sb.Append(p.Warn).Append("A=").Append(inst.A).Append(" B=").Append(inst.B)
                  .Append(" C=").Append(inst.C).Append(" D=").Append(inst.D).Append(p.Reset);
                break;
        }

        return sb.ToString();
    }

    private static string Reg(int n, Palette p) => $"{p.Load}r{n}{p.Reset}";

    private static string KRef(int idx, Module module, Palette p, Glyphs g)
    {
        if (idx < 0 || idx >= module.Constants.Count)
            return $"{p.Closure}K[{idx}]{p.Reset}";
        var (_, preview) = DescribeConstant(module.Constants[idx]);
        if (preview.Length > 22) preview = preview.Substring(0, 20) + g.Ellipsis;
        return $"{p.Closure}K[{idx}]{p.Reset} {p.Comment}{g.LBrack}{preview}{g.RBrack}{p.Reset}";
    }

    private static (string typeLabel, string preview) DescribeConstant(Constant c)
    {
        switch (c)
        {
            case LuaNil: return ("Nil", "nil");
            case LuaTrue: return ("Boolean", "true");
            case LuaFalse: return ("Boolean", "false");
            case LuaDouble d: return ("Number", d.Value.ToString("G"));
            case LuaString s: return ("String", "\"" + SafePreview(s.Value) + "\"");
            case LuaEncryptedString e: return ("EncStr", "<enc " + SafePreview(e.Value) + ">");
            default: return (c.Type ?? "?", c.ToString() ?? "?");
        }
    }

    private static string SafePreview(byte[] bytes)
    {
        const int max = 32;
        var n = Math.Min(bytes.Length, max);
        var sb = new StringBuilder(n);
        for (var i = 0; i < n; i++)
        {
            var b = bytes[i];
            if (b >= 32 && b < 127) sb.Append((char)b);
            else if (b == (byte)'\n') sb.Append("\\n");
            else if (b == (byte)'\t') sb.Append("\\t");
            else sb.Append("\\x").Append(b.ToString("X2"));
        }
        if (bytes.Length > max) sb.Append("...");
        return sb.ToString();
    }

    private static bool IsImportOpcode(Opcode op) =>
        op is Opcode.GETIMPORT or Opcode.GETIMPORT_1
            or Opcode.GETIMPORT_2 or Opcode.GETIMPORT_3;

    private static string? DecodeImport(uint packed, Module module)
    {
        var count = (int)(packed >> 30);
        if (count <= 0 || count > 3) return null;

        var ids = new int[3];
        ids[0] = count > 0 ? (int)((packed >> 20) & 1023) : -1;
        ids[1] = count > 1 ? (int)((packed >> 10) & 1023) : -1;
        ids[2] = count > 2 ? (int)(packed & 1023) : -1;

        var parts = new List<string>();
        for (var i = 0; i < count; i++)
        {
            var idx = ids[i];
            if (idx < 0 || idx >= module.Constants.Count) return null;
            if (module.Constants[idx] is LuaString ls) parts.Add(SafePreview(ls.Value));
            else return null;
        }

        return parts.Count switch
        {
            1 => parts[0],
            2 => parts[0] + "." + parts[1],
            3 => parts[0] + "." + parts[1] + "." + parts[2],
            _ => null
        };
    }

    private static string BuildParamList(Prototype proto)
    {
        if (proto.ParameterCount is not { } pc) return "...";
        var parts = new List<string>();
        for (var i = 0; i < pc; i++) parts.Add("p" + i);
        parts.Add("...");
        return string.Join(", ", parts);
    }

    private static string ColorForOpcode(Opcode op, Palette p)
    {
        return op switch
        {

            Opcode.LOADNIL or Opcode.LOADB or Opcode.LOADN or Opcode.LOADK or Opcode.LOADKX
            or Opcode.LOADB_TRUE or Opcode.LOADB_FALSE
            or Opcode.JUMPLOADB or Opcode.JUMPLOADB_TRUE or Opcode.JUMPLOADB_FALSE
            or Opcode.MOVE
            or Opcode.GETGLOBAL or Opcode.SETGLOBAL
            or Opcode.GETUPVAL or Opcode.SETUPVAL or Opcode.CLOSEUPVALS
            or Opcode.GETIMPORT or Opcode.GETIMPORT_1 or Opcode.GETIMPORT_2 or Opcode.GETIMPORT_3
                => p.Load,

            Opcode.ADD or Opcode.SUB or Opcode.MUL or Opcode.DIV or Opcode.MOD or Opcode.POW or Opcode.IDIV
            or Opcode.ADDK or Opcode.SUBK or Opcode.MULK or Opcode.DIVK or Opcode.MODK or Opcode.POWK or Opcode.IDIVK
            or Opcode.NOT or Opcode.MINUS or Opcode.LENGTH or Opcode.CONCAT
            or Opcode.CONCAT_SINGULAR or Opcode.CONCAT_BIG
                => p.Arith,

            Opcode.AND or Opcode.OR or Opcode.ANDK or Opcode.ORK => p.Logic,

            Opcode.JUMP or Opcode.JUMPBACK or Opcode.JUMPX
            or Opcode.JUMPIF or Opcode.JUMPIFNOT
            or Opcode.JUMPIFEQ or Opcode.JUMPIFLE or Opcode.JUMPIFLT
            or Opcode.JUMPIFNOTEQ or Opcode.JUMPIFNOTLE or Opcode.JUMPIFNOTLT
            or Opcode.JUMPXEQKNIL or Opcode.JUMPXEQKB or Opcode.JUMPXEQKN or Opcode.JUMPXEQKS
            or Opcode.JUMPXEQKNIL_0 or Opcode.JUMPXEQKNIL_1
            or Opcode.JUMPXEQKB_0_0 or Opcode.JUMPXEQKB_0_1
            or Opcode.JUMPXEQKB_1_0 or Opcode.JUMPXEQKB_1_1
            or Opcode.JUMPXEQKN_0 or Opcode.JUMPXEQKN_1
            or Opcode.JUMPXEQKS_0 or Opcode.JUMPXEQKS_1
            or Opcode.JUMPTARGET
                => p.Jump,

            Opcode.CALL or Opcode.NAMECALL or Opcode.TAILCALL
            or Opcode.CALL_MULTPARAMS or Opcode.CALL_MULTRETURN or Opcode.CALL_MULTRET
            or Opcode.FASTCALL or Opcode.FASTCALL1 or Opcode.FASTCALL2 or Opcode.FASTCALL2K or Opcode.FASTCALL3
                => p.Call,

            Opcode.RETURN or Opcode.RETURN_MULTRET => p.Ret,

            Opcode.NEWTABLE or Opcode.DUPTABLE or Opcode.SETLIST or Opcode.SETLIST_MULTRET
            or Opcode.GETTABLE or Opcode.SETTABLE or Opcode.GETTABLEKS or Opcode.SETTABLEKS
            or Opcode.GETTABLEN or Opcode.SETTABLEN
            or Opcode.FORNPREP or Opcode.FORNLOOP or Opcode.FORGLOOP or Opcode.FORGLOOP_DEFAULT
            or Opcode.FORGLOOP_GENERIC or Opcode.FORGPREP or Opcode.FORGPREP_NEXT
            or Opcode.FORGPREP_INEXT or Opcode.FORGPREP_FUNCTION or Opcode.FORGPREP_END
                => p.TblFor,

            Opcode.NEWCLOSURE or Opcode.NEWCLOSURENOUPS or Opcode.CAPTURE
            or Opcode.GETVARARGS or Opcode.PREPVARARGS or Opcode.GETSTACK
            or Opcode.GETENV or Opcode.GETUPVALS
                => p.Closure,

            _ => p.Reset,
        };
    }

    [GeneratedRegex("\u001b\\[[0-9;]*m", RegexOptions.Compiled)]
    private static partial Regex MyRegex();
}