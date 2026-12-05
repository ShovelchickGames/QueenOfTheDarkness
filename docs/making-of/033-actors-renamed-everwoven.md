# 033 — "Actors" renamed "Everwoven"

The owner renamed the main characters of Vielloom from "Actors" to "Everwoven".

- The data folder `src/AppData/Actor/` is now `src/AppData/Everwoven/` (moved with `git mv`, so history follows). Character files and images keep their names.
- `Game/Pak.json`, `Match.json` and the tests point at `Everwoven/...`.
- Comments in `Settings.cs` and `SimpleOpponent.cs`, `src/AppData/README.md` and `docs/lore/Mob-Colors.md` say "Everwoven".
- Earlier making-of chapters are left as written; they describe the game as it was then.
- No type or class was called Actor, so no code names changed. Nothing the player sees showed the word.
