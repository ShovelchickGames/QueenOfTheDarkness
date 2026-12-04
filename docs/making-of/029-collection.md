<!-- 261204_code -->
<!-- 261204_documentation -->

# 029: A Collection button and screen

- **Date:** 2026-12-04
- **Status:** Done; not yet checked on screen
- **Area:** code and data

## The goal

The owner asked for a "Collection" button on the title screen that opens a view of all the cards in a set, with more to come later.

## What we did

- **Button:** under Play on the title screen, black with white Veilthorn Display words like Play (`collectionButton` in `Game/TitleScreen/TitleScreen.json`). The two sit together in the space under the title, so Play moves up a little to make room and both shrink if the window is short. Like Play, it appears after the title's pause, or at once on a click.
- **Screen:** `CollectionScene` (`src/Scenes/CollectionScene.cs`), settings in `Game/Collection/Collection.json`. It shows one set at a time, 6 by 2 cards a page, drawn in the game's own card frame with art. Buttons: Previous set / Next set (they go round), Previous page / Next page, and Back. A click on a card enlarges it; a click or Esc closes it. Esc with nothing enlarged, or Back, returns to the title, which shows its buttons at once and does not replay its sound. It stays in the fixed starting window like the title.
- `GameData.LoadSetFiles` lists the sets with their names and cards, in folder order. One test checks the sets, the Collection settings and the button's data (116 pass).

## Verification

Build clean, 116 tests pass. **Not verified:** on screen, since the window could not be captured here: whether the two title buttons fit and look right, and the card grid and enlarged card.

## What's next

The owner's check, and the later Collection features.
