How was this repo created ?
===========================

1. `dotnet new console --language F# -n monogame-fsharp`
2. `dotnet new tool-manifest`
3. `dotnet tool install paket `
4. `dotnet paket add FSharp.Core --project .\monogame-fsharp\monogame-fsharp.fsproj`
5. `dotnet paket add MonoGame.Framework.DesktopGL --project .\monogame-fsharp\monogame-fsharp.fsproj`
6. `dotnet new sln --name monogame-fsharp`
7. `dotnet sln add .\monogame-fsharp\`
8. Follow steps [here](https://github.com/MonoGame/MonoGame/blob/develop/Documentation/articles/migrate_38.md) to get MGCB (MonoGame Content Builder)

What do to right after cloning ?
================================

`dotnet tool restore`

`dotnet paket restore`

`dotnet build`

How to launch the game ?
========================

`dotnet run monogame-fsharp\monogame-fsharp.fsproj`

How to run MGCB editor
========================

`dotnet mgcb-editor`