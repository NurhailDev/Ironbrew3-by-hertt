// This file is a part of the Ironbrew3 obfuscation software, see LICENSE for details. 
namespace Ironbrew3.Core.Obfuscator.IR;

public record Local(
    StringRef Name,
    int StartPc,
    int EndPc,
    int Register
);

public record DebugInfo(
    int LineDefined,
    StringRef Name,
    List<Local> LocalList,
    List<StringRef> UpValueList
);