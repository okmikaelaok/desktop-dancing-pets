# Third-party notices

## CSharpier

[Desktop Dancing Pets uses CSharpier 1.4.3](scripts/format.ps1) to format C# source files. The [NuGet package](https://www.nuget.org/packages/CSharpier/1.4.3) identifies the license as [MIT](https://licenses.nuget.org/MIT).

The formatting script downloads CSharpier into the local `.tools/` folder. The [build script](scripts/build.ps1) does not bundle it with the desktop app.
