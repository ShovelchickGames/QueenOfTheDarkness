<!-- 261204_code -->
<!-- 261204_documentation -->

# 018: A deck of cards on the player's side

- **Date:** 2026-12-04
- **Status:** Done in code and tests; not yet checked on screen
- **Area:** rendering, data

## The goal

The owner asked for a "Deck" at the spot they marked with a pink outline in a screenshot: right of the player's portrait and name, below the life counter's level, left of the row of slots, about the size of a card. It should look like a deck of cards.

## What we did

- **Place:** `layout.deck` in `GameBoard.json` (76 by 106 design pixels, 9 units left of the first slot, its top 236 units under the top of the player's slots). The numbers were read from the screenshot against the slot row, so it sits where the outline was.
- **Look:** a pile of face-down card backs, each under the one above shifted 2 units up and to the left, with up to 5 layers (a deck of fewer cards shows fewer). The top card has an outline, an inner border and a round emblem holding the number of cards left. An empty deck shows a dashed outline like an empty slot. `style.deck` holds the colours and sizes.
- **Reading used:** the player's deck only; the opponent has no deck on the board. There is no card-back image yet, so the back is drawn from the board's own colours; an image can replace it later.

## Verification

Build 0 warnings; tests pass. **Not verified:** on screen, including that the pile clears the name, the title and the hand's sort button.

## What's next

The owner's check.
