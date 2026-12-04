<!-- 261204_code -->
<!-- 261204_documentation -->

# 016: The sleep animation is centred in the card's text box

- **Date:** 2026-12-04
- **Status:** Done in code and tests; not yet checked on screen
- **Area:** rendering, data

## The goal

The owner asked for the "ZZzz" sleep animation to be centred in the card's text box, horizontally and vertically.

## What we did

- The animation used to be centred on the whole card. It is now centred on the middle of the rules box, whose edges are `rulesBox` in `Card/Frames.json` (frame units: 12 to 238 across, 250 to 338 down, read from the frame art; the notch for the numbers is part of the box's rectangle). The drift (the bobbing and the pop-in of each piece) is unchanged.
- **Reading used:** "text box" is the rules box at the bottom of the card, not the type bar.

## Verification

Build 0 warnings; 104 tests pass. **Not verified:** on screen.

## What's next

The owner's check. The pieces' own layout is centred on the animation's origin, so a nudge would be a change to `sleep.pieces` in `GameBoard.json`.
