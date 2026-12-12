# uniqlines-cs
`uniqlines-cs` reads a local text file and prints each distinct line once in its original order.
## What it does
The .NET 8 console program compares complete lines exactly, preserving case, spaces, and the first blank line while dropping later identical lines. A final line without a newline is processed like any other line. It exits with code 0 on success, code 2 for an incorrect argument count, and code 1 when the file cannot be read.
## Quick start
```
dotnet build uniqlines-cs.csproj -c Release
```
```
dotnet run --project uniqlines-cs.csproj -c Release -- sample.txt
```
```
alpha
beta

gamma
```
The output contains the first occurrence of each exact line from the local input file. The program reads local files only.
## Tests
```
dotnet run --project tests/tests.csproj -c Release
```
.NET 8 base class library only, with no NuGet packages.
## Roadmap
Further work is tracked in [ROADMAP.md](ROADMAP.md), including adding a streaming output mode for large files.
