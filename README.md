# RPGFramework.ModuleRouter

The default router between the RPG Framework's modules. A module finishing tells Core what happened; Core asks the
game's `IModuleRouter` what follows, and carries it out. This package's `DefaultModuleRouter` holds the framework's own
routes, and a game with routes of its own hands it what it does not route.

Requires Unity 6000.7 or newer, RPGFramework.Core, RPGFramework.Audio and the Core, Field, Menu, Battle and Debug Room
shared types — and none of the modules themselves, so they stay isolated: the router sits above them, as the game's
installer does.

---

## Installation

Add these lines to the `dependencies` in your project's `Packages/manifest.json`: the router's own line, and one for
every framework package it uses, each at its release. Unity's Package Manager fetches a git package's dependencies only
from a registry, never from their repositories, so they must be listed too. If another package's list has already added
a line, it is the same line. The Input System, Unity.Mathematics and Burst come with Unity and need no line.

```json
"com.rpgframework.audio": "https://github.com/KandyMan1990/RPGFramework.Audio.git#v8.2.0",
"com.rpgframework.battle.sharedtypes": "https://github.com/KandyMan1990/RPGFramework.Battle.SharedTypes.git#v0.3.1",
"com.rpgframework.core": "https://github.com/KandyMan1990/RPGFramework.Core.git#v0.12.0",
"com.rpgframework.core.sharedtypes": "https://github.com/KandyMan1990/RPGFramework.Core.SharedTypes.git#v0.4.0",
"com.rpgframework.debugroom.sharedtypes": "https://github.com/KandyMan1990/RPGFramework.DebugRoom.SharedTypes.git#v0.2.1",
"com.rpgframework.di": "https://github.com/KandyMan1990/RPGFramework.DI.git#v7.1.0",
"com.rpgframework.field.sharedtypes": "https://github.com/KandyMan1990/RPGFramework.Field.SharedTypes.git#v0.4.1",
"com.rpgframework.hashing": "https://github.com/KandyMan1990/RPGFramework.Hashing.git#v3.0.0",
"com.rpgframework.localisation": "https://github.com/KandyMan1990/RPGFramework.Localisation.git#v4.2.1",
"com.rpgframework.menu.sharedtypes": "https://github.com/KandyMan1990/RPGFramework.Menu.SharedTypes.git#v0.7.0",
"com.rpgframework.modulerouter": "https://github.com/KandyMan1990/RPGFramework.ModuleRouter.git#v0.4.0"
```

---

## The routes

| From | What happened | What follows |
| --- | --- | --- |
| Field | `FieldOutcomes.OPEN_MENU` | the menu opens over the field, which stays loaded and frozen |
| Menu | `MenuOutcomes.CLOSED` | the menu closes, and whatever it opened over resumes |
| Field | `FieldOutcomes.START_BATTLE` | the battle takes the field's place, after the music is handed over (below) |
| Menu | `MenuOutcomes.START_BATTLE` | the battle takes the place of the menu and the field under it, as from the field: an item's effect stored the `BattleArgs` |
| Battle | `BattleOutcomes.FINISHED`, won or escaped | the field it took the place of comes back, carrying on from where it was |
| Battle | `BattleOutcomes.FINISHED`, lost or out of time | the game-over field — `IGameOverFieldStore`'s — entered afresh, unless the battle mode allows it (below), when the field comes back as after a win |
| Field | `FieldOutcomes.GAME_OVER` | everything is cleared, and the menu is entered at its title, `MenuIds.Begin` |
| Menu | `MenuOutcomes.PLAYTHROUGH` | everything is cleared, and the playthrough's module — `ICurrentModuleStore` — is entered afresh |

Any other outcome throws in the editor, naming the module and the outcome, so a route nobody wrote is found on its first use. A player takes each module's last route instead — a battle finishing, a game over, a battle from the menu — as only a game's own router handing on something the framework never reports could reach it.

Nothing comes between a battle and the place it returns to — no naming or tutorial screen. After a game over the title is the only way on: the battle cannot be tried again, nor play carried on from a
checkpoint.

**The debug room's routes**, compiled only with `ENABLE_RPG_FRAMEWORK_DEBUG` (the Debug Room package), take Core's own
transitions and add nothing to your config:

| From | What happened | What follows |
| --- | --- | --- |
| Menu | `DebugMenuOutcomes.DEBUG_ROOM` | the music stops, and the room replaces the menu |
| Field | `DebugFieldOutcomes.DEBUG_ROOM` | the music stops, and everything is cleared and the room entered, the playthrough carrying on |
| Debug room | `DebugRoomOutcomes.CLOSED` | the menu replaces the room, at its title |
| Debug room | `DebugRoomOutcomes.FIELD` | everything is cleared and the field is entered afresh, as a playthrough begins |
| Debug room | `DebugRoomOutcomes.BATTLE` | the battle takes the room's place, as from the field, and comes back to it |
| Debug room | `DebugRoomOutcomes.SCENARIO` | everything is cleared and the module the scenario was saved in entered afresh, as a playthrough begins |

**The music as a battle begins.** While the field is still on screen, the router pauses the music playing and starts
the battle music — `IBattleMusicStore`'s, the track every battle plays until a script sets another, or none if it is
zero. The paused song goes in Core's `IPausedMusicStore`, and the field resumes it as the battle returns to it. A
battle with `BattleFlags.USE_CURRENT_MUSIC` leaves the music playing, and nothing is paused.

**Losing a battle.** Whether a defeat, or a countdown running out, ends the game is the battle mode's to say —
`IBattleModeStore`, a saved setting a script changes — through `BattleFlags.DISABLE_GAME_OVER_ON_DEFEAT` and
`DISABLE_GAME_OVER_ON_TIME_OUT`, read after every battle; one battle's own flags never decide it. When a countdown ran
out in a battle, the router takes it off the screen (`ICountdownStore`), whether play carries on or not. How the battle ended is
`IBattleCompleteStateStore`'s, which the field's scripts read too.

**Transitions and the music on the way out are yours to set.** Bind a **Module Router Config** (Create > RPG
Framework > Module Router Config, or Core's Game Data window, its System tab) as `IModuleRouterConfig`. For each route — the menu opening and closing, a battle
starting and ending, a defeat, a game over, a playthrough — it holds the transition that covers the screen and the one
that reveals it, either left empty for your Transition Config's defaults, and whether the music fades out as the cover
starts: not at all, over the cover, or over seconds of its own, which can run on past the reveal. Core carries the
transitions out; the router fades the music, asking Core's `ITransitionService` how long the cover takes. **A battle may name
its own cover** — a field script's `START_BATTLE` names one — and it is used over the route's, which is how a boss
battle gets its own.

## Using it

Bind the router in your global installer. With no modules of your own, bind the default as it is:

```csharp
container.BindSingleton<IModuleRouter, DefaultModuleRouter>();
```

A game with modules of its own — a splash screen, say — writes a small router of its own that takes the default as
**`IDefaultModuleRouter`**, routes its own outcomes and hands it the rest:

```csharp
container.BindSingleton<IDefaultModuleRouter, DefaultModuleRouter>();
container.BindSingleton<IModuleRouter, GameModuleRouter>();
```

```csharp
public sealed class GameModuleRouter : IModuleRouter
{
    private readonly IDefaultModuleRouter m_Default;

    public GameModuleRouter(IDefaultModuleRouter defaultRouter)
    {
        m_Default = defaultRouter;
    }

    ModuleChange IModuleRouter.Route(byte moduleId, byte outcome)
    {
        if (moduleId == SplashScreenConstants.MODULE_ID)
        {
            return ModuleChange.Clear(MenuConstants.MODULE_ID);
        }

        if (moduleId == TownConstants.MODULE_ID && outcome == TownOutcomes.START_BATTLE)
        {
            return m_Default.StartBattle();
        }

        return m_Default.Route(moduleId, outcome);
    }
}
```

**A battle from a module of your own** goes through `StartBattle`, as the field's does: store the `BattleArgs` first,
and the music is handed over, the battle's own cover used, and the battle comes back, as it ends, to the place the
player is in — Core's `ICurrentModuleStore`, which a module that is a place writes on entering. The battle is a
`Clear`, so every module loaded ends with it: a module of yours open over the place, as the menu is, ends with the
place, which the battle enters again with `ModuleEntries.RETURN`.

A route answers with a `ModuleChange`:

- **`Over`** opens a module over the one on top, which is suspended and stays loaded;
- **`Close`** closes the top, and resumes the one under it;
- **`Replace`** exits the top and enters another in its place;
- **`Clear`** exits them all and enters another alone.

Each takes how the module is entered, `ModuleEntries.NEW` unless it is returning to a module a battle replaced, with
`ModuleEntries.RETURN`. `WithTransitions` names the transitions that cover and reveal it, by the hash of their names in
your transition database (`TransitionAsset.NameHash`).

## Tests

The tests are in `Tests/Editor`, on Unity's Test Framework. They compile only in a project that lists the package as
testable: add it to `testables` in `Packages/manifest.json`,

```json
"testables": [
  "com.rpgframework.modulerouter"
]
```

then open **Window › General › Test Runner** and run the **EditMode** tests.
