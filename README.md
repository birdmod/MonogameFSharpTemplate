How to get all of this working
==============================

dotnet new console --language F# -n monogame-fsharp
dotnet new tool-manifest
dotnet tool install paket 
dotnet paket add FSharp.Core --project .\monogame-fsharp\monogame-fsharp.fsproj
dotnet paket add MonoGame.Framework.DesktopGL --project .\monogame-fsharp\monogame-fsharp.fsproj
dotnet new sln --name monogame-fsharp
dotnet sln add .\monogame-fsharp\

https://github.com/MonoGame/MonoGame/blob/develop/Documentation/articles/migrate_38.md
