Monogame F# template for Visual Studio Code

Heavily inspired from [this repo](https://github.com/romanov/monogame-fsharp). This simply goes further for VS Code AND has plumbing for MGCB done

How was this repo created ?
===========================

1. `dotnet new console --language F# -n monogame-fsharp`
2. `dotnet new tool-manifest`
3. `dotnet tool install paket `
4. `dotnet paket add FSharp.Core --project .\monogame-fsharp\monogame-fsharp.fsproj`
5. `dotnet paket add MonoGame.Framework.DesktopGL --project .\monogame-fsharp\monogame-fsharp.fsproj`
6. `dotnet new sln --name monogame-fsharp`
7. `dotnet sln add .\monogame-fsharp\`

8. Add boilerplate code from [here for basics](https://docs.monogame.net/articles/getting_started/3_understanding_the_code.html) and [here for content](https://docs.monogame.net/articles/getting_started/4_adding_content.html)

9. Follow steps [here](https://github.com/MonoGame/MonoGame/blob/develop/Documentation/articles/migrate_38.md) to get MGCB (MonoGame Content Builder)
10. `dotnet mgcb-editor` > File > New > Save file in `monogame-fsharp\Content\Content.mgcb`
11. Change "IntermediateDir" and "OutputDir" to "..\Content" so the generated assets files are generated directly in **Content** folder.

What do to right after cloning ?
================================

`dotnet tool restore`

`dotnet paket restore`

`dotnet mgcb-editor` > Open > "Content\Content.mgcb" > Build

`dotnet build`

then you can **launch the game**: `dotnet run --project monogame-fsharp\monogame-fsharp.fsproj`
