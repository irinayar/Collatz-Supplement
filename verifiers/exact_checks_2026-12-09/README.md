# Exact checks added 9 December 2026

Programs written to check the numerical and exact-arithmetic statements of the Collatz research notes between 25 November and 9 December 2026 (the earlier ones are in `../exact_checks_2026-11-25` ... `../exact_checks_2026-11-27`, the `../*` folders and `scripts/claude_csharp_programs.zip`). Every program is the one that was run by its author; none has been re-run by a second party. The manuscripts, research notes and audit reports are not part of this repository.

## Contents

| Path | Contents |
|---|---|
| `csharp/` | 469 C# programs (`*.cs`, one per check), 3 PowerShell scripts (`*.ps1`), `replay_fraction_type.cs` (an exact-fraction type some of them use) and `run_class.cs` (a runner for the class-library programs) |
| `python/` | 28 Python scripts of the late-November to December checks with their outputs (`*.txt`), the layer table `table.csv`, and `verify.py` (the coefficient and capacity module of the residual-layer enumeration, imported by several scripts) |
| `template.csproj` | project file for building one program |`n| `COMPILE_AUDIT.csv` | result of compiling every C# program (see below) |
| `PROGRAM_INDEX.md` | each program with the first line of its own description |
| `MANIFEST_SHA256.txt` | SHA-256 of every file in this folder |

## How to build and run

Programs need the .NET SDK (8 or 9). Create an empty folder with the supplied `template.csproj`, copy the chosen file there as `Program.cs` and run `dotnet run -c Release`. A program that has no `Main` of its own (a static class with public static methods; the column *Build* of `COMPILE_AUDIT.csv` says *class library*) is started by `run_class.cs`: copy that file as `Program.cs` next to the class file and run `dotnet run -c Release -- ClassName` to list its methods, or `dotnet run -c Release -- ClassName Method arguments` to call one. Programs that take arguments say so in their first comment lines. Programs that use exact fractions are compiled together with `replay_fraction_type.cs`. Python scripts: `python script.py [folder-with-verify.py]` (Python 3, standard library only); a script that imports `verify` takes the folder of `verify.py` as its first argument.

## Audit of 9 December 2026

* **Compilation.** All 469 C# programs in `csharp/` compile with the .NET 9 SDK, each file separately (277 as programs with their own `Main`, 192 as class libraries, 8 of those together with `replay_fraction_type.cs`); the 3 PowerShell scripts parse; the outcome of every file is in `COMPILE_AUDIT.csv`. Compiling does not mean running: the programs were run by their author as stated above. Four saved files that held two programs each were split into `*_part1.cs` and `*_part2.cs`.
* **Python regression.** The Python scripts of `python/` that have a stored output were run again (Python 3.13, `-I`): every output line reproduced exactly except lines that print run times and the byte-order mark at the start of some stored files. `replay_k695_k696.txt` is the output of the C# program `k695_k696_replay.cs` (a first Python version needed numpy and is not published).
* **Private paths.** Absolute paths of the author's machine were removed from the six programs that had them (inputs are read from the working directory), and titles of internal notes were removed from comments.
* **Lean.** See `../../lean/AUDIT_2026-12-09.md`.

Status words: *run by its author* means the output was produced by the program as listed; it does not mean independently reproduced.