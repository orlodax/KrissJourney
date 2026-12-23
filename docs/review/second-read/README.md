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

## Built afterwards

The author answered the three questions (below) and the visible defects were then built: 19 commits, one per
finding. Full suite on the combined tip: **216 passed, 0 failed**. Each was tested alone in its own worktree; nothing was
played on a real terminal. The five reader files above still describe `ce6867a`.

**The author's answers**
1. On Earth he is "Chris": built (`c24: on Earth he is Chris; only Sabrina says Kriss`). Only two lines used the name.
2. Restarting a chapter does not clear its visited nodes: no engine change.
3. Smiurl going from excitement (c12) to "I hate this plan" (c13) is in character: not a defect, not touched.

**Calls the author may want to reverse**
- Math's "she is out of danger" is reported in c15's infirmary opening ("Math has told you"), not spoken in c14 where the
  novel has it, because that place is in the author's own part of c14.
- c13 node 14 adds a bridge the novel does not have (the defenders will have to run and Joe will send troops after
  them), so that the siege and the later pursuit both stand.
- c14's door Surges: "Hold the shape." / "HOLD" / DarkCyan are one-line JSON edits.
- c17 node 8: `up` and `stairs` are no longer verbs of abandoning the door; `go`, `run`, `climb`, `flee` still are, so
  "bar the door and go up" still takes the slow track (the engine keeps the last matching word).
- c20 node 2: Kriss holds "the two joysticks", following c19; `wheel` is still accepted as a typed word.
- c16 node 9: the second look ("Then at the edge of the firelight.") is cut rather than reworded.

**Left for the author:** c13 node 11's "but only just" (wording he kept through his own revision) against c15 node 45's
"almost a stroll" (the novel's); c12 node 12, the shield's collapse and the carrying remembered in the wrong order
(his text). The 54 R3 polish items are not built.

| Commit | Change |
|---|---|
| `6188a15` | c13: Efeliah's parting line sets up the pursuit again (second read R2-1) |
| `c7c6ac5` | c12: Riff's lost hope is told in the past, after node 10's "Hope." (second read R2-4) |
| `b7005fa` | c14: the door Surges say "Hold the shape." over a HOLD bar (second read R2-5) |
| `39ca93c` | c15: the Rock is the two telepaths' community, not Kriss's (second read R2-2) |
| `198cca8` | c15: Math's word that Corolla is out of danger, at the infirmary opening (second read R2-3) |
| `b02c95d` | c16: residue of the trims around the fire, and the "days" of a one-day march (second read R3-1, R3-2, R3-8) |
| `d3da254` | c19: the cell scene pauses at three beats instead of running as one screen (second read R2-1) |
| `e1f2180` | c19: the storm revelation and the hostage scene pause, and the laughter stops on its own screen (second read R2-2) |
| `df827a7` | c17: at the lighthouse door, "look up" is a look again (second read R2-3) |
| `8f459b7` | c17: waiting in the lamp room no longer puts Kriss on the roof without a climb (second read R2-4) |
| `ed89b88` | c20: the closing scene clears the screen once, after Kriss's "whole reason we came this far" (second read R2-1) |
| `019274b` | c20: the party comes out of the trees once, not twice (second read R2-2) |
| `aed3214` | c20: Kriss answers Corolla about the forest once, without a one-line menu first (second read R2-3) |
| `447ae2e` | c22: Saberinne says the party arrived "last night", not "this night" (second read R2-4) |
| `34948f0` | c20: Kriss holds the minisub's joysticks, not a wheel (second read of c19, R2-5) |
| `5d94c5d` | c23: the mind Saberinne plants the thought in is named as Efeliah's (second read R2-1) |
| `204e94c` | c23: Smiurl's hug reply no longer happens before he lets go (second read R2-2) |
| `bed5854` | c23: Saberinne says she is crossing too (second read R2-3) |
| `24c2689` | c24: on Earth he is Chris; only Sabrina says Kriss |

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
