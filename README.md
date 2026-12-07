# Console Poker

The project now follows the ***Project Logic Structure***, to stay consistent and easy to navigate through development. 
The complete file and logic structure can be found in the [README](README.md) file, which also includes any further instructions for building and debugging the project.

### Bugs List
*Known bugs that have not been resolved yet:*
- probaly many, but I haven't checked yet


## TODO
- [x] Add .gitignore
- [ ] Scene system (Scene, GameObject, Renderer)
- [ ] Deck view
- [ ] Hand view
- [ ] Chips view
- [ ] Player view
- [ ] Basic poker round (dealing cards)
- [ ] Game loop with keyboard input
- [ ] Behaviours system (per-object update logic)
- [ ] Card dealing animation
- [ ] Card flip animation
- [ ] Current player highlight
- [ ] Player actions (fold, check, call, raise)
- [ ] Betting and pot
- [ ] Hand evaluation
- [ ] Bot opponent
- [ ] Start menu and settings screen
- [ ] Unit tests for game logic

## Using "ConsolePoker"
Build game
```
dotnet build
```
Runing the game
```
dotnet run --project ConsolePoker.App
```
Debuging
```
isn't implemented yet
```


## Project Logic Structure
```
ConsolePoker.App.Rendering
 │
 ├── Renderer
 │    ├── Canvas
 │    └── CurrentScene : Scene
 │         └── GameObjects : List<GameObject>
 │              └── GameObject
 │                   ├── Anchor + Offset
 │                   ├── Drawable : IDrawable
 │                   └── Behaviours : List<IBehaviour>
 │   
 ├── IDrawable
 │    ├── Rendering.Ui
 │    │    ├── Label (Text)
 │    │    └── Container (Children)
 │    └── Rendering.Views
 │         ├── CardView  → using Game.Card
 │         ├── DeckView  → using Game.Deck
 │         ├── ChipsView
 │         ├── HandView (List<Card>)
 │         └── PlayerView  → using Game.Player
 │   
 └── IBehaviour
      ├── MoveTo
      ├── Flip
      └── Highlight

ConsolePoker.Core.Game
 │
 ├── [Card, Deck]
 ├── Player
 ├── PlayerAction (Fold/Check/Call/Raise)
 ├── PokerGame
 ├── HandEvaluator
 └── Controllers
      ├── IPlayerController
      ├── HumanController
      └── BotController
```

## Project File Structure (not implemented yet)
```
ConsolePoker.sln
 │
 ├── ConsolePoker.Core/
 │     ├── ConsolePoker.Core.csproj
 │     ├── Cards/
 │     │    ├── Card.cs
 │     │    └── Deck.cs
 │     ├── Players/
 │     │    ├── Player.cs
 │     │    ├── PlayerAction.cs
 │     │    ├── IPlayerController.cs
 │     │    └── BotController.cs
 │     └── Rules/
 │          ├── PokerGame.cs
 │          └── HandEvaluator.cs
 │
 └── ConsolePoker.App/
      ├── ConsolePoker.App.csproj
      ├── Program.cs
      ├── Rendering/
      │    ├── Renderer.cs
      │    ├── Scene.cs
      │    ├── IDrawable.cs 
      │    ├── IBehaviour.cs
      │    ├── Ui/
      │    │    ├── Label.cs
      │    │    └── Container.cs
      │    └── Behaviours/
      │         ├── MoveTo.cs
      │         ├── Flip.cs
      │         └── Highlight.cs
      └── Views/
           ├── CardView.cs
           ├── DeckView.cs
           ├── HandView.cs
           ├── ChipsView.cs
           └── PlayerView.cs
```