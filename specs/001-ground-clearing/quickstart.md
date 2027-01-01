# Quickstart: checking ground clearing

## Build and run the tests

1. In `Source/`: `dotnet build`. Builds the mod and copies it to the game's `Mods` folder.
2. `dotnet run --project Tests/Rules -c Release`. The rules, in seconds, without the game.
3. The studio's `run-tests.ps1 -Mod Groundskeeper`, with `-Filter` for one feature file. In the game.

## By hand, in a test colony with dev mode on

| # | Do this | You should see |
|---|---|---|
| 1 | Architect, Zone: "Expand ground clearing", drag over grass, trees and an anima tree | The ground turns lime-yellow. Select another button: the color goes |
| 2 | Let a colonist with Plant cut work | Everything goes except the anima tree and its grass. Stumps go too |
| 3 | Options, Groundskeeper: tick a plant that stands in the area | It stays, even if a colonist was on the way to it |
| 4 | Put rock chunks in the area, without a stockpile for them | They end up just outside the area and stay there |
| 5 | Make a stockpile for chunks and put down more | They go to the stockpile |
| 6 | Add snow with dev mode | It is cleared in the area and stays outside it |
| 7 | Turn on "Keep the area clean" and spawn blood outside the home area, in and next to the marked area | Only the blood in the marked area is cleaned up |
| 8 | Save, reload | The area is the same and the work goes on |

What each step proves is in the acceptance scenarios in [spec.md](./spec.md). The layout of the options is in [contracts/options-window.md](./contracts/options-window.md).
