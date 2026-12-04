<!-- 261204_code -->
<!-- 261204_documentation -->

# 007: The player's side of the board is 5% larger

- **Date:** 2026-12-04
- **Status:** Done in data and tests; not yet checked on screen
- **Area:** rendering, data

## The goal

The owner asked for the player's side of the board to be 5% larger.

## What we did

- **Reading used:** the player's half gets 5% more of the board's height. It had 55%; it now has 57.75%, so `opponentFraction` in `GameBoard.json` went from 0.45 to 0.4225 (the opponent's half shrinks to match). Cards, slots and the hand keep their sizes.
- The dividing line, both portraits, the phase strip and the End Turn button move up with it; the player's row of slots keeps the clearance from chapter 005.

## Second step: 3% more, then reverted

The owner asked for 3% more on top (`opponentFraction` 0.4052), then asked to revert that step. The value is back at 0.4225.

## Verification

Build and tests pass. **Not verified:** on screen, including whether the opponent's row, the portraits and the phase strip still look right at the higher line.

## What's next

The owner's check. If they meant bigger cards or slots instead, that is a different change.
