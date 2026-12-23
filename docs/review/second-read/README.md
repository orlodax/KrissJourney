# Second read: an independent check of the built chapters

Five Opus readers, each given adjacent chapters so the handovers were read together, re-read c12-c24 **as they stand at
`ce6867a`** against the Italian novel, walked every branch, and were told to distrust the agents that built the fixes.
Report only: no chapter was edited. All 163 quoted excerpts were machine-checked as exact substrings of the current
chapter JSON or the novel's text. Nothing was played on a real terminal; screen heights are computed from the JSON.

## Result

**No R1 finding in any chapter**: no wrong speaker, no wrong story, no broken path. All thirteen chapters are sound to
play, and every seam between chapters holds on every branch. 21 visible defects (R2) and 54 polish items (R3).

| File | Chapters | R1 | R2 | R3 |
|---|---|---|---|---|
| [c12-c14.md](c12-c14.md) | c12, c13, c14 | 0 | 5 | 8 |
| [c15-c16.md](c15-c16.md) | c15, c16 | 0 | 4 | 11 |
| [c17-c19.md](c17-c19.md) | c17, c18, c19 | 0 | 5 | 14 |
| [c20-c22.md](c20-c22.md) | c20, c21, c22 | 0 | 4 | 14 |
| [c23-c24.md](c23-c24.md) | c23, c24 | 0 | 3 | 7 |

## What the rebuild broke (regressions, R2)

- **Long screens where a removed reply used to clear the screen.** c19 node 4 (about 65 rows; the longest in c1-c11 is
  34), c19 node 22 (about 46), c20 node 15 (about 39). Fix: a few `break` flags.
- **c17 node 8:** `up` and `stairs` now belong to the action that abandons the door, and the engine keeps the last
  matching word typed, so `look up` sends the player down the slow track and its extra fight.
- **c13 node 14:** rewording Efeliah's line to fit the siege removed the only mention of a pursuit; c14 node 7 and c15
  node 3 still tell how that pursuit ended.
- **Math's "she is out of danger, a superficial burn"** was cut from c15 and is now said nowhere (found independently by
  two readers). The novel has it as the party enters the Projector room (c14).
- **c12 node 28:** Riff's despair now follows node 10's "Hope." with the line that turned him round removed.
- **c12/c13:** Smiurl volunteers "glittering with excitement", then says "I hate this plan" the next morning (the
  second line is the author's).
- **c15 node 45 vs c13 node 11:** the restored "almost a stroll" (the novel's) contradicts the game's two fights there.
- **c20 nodes 110-112 into 12:** the party reaches the hilltop, then "the trees thin out at last" again.
- **c22 node 17:** "this night" (literal "questa notte") said in daylight; it should be "last night".
- **c23 node 16:** a new screen break leaves "Saberinne plants something else" opening a cleared screen with Efeliah
  no longer named.
- **c19 -> c20:** c19 flies the minisub with a joypad and stick; c20 node 2 has Kriss "holding the wheel".
- **c14:** the two door Surges still show the red "Let it out!" and RAGE bar, though both are now configurable.

## Older defects the first review missed (R2)

- c15 node 17: "your community, up on that Rock" makes Seer's Rock Kriss's home; it is the telepaths'.
- c17 node 10 `wait`: the player goes from the lamp room to the roof with no climb.
- c23 node 6: a reply to hug Smiurl "before he lets go" comes after he is already back down.
- c23 node 16: the novel's "Passando da un universo all'altro" (Saberinne is crossing too) was never translated.
- c20 node 9: the one remaining reply is a sentence Kriss then speaks again.

## Questions only the author can answer

1. **Should people on Earth call him "Chris"?** c1 uses "Chris" and c2 renames him "Kriss"; in c24 his mother and a
   classmate say "Kriss", as the novel does. Recommendation: "Chris" for those two, Sabrina's "Kriss" left alone.
2. **Restarting a chapter from the menu keeps its visited nodes** (engine, every chapter): on resuming c15 the awards
   hub skips its opening, and Math's goodbye can offer callbacks to an answer not given this time. Recommendation:
   clear a chapter's visited nodes when it is started from the menu.
3. **c12/c13 Smiurl** and **c12 node 12** (the shield's collapse and the carrying remembered in the wrong order) both
   need a change in text the author wrote or revised.
