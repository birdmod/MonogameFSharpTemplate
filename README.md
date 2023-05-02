How to get all of this working
==============================

1. `dotnet new console --language F# -n monogame-fsharp`
2. `dotnet new tool-manifest`
3. `dotnet tool install paket `
4. `dotnet paket add FSharp.Core --project .\monogame-fsharp\monogame-fsharp.fsproj`
5. `dotnet paket add MonoGame.Framework.DesktopGL --project .\monogame-fsharp\monogame-fsharp.fsproj`
6. `dotnet new sln --name monogame-fsharp`
7. `dotnet sln add .\monogame-fsharp\`
8. `https://github.com/MonoGame/MonoGame/blob/develop/Documentation/articles/migrate_38.md`


How to run mgcb & editor
========================

`dotnet mgcb-editor`

How to launch the game ?
========================

`cd monogame-fsharp`

`dotnet run`