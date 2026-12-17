
# Ironbrew3

### Advanced Luau Obfuscation

Ironbrew3 is an advanced obfuscation solution designed to protect Luau scripts through multiple layers of security. Built with a focus on reliability, resilience, and script protection, Ironbrew3 makes reverse engineering and unauthorized analysis significantly more challenging.

### Overview

Ironbrew3 transforms source scripts into a proprietary bytecode format, incorporating multiple layers of obfuscation and protection throughout the compilation process.

Following compilation, Ironbrew3 generates a dedicated Lua-based virtual machine tailored specifically to the individual script. This architecture introduces additional complexity for anyone attempting to analyze, understand, or reconstruct the original source code.

The multi-layered approach ensures that compromising a single protection mechanism does not necessarily compromise the entire obfuscation process.

## Requirements

Before using Ironbrew3, ensure the following dependencies are installed:

| Dependency| Version |
|--|--|
| [.NET Runtime](https://dotnet.microsoft.com/en-us/download/dotnet/9.0) | 9.0.23 |
| [Luau Binaries](https://github.com/luau-lang/luau/releases?page=7#release-0.685) | 0.685 |
| [Loretta ](https://github.com/LorettaDevs/Loretta) | Latest (0.2.14-nightly.5+) |

**Note:** Luau binaries must be accessible through your system's `PATH` environment variable.
Loretta can be installed from a normal IDE using NuGet, if it is not auto installed.

## Getting Started

### Building from Source

1.  Clone or download the repository.
    
2.  Open the solution in your preferred .NET IDE.
    
3.  Restore the required dependencies.
    
4.  Build the solution using your preferred configuration.
    

### Running Ironbrew3

Ironbrew3 can be executed through the CLI.

**Option 1: Using the CLI project**

Run `Ironbrew3.CLI` with your input script. A sample input file is available in the `Ironbrew3.CLI/tests` directory.

**Option 2: Using the compiled executable**

Run the compiled executable directly from your command prompt:
```
    >$ Ironbrew3.CLI.exe <input> <output>
```

## License

See the [LICENSE](LICENSE) file for licensing terms and conditions.

----------
[Discord Invite](https://discord.gg/wnB3Pmmxd7)

**Made by the Ironbrew3 Development Team**
