# Second-half pre-review: final report

Base: `2nd-half` at `272e724` (re-fetched at the end of the review: no newer commit). Review only: no chapter, code or
test file is changed by this branch.

Files: [`defect-classes.md`](defect-classes.md) (what the writer agent got wrong, with before/after examples from the
history) and one findings file per chapter, `c12.md` to `c24.md`.

## Built afterwards, at the author's request (one commit per recommendation)

After reading this report the author asked for the recommendations to be built so he can play them and change what he
dislikes. The chapter files `c12.md`-`c24.md` are left as written, as the record of the state at `272e724`: findings
resolved by a commit below are still listed there. Full suite on the combined branch: **211 passed, 0 failed**. Nothing
was played on a real terminal.

| Question | Commit | What it does | Calls the author may want to reverse |
|---|---|---|---|
| 8 (c12) | `1b22367` | Corolla's objection and Kriss's plan in node 30 agree with what Riff already said | The source's "you have no idea where the Municipio is" is dropped. The hub still forces "Something has just been decided." (the author's own sentence) before the plan: not fixed |
| 7 (c13) | `a310541` | Efeliah's restored line fits the siege; the vehicles are gone; the risk question is one prompt plus a spoken Kriss line | Kept the source's question about risk rather than the review's proposed wording |
| 9 (c16) | `bd9b10c` | Nodes 17-19 cut; node 2 links to node 3; `mathAmplifier` on the unspent list | c15 still promises contact through the amplifier and nothing follows it up (as in the novel) |
| 4 (c17) | `98d64d4` | Slow track: node 140 fights the first Edzzen through the hatch, ends on the look and the leap, rejoins node 13; node 150 deleted | The hatch fight stays a game invention. Efeliah's "Below you, on the sea" is heard twice on slow routes. Long victory text. Fight tuning unchanged |
| 1 (c18) | `a414edf` | Theo's source line restored; order is now 1, 3, 4, 2, 5; node 2 is an ungated walk through the ship; three clue flags removed | Node 2 sums the ship up in one paragraph, so the door can be opened at once |
| 2 (c18) | `e9f1fc1` | Node 8 deleted; node 9 is the source's dawn as a Dialogue; node 7 kept as the single evening | Node 7 is still not in the source (marked so in its recap) |
| 3 (c18) | `562414d` | Nodes 18/181 deleted; everyone below deck, water, darkness; `corollaSecuredBelow` removed with its c19 reader | The node 13 choice survives with no flag: the arms differ only in what Kriss does |
| 5 (c18, c19) | `62853ae` | Efeliah spoken where the source has speech; the scientist's five lines are actor `Person`; "Ef translates" removed | Alarm moved after the threat in c19 node 7, as in the source |
| 10 (c20) | `a59e307` | Nodes 16-18 cut; node 9 ends on the kicked stone and bed; `lightSphere` on the unspent list | |
| 11 (c20) | `4a2f174` | The forest does the turning; Smiurl climbs now and then; arrival is late afternoon, dusk, or last light | Slowest tier is not full dark, because node 13 and c21 node 1 are shared by all paths. "Nobody blames anybody" is new wording |
| 12 (c22) | `a0d0bac` | Seven reply sets collapsed to one prompt each; "I heard you!" and the reassurance to Corolla are now spoken lines | Nodes 15, 16, 19 keep a silent one-row prompt rather than a plain break |
| cross-chapter 1 | `045174c` | Every redraw shows the text first shown (`NodeBase.DisplayText`); also fixes Action nodes (c15 node 17 had the same defect) | |
| 13 (c23) | `2dfa6e7` | Optional `prompt`, `barlabel`, `color` on a Surge challenge, defaults unchanged; c23 uses "Let go!", "ONE", DarkCyan | The three words are one-line JSON edits |

Not built, as recommended: question 6 (c14's door), 14 ("THE END"), 15 (Smiurl's skin), 16 (accepting the honest
decision counts needs no change). Still open and worth the author's eye first: c22 F1/F2 (Efeliah still speaks Kriss's
alibi), c19 F3/F4 (the two broken branches), c15 F1-F6, c23 F1, c18 F4 is resolved by the c17 commit.

## Second batch built: the remaining top-severity findings (one commit per finding)

Built on top of the first batch at the author's request. Full suite on the combined tip: **212 passed, 0 failed**.
Each commit was tested alone on top of the first batch before stacking; nothing was played on a real terminal. The
commit bodies and the list below carry the judgment calls.

| Commit | Change | Call the author may want to reverse |
|---|---|---|
| `03bbd1f` | c14: the search in the white rewards waiting, not pursuit | Right answer is still the first option at all three hubs, so the puzzle is now easy |
| `4e7be68` | c14: the second Surge calls the glyphs that are on screen |  |
| `bae3b05` | c16: Corolla's account ends on Kriss turning up out of nowhere |  |
| `d2ea748` | c16: Corolla is gone from the camp until her voice cuts into Theo's story | **Changes one sentence in the fireside scene** ("Then at Corolla, who has gone very still at the edge of the firelight." is now "Then at the edge of the firelight."): she is no longer at the camp on the push branch. The wording was the draft's; `2421014` had only re-wrapped it |
| `6b38c7e` | c16: the Horde scaled the palace to kill, and lost ten more men doing it | F4 ("A hundred and forty people") not fixed: different sentence, still contradicts her "handful" |
| `12050db` | c19: the wrong bearing really loses a day, and Smiurl reads a sun that is in the sky | Nobody checks the stars the first night, though Corolla and Efeliah know them; "We could have used that yesterday." kept |
| `b7fbccf` | c19: the drowning node no longer narrates the steady swim |  |
| `8dc7a0d` | c19: the hostage is let go after the water appears, and its mouth parts into the grin |  |
| `33e6985` | c19: the party stops to watch the mutant city | New Story node 91. The daylight clue the bearing puzzle depends on is kept word for word |
| `d2f226e` | c19: nine slips out of second person | "with Corolla and you behind her" is the literal fix |
| `fded1ec` | c20: Efeliah, not Kriss, says aloud that he wants to enter the city |  |
| `26c1844` | c21: nobody speaks between the waking and the stair | c21 now has no player input after the dream's last hub |
| `25453b7` | c22: the garden alibi is Kriss's line again, and Ef's "He's lying" has something to call a lie |  |
| `0f89d51` | c22: "surprising, given the circumstances" goes back to Kriss, and the Master's dream stays unexplained |  |
| `c4eb0e0` | c22: Saberinne says what brought you all into the city, and why her call came in half-sleep |  |
| `94f281f` | c22: the chapter ends where the novel's does, on going to your rooms |  |
| `4f52f02` | c23: Kriss announces the merge himself, and no longer asks what it is |  |
| `a2f7cea` | c23: the companions' minds - a brother to all of them, and Smiurl's own heart |  |
| `8ea9816` | c23: the farewell - one vow in one voice, both vanish, and it is his own world | The joint vow is now `<<telepathy>>` in white |
| `b57fa30` | c15: Math's farewell loses the invented goodbye, and Kriss can't wait to leave |  |
| `5801c41` | c15: the banquet gets back the councillors' thanks and the silent exchange about the shield | New Dialogue node 45, plain telepathy, no choice |
| `ba864c4` | c15: the atrium loses the invented "Ayonn is changed" passage; Math and Riff are waiting |  |
| `61e28e2` | c15: the chapter ends where the novel does, on "Then you all set off again." | Node 27 deleted; ids no longer contiguous |
| `1f45fc2` | c15: "Friends? For life." is answered by Kriss, not by three replies |  |
| `6749e2e` | c15: Kriss no longer nods to Theo before being asked whether he agrees | The poll is kept (nodes 24, 41-43 read it), so nodes 10 and 11 remain invented departures |

Left out on purpose: c14 F2 (the door opened by resonance is in hand-revised text). After this batch every S1 finding
in the chapter files is either built or left to the author by recommendation. The S2 and S3 findings are open, among
them: c16 F4, c20 F4 (rifle callback), c22 F11 ("Saberinne is defeated!" before a text where she wins) and F13 (long
screens), c23 F10 (node 16 has no break), c24 F1 (the teacher's line clears after a second), the "says it" tic
throughout, and c22/c23's handover (the source's bath and change of clothes before dinner is now in neither chapter).

## Third batch built: the second-tier findings (one commit per finding, plus one "says it" commit per chapter)

Built on top of the second batch at the author's request: 88 commits. Full suite on the combined tip:
**215 passed, 0 failed**. Each commit was tested alone in its chapter's worktree; the intermediate stacked states were
not each re-run. Nothing was played on a real terminal. Each commit body states what the source says and what changed.

**The calls most worth the author's eye**

- **c12** `Theo, not Kriss, asks for a guard` : Theo now speaks in the cells; the author's "He has not said a word." just
  before still reads true, but if Theo's silence was deliberate, revert this one. Riff's despair at the map table still
  comes after node 10's "Hope." (reduced, not removed, because moving it means editing the author's text).
- **c14** the failed first Surge no longer brings guards (they were never mentioned again); the three agent lines that
  spoke of "the tone" before node 3 introduces it are reworded and are invented wording for an invented scene.
- **c15** six nodes of rewording menus are deleted; the banquet's three topics set one flag and any one opens the exit;
  Math's "superficial burn" line is cut from node 1 and is now said nowhere (the source has it in ch. XIII).
- **c16** only lines that pre-date the author's Oder pass were touched. One of his kept tags in node 3 ("He asks it the
  way a man might ask about the weather at his own execution.") was removed; node 13 is kept and only its extra day fixed.
- **c17** node 15 is now a three-sentence stub (its c18 overlaps removed); `climb` at the lighthouse door leads to the
  slow track; "fight" is answered in place. None of the author's own lines were changed.
- **c18** the source's Corolla scene at the hatch (the camel line, "not even twenty-four hours") replaces invented lines,
  kept after the medbay/galley choice so it stays a decision; one pursuing ship, not two or three.
- **c19** the bearing puzzle: school letting out is the clue, Smiurl finishes the deduction, only East costs the day;
  node 4 has no player input now; nobody searches the wreck, so c18's medbay/galley choice pays off nowhere.
- **c20** the rifle exchange plays for everyone as speech; only `drink` works at node 6 (typing "eat" gets the stock
  refusal); the campfire scene has no decision left.
- **c22** the one game-code change: `Encounter.FoeDefeatedMessage` (optional; unset behaves as before) lets c22 suppress
  "Saberinne is defeated!". The fight UI still prints "You deal N damage to Saberinne." each round.
- **c23** the bath and change of clothes open the chapter (handover from c22); the two army beats are Story nodes; no
  Choice node is left in the chapter.
- **c24** the classroom is "on an ordinary Monday morning" ("ordinary" has no source).

**Skipped on purpose** (the author's text or the author's call): c12 F2 (the vote is taken twice), c13 F5 (top floor
or sixth), c14 F2 (the door), c16 node 13's deletion, c17 F5 ("Ma si e' visto?" survives only as an unprinted reply),
and the "says it" tags inside text the author wrote or reviewed (18 remain across c12-c24, all in such text).

**Honest state after three batches** (script counts, real decisions only): words per decision is c12 1,133, c13 844,
c15 1,131, c16 1,050, c19 923, c22 907; the other chapters are under 700. Removing fake choices did what the review
said it would. Flags awarded and never read: corollaArmed, daggerReplica, lightSphere, mathAmplifier, securedGalley,
securedMedbay (all on the test's reasoned list). All S3 findings are open.

| Commit | Change |
|---|---|
| `29d4e1d` | c12: Theo, not Kriss, asks for a guard to be brought (F3) |
| `0d39a3c` | c12: Math no longer gives away that the guard's mind is human (F4) |
| `62bc5fc` | c12: Kriss's unfinished sentence is spoken, so Efeliah has one to finish (F5) |
| `e9ef435` | c12: the shield recap gets its own screen (F6) |
| `32d1fec` | c12: Efeliah's part of the shield recap comes by mind, as her next line does (F7) |
| `85e366b` | c12: Riff at the map table says what the novel has him say, and no more (F8) |
| `551809d` | c12: two reply pairs that were one line in two wordings become spoken lines (F9) |
| `e478558` | c12: Smiurl votes glittering with excitement, not terror (F10) |
| `c17c5cd` | c12: the telepaths no longer exchange a look Kriss could not see (F11) |
| `d5aaec1` | c12: the "says it" stage directions come out of the restored scenes (D14) |
| `8d5a60c` | c13: the briefing's two rewordings of one question become one prompt (F3) |
| `6f19eed` | c13: the "says it" stage directions come out of the parting from Riff (D14) |
| `34078d7` | c14: the tone is first heard in node 3, not before the Surge (F3) |
| `4afd715` | c14: a failed first attempt at the door no longer brings guards (F5) |
| `3f44182` | c14: Kriss says "Well..." himself instead of picking one of three rewordings (F6) |
| `886c229` | c14: node 5 loses its two questions with one answer (F7) |
| `01b52f2` | c14: the ascent no longer asks which way to look first (F8) |
| `0634e76` | c16: the palace survivors lose their invented head-count (F4) |
| `7e3b5e2` | c16: nobody eats a second supper after Corolla's story (F5) |
| `fe3e9d6` | c16: Efeliah shrugs, and Kriss is sure she is reading Corolla (F6) |
| `7ddba45` | c16: the plain is reached the morning after the fire, not a day later (F7) |
| `9c36c7c` | c16: the sea comes into sight from the plain, and the town is out of reach by sunset (F9) |
| `bdf5ee6` | c16: the evening camp ends on the restless night, without Smiurl's bad feeling (F10) |
| `667d424` | c16: "Is something wrong?" / "No. Nothing." (F11) |
| `e26d2c4` | c16: two "says it" stage directions go, outside the Oder scene |
| `861b97b` | c17: the closing node leaves the coast, the motors and the computer to c18 (A5) |
| `a93e0be` | c17: the glimpsed movement comes before the building, and leads to it (F1) |
| `aee4f80` | c17: Kriss gathers his courage at the door instead of joking (F2) |
| `ff45419` | c17: the chapter no longer closes on a joke in Kriss's head (F3) |
| `5684a63` | c17: the tribunal's second reply no longer promises a draw the story takes back (F4) |
| `58f5423` | c17: at the lighthouse door, fight is answered in place and the stair is a verb (F6) |
| `f8987be` | c18: Efeliah's doubt is something Kriss senses, not a thought the narrator reads (F8) |
| `11dc480` | c18: the bedside pauses twice instead of running as one screen (F10) |
| `ab93561` | c18: Corolla at the hatch says her own lines from the novel (F12) |
| `f1da3a2` | c18: the bottle has lain aboard "for years", not two hundred (F13) |
| `bbc6c26` | c18: one ship follows, and Kriss asks Theo whether it can catch them (F14) |
| `d8c6b9e` | c18: the "says it" stage directions go (D14) |
| `21af424` | c19: Kriss refuses the booth, and Theo thunders in down the stairs (F7) |
| `0a5665b` | c19: leaving the probe room, Kriss threatens the hostage and Theo says to run (F8) |
| `23c2389` | c19: the bearing: school letting out is the clue, and Smiurl finishes the deduction (F10) |
| `881bd21` | c19: Smiurl bets the joysticks are for steering before he claims the credit (F11) |
| `fab339f` | c19: Corolla's test-tube slip is hers again, not the player's pick (F12) |
| `4030372` | c19: nobody searches the wreck under harpoon fire (F13) |
| `3a4345c` | c19: Kriss remembers the scientist's disgust, not an arm nobody held (F15) |
| `b75ab9a` | c19: "Maledizione" is translated, and shouted once (F17, first item) |
| `c1fa8f4` | c19: the "says it" stage directions go (D14) |
| `8b5ff45` | c20: the rifle exchange plays for everyone, as speech, and Corolla lights the fire with it (F4) |
| `49d0b21` | c20: the day-counting refusal is Kriss's own thought (F5) |
| `b6978b8` | c20: Kriss gives Corolla the novel's one answer, and she is plainly satisfied (F6) |
| `aab2092` | c20: the horde is where Kriss found his friends, not their jailer (F7) |
| `9f1cbbf` | c20: Corolla's objection gets its second half back (F8) |
| `95a3ccf` | c20: the last "says it" stage directions go (D14) |
| `5ed7615` | c21: the friends are lying on the ground, not "where they went to sleep" (F2) |
| `cf7bab4` | c21: in the dream Kriss reaches the foot of the stair and does not climb it (F4) |
| `35d917d` | c21: the one "You say it" stage direction goes (D14) |
| `37594c4` | c22: Ef's aside is shielded, and Saberinne answers it aloud (F5) |
| `605187e` | c22: the creature is the Oxengutter here too (F6) |
| `1094984` | c22: Saberinne reads his mind herself, and says what her own is (F7) |
| `07532a4` | c22: the unmasking shows her face, not her age (F8) |
| `683be19` | c22: Saberinne leads them to their quarters before she withdraws (F10) |
| `4fbb7dd` | c22: winning the first exchange no longer prints "Saberinne is defeated!" (F11) |
| `788f385` | c22: the maze keeps the burning lips, and the others just walk away (F12) |
| `7578094` | c22: the long Dialogue nodes break at their beats (F13) |
| `7ee9411` | c22: the "says it" stage directions go (D14) |
| `805bd36` | c15: the awards no longer claim a stage order the hub does not keep (F7) |
| `ca618c3` | c15: Theo's platinum maul is the size of his own, not the weight (F8) |
| `1b55687` | c15: the chapter opens in the infirmary, with Kriss in mid-sentence (F9) |
| `f163a12` | c15: four rewording menus go; Kriss says what he overheard (F10) |
| `5d4b0de` | c15: any topic of the table talk lets the banquet move on (F11) |
| `9495ebd` | c15: the atrium at three in the morning, not "the third hour of the night" (F12) |
| `dd9246e` | c15: Corolla and Efeliah urge Kriss to his feet, not "you both" (F13) |
| `db39abb` | c15: four "they" for a group that includes Kriss become "you" (F14) |
| `7a03953` | c15: Efeliah asks for a word before Kriss says "by the way" (F15) |
| `301ca8b` | c15: the ceremony night and the next evening are no longer one screen (F16) |
| `f06fa18` | c15: the "says it" stage directions go (D14) |
| `0112587` | c23: handover fix - the bath and the change of clothes open the chapter |
| `dc0aaee` | c23: the army sequence stops at the source's two moments of volition (F5) |
| `16abf73` | c23: "Why?" is Kriss's own thought, not an unattributed spoken line (F6) |
| `21386d4` | c23: Efeliah says her own two sentences, and the narrator keeps his (F7) |
| `59b0313` | c23: Saberinne is waiting in the hall, and Kriss has no foreboding (F8) |
| `4586e9f` | c23: the separation is told in the second person (F9) |
| `041f9b7` | c23: the last scene pauses between its reveals (F10) |
| `a771b38` | c23: the "says it" stage directions go (D14) |
| `75fb742` | c24: the line that introduces "Sabrina" waits for a key (F1) |
| `f48ac1b` | c24: the classroom is neither rain-soaked nor full of sixteen-year-olds (F2) |
| `d8584c6` | c24: the resist arm at the window gets its date and its decision right (F3) |
| `6ff11ce` | c24: the one "says it" stage direction goes (D14) |
| `16e9667` | c23: the two army beats are Story nodes, not one-option menus (F5) |

## Fourth batch built: the third-tier (polish) findings, the last tier

The review has three tiers (S1, S2, S3). This batch is S3: 82 commits, one per finding plus one per chapter for
the remaining writer-agent mannerisms. Full suite on the combined tip: **216 passed, 0 failed**. Each commit was tested
alone in its chapter's worktree; the intermediate stacked states were not each re-run. Nothing was played on a real
terminal.

**The calls most worth the author's eye**

- **c16** the first commit restores "He asks it the way a man might ask about the weather at his own execution.", which
  the previous batch had removed. The mannerism commit (`c16: ... voice tics`) trims four narrator comments INSIDE the
  fireside scene (nodes 9-10): draft lines the author had left in place, not lines he wrote. Revert that one commit if
  they were kept on purpose. The Smiurl coda after Corolla's story (invented, warm) is cut.
- **c18 now has no real decision.** The medbay/galley choice is gone (after the wreck search was cut it paid off
  nowhere, and the novel has no medical bay) and the same-target replies are collapsed. What remains are prompts that
  change nothing. Faithful, and a chapter to read rather than play: adding play back is a design job.
- **c24 the last line of the game changed** to the novel's: "You know, Kriss... I have the impression I've seen you
  before, somewhere...". No "THE END" was added.
- **c22** the Fight calls its foe "Armored Warrior" until the unmasking; three silent one-row prompts became key presses.
- **c19** the apnea swim's second stroke now decides (steady then hard drowns, as in the source's own swim; hard then
  ease off survives, with new text). The daylight thought in node 9 is reduced to the source's one clause, which makes
  the bearing puzzle slightly harder.
- **c23** Corolla's and Efeliah's farewell reply blocks are removed (the review called it a taste call).
- **c17** node 140's defeat message loses its joke and its "-- GAME OVER --" banner, matching node 6.
- **c20** the flavour menu (nodes 8/81/82) is deleted and Kriss's offer in node 15 is one spoken line; after node 9 the
  only decisions are the two forest junctions.

**Held back from this batch:** two c14 commits (F10, F11) that reworded prose in nodes 906, 908 and 945. The review
identifies that prose as the author's, only re-cut by the agent. They exist on the worker branch and are not in this
pull request.

**Skipped on purpose** (the author's text or a design call): c12 F12 (free-night hub design) and F14 (his Action node),
c13 F7-F9, c14 node 5 ("they comes", a one-letter fix), c16 F19 and F21, c17 A6 and F5.

**What is left after all four batches:** only what was skipped as the author's own text or his design calls (listed in
each batch above), the density of c12, c13, c15, c16, c19 and c22 (over 800 words per real decision) and c18's lack of
play, and whatever the author's own read turns up. The chapter files `c12.md`-`c24.md` still describe `272e724`.

| Commit | Change |
|---|---|
| `916dde2` | c14: Efeliah makes her promise aloud (F12) |
| `9a1ddb3` | c14: the pull-out is two minds at once, not two people (F13) |
| `0ae392e` | c14: the recoil loses "something in them sharpens" (voice tics) |
| `9da1920` | c15: six small mistranslations in the revelation and the table talk (F17) |
| `6b6ff67` | c15: Smiurl gets his gold collar, and loses the colour gag (F18) |
| `5c79861` | c15: outside the south gate Kriss laughs, and the shield is a jewel (F19) |
| `299cdb8` | c15: three render and continuity slips: the roll call, "Incredible!", the first bow (F20) |
| `c0c10f2` | c15: Kriss reads Math's face instead of his memory; the fourth goodbye is no longer a second silence (F21) |
| `5fe04b1` | c15: Theo says they can't force Math to stay with them, not "either way" (F22) |
| `76bdfe1` | c15: the remaining voice tics go: "something in his...", Riff's invented entrance, two glosses |
| `db193d5` | c16: restore the author's "weather at his own execution" line |
| `062eeb5` | c16: the "No." is Theo's (F12) |
| `b0de9d6` | c16: Corolla does not stop twice for the same question (F13) |
| `2592be0` | c16: the fire scene ends on Efeliah crying, after the apology (F14) |
| `bf91dcd` | c16: Kriss asks "And Corolla?", and Theo is looking at the ground (F15) |
| `5fee593` | c16: "others" on the whole planet, and Theo taken for his strength (F16) |
| `c6ada72` | c16: the hearth from before Joe's rule, and the solitary lives of Oder (F17) |
| `514c1a5` | c16: the chapter no longer opens under "the weight of the city" (F18) |
| `91b2ef1` | c16: leftover fragments go: an empty comment, and "She considers it." (F20) |
| `4b0134c` | c16: writer-agent tics go from the lines the author has not rewritten |
| `3e8f92d` | c16: the walkthrough test header no longer says c17 does not exist |
| `92f2b0a` | c17: Smiurl protests at the edge of town, and the street smells acrid (F7) |
| `8602cc1` | c17: in the bar fight Corolla and Smiurl cover Efeliah, Kriss and Theo hold the rear (F8) |
| `b9c809e` | c17: the refusal to jump blind is Kriss's own thought (F10) |
| `f2f9193` | c17: the roof fight's defeat message stays in the scene (F11) |
| `5f924c4` | c17: no failing light in the lighthouse on a bright morning (F12) |
| `c9a4164` | c17: in the closing node Smiurl is still at Corolla's side, as node 142 left him |
| `8b758b5` | c17: the wry asides go out of the fight and the lighthouse turns |
| `0a08f07` | c17 tests: the walkthrough's comments catch up with the chapter |
| `1092722` | c18: Corolla wakes to "all of you", not "all of them" (F15) |
| `18c2ec7` | c18: the storm sighted from the deck, and the energy Efeliah cannot read (F16) |
| `a10f883` | c18: the medbay-or-galley choice goes, Theo's order follows the source (F17) |
| `d5168f9` | c18: nodes 6 and 7 stop asking questions with one answer (F18) |
| `4de26f6` | c18: the chorus of the sea, retranslated (F20) |
| `8223cbe` | c18: no rigging on the solar ship; Kriss helps nobody with it (F21) |
| `23a8464` | c18: voice tics out; the sails like sunflowers, the wave of melancholy |
| `639d38f` | c19: the second stroke of the swim decides, and Kriss asks "Which is?" himself (F16) |
| `b8362c4` | c19: the remaining language slips (F17) |
| `88a27c9` | c19: Kriss shouts at the door first, then Efeliah's voice stops him (F18) |
| `d56ebb7` | c19: the city's daylight is the source's one clause, not a planted deduction |
| `e2bff6d` | c19: "Fingerprints?" is said aloud, and the run to the door is the source's |
| `c644808` | c19: the minisub's controls are the source's joypad, and Kriss has not tried the joysticks yet |
| `35eba47` | c19: the remaining voice tics go |
| `860c02b` | c20: waiting for dinner is no longer a two-option menu (F9) |
| `32106f4` | c20: Kriss's offer to go on alone is one speech again (F10) |
| `4426365` | c20: the call says little is left, and loses two glosses and the shoes (F11) |
| `4afea52` | c20: Efeliah is out of the pilot's seat when Kriss takes the wheel (F12) |
| `a698a56` | c20: Corolla goes into one of several tents, not "the tent you all put up together" (F13) |
| `a10a794` | c20: a harpoon found on board, no "eaten raw", and no telepathic "So?" (F14) |
| `c3a5b24` | c20: the city walls are white in the sunlight, on every arrival |
| `9983d8a` | c20: the remaining narrator glosses go (voice tics) |
| `7ad7ad0` | c21: Kriss's second answer about the gates is as absent as the other two (F5) |
| `9336835` | c21: the forest under the army was not standing "yesterday" (F6) |
| `9ca58c9` | c21: three embroideries come out of the dream (F7) |
| `0bb4dd4` | c21: it is the veils that dance like ethereal creatures, not the wind that is "alive" (F8) |
| `2f8e695` | c21: the last narrator asides go (voice tics) |
| `9771e56` | c22: the sword vanishes from the wall, and Kriss's time stops (F14) |
| `8dbe0e8` | c22: "they follow her" and "They stop" include you (F15) |
| `ee0b20d` | c22: small mistranslations in the exposition (F16) |
| `c5babf8` | c22: the Fight calls its foe "Armored Warrior", not "Saberinne" |
| `ad7f596` | c22: Kriss asks about the legend aloud, and the others ask which one |
| `203a3ea` | c22: her finger on his lips, his question to Corolla, and nobody following the lecture |
| `cc63004` | c22: three one-row prompts where Kriss says nothing become a key press |
| `07868e4` | c22: the remaining narrator glosses go (voice tics) |
| `18f3eee` | c23: Corolla whispers in Kriss's ear before she draws back (F12) |
| `ad15d88` | c23: five translation slips, from the Municipal building to the nova (F13) |
| `b23dd3a` | c23: Efeliah's melancholy is back, and Smiurl is not "not looking" (F14) |
| `9dd8711` | c23: "We cannot lose each other" is said once, by the narrator (F15) |
| `ce8981e` | c23: Corolla's and Efeliah's farewells are plain lines, with no mood prompt (F16) |
| `c0cac66` | c23: Saberinne's answer shares the screen with Kriss's question (F17) |
| `29b9730` | c23: the remaining writer-agent tics give way to the source's plain sentences |
| `9f14ada` | c24: the last line trails off, and Kriss's heart bursts instead of tearing (F4) |
| `6bb4115` | c24: the classmate whispers and points before the girl is said to have come in (F5) |
| `6982436` | c24: the hospital opens on the mother's voice, with no invented ceiling (F6) |
| `9fced58` | c24: the green of her eyes is said once, in c22's own words (F7) |
| `95f8623` | c24: two narration tails sit after the line they belong to (F8) |
| `efd5102` | c24: the last added flourishes of the classroom scene go |
| `f4ac211` | c12: Kriss reaches for a sword that is not there, not one "locked in a cupboard" (F13) |
| `1708b1e` | c12: Riff agrees with Corolla aloud, and Math no longer answers a look (F15) |
| `14d5247` | c12: the remaining quips and glosses come out of the restored scenes (voice tics) |
| `de197e9` | c13: Kriss says it is his fault, and that is what Efeliah cuts across (F4) |
| `657c623` | c13: Riff asks if they are ready and Theo answers; the handclasp is gone (F6) |

## How this was produced, and how far to trust it

- The defect classes come from reading every commit after the bulk draft `ced2e90`, with its diff.
- Each chapter was then read in full against the Italian source chapter(s) by a separate reviewer pass using that list.
- **Verified by machine:** all 482 `Game:` and `Source:` excerpts in the chapter files are exact substrings of the
  chapter JSON or of the PDF's text (3 apparent misses are quotes ending in an escaped `\"`, checked by hand).
- **Spot-checked by me against JSON and source:** c14 F4, c19 F1, c20 F1, c22 F1, and the three alttext hubs.
- **Not independently re-derived:** the reasoning in the remaining findings. The quotes are real; the judgment on each
  is one reader's. Severity labels are a ranking aid, not a verdict.
- **Nothing was played.** Every statement about what the player sees is read from `Kriss/Nodes/*.cs`.

## Tests

`dotnet test KrissJourney.sln` on .NET SDK 8.0.134 (Ubuntu 24.04 package), at `272e724`:
**203 passed, 0 failed, 0 skipped**, 3 m 51 s. One test assembly (`KrissJourney.Tests.dll`). Nothing else was run: no
publish scripts, no manual play, no Steam build.

## The mistakes the writer agent made most

Counted over the 200 findings in the thirteen chapter files (a finding can carry several classes). Class tags on
finding headings: D5 59, D1 42, D2 30, D16 27, D10 19, D3 18, D8 11, D7 10, D4/D6/D11/D15 8 each. Among the 34 S1
findings: D5 15, D1 11, D3 7, D2 7. The order below follows the S1 counts, then the totals:

1. **D5 continuity, especially on the second branch.** Slow paths, failure arms and reply arms that land on text written
   for the main line (c17 slow track, c19 drowning arms and wrong bearing, c18 Corolla in her bunk then at the wheel,
   c20 arrival tiers, c15 "Friends? For life.").
2. **D1 invention.** Bridges, codas and "warm" scenes with no source: c18's five-day voyage (source: under 24 hours),
   c15's Math goodbye, street montage and coda, c20's forest-eve scene, c21's waking conversation, c16's vote report
   and morning-after talk, c14's search that rewards pursuit where the source rewards waiting.
3. **D3 wrong attribution.** The class the author's own c17 work was about, and it is in every chapter he has not read:
   c22 (Kriss's alibi spoken by Efeliah, who then calls it a lie; Kriss's remark given to Saberinne), c23 (Kriss's merge
   announcement given to Saberinne), c19 (the scientist's lines printed as Kriss's and as Efeliah's), c20 (narration
   says "You say it aloud" over Efeliah's line), c18 (Theo cannot steer), c12 (Theo's request given to Kriss).
4. **D10 fake choices.** The script still finds 23 reply or choice sets whose options all lead to the same place. Honest decision counts are
   well below the commit messages: c12 5 not 10, c13 3, c14 3 not 14, c15 3 not 9, c18 3 not 7, c19 2 not 9, c20 5 not
   10, c22 after collapsing 7 sets. Several chapters are therefore back over the 600 words/decision target.
5. **D16 mistranslation of the Italian** (27 findings, mostly S2/S3): c16 the palace wall, c23 "a brother" given to
   Corolla alone, c20 "held your companions prisoner" for an orda they belonged to, c18 "mammoths" for mammals.
   Not a class the correction history had surfaced; nobody had compared wording line by line before.
6. **D2 dropped beats**, often the one line that explains something: c22 (how they entered the city at all), c15 (only
   Kriss could cross the shield), c16 (Corolla's "when you appeared out of nowhere"), c18 (the movement at the porthole).
7. **D14 voice.** "says it <manner>" about 90 times in c12-c24 against 2 in c1-c10; counts per chapter in each file.
8. **Efeliah made telepathic where the source has her speak aloud** (c18 all nine lines, c19 almost throughout). Not in
   the history's defect list; new, and a question for the author below.

## Chapters in worst shape

| Rank | Chapter | S1 / S2 / S3 | Why |
|---|---|---|---|
| 1 | **c18 The Solar Ship** | 5 / 9 / 7 | Timeline, storm, sinking and the puzzle's premise all contradict the source and its neighbours c17 and c19 |
| 2 | **c19 The Underwater Mutants** | 6 / 9 / 3 | Speaker errors on the scientist, two broken branches, seven more third-person slips |
| 3 | **c15 The Liberation** | 6 / 10 / 6 | Three inventions, one missing key exchange, hub and reply contradictions; middle of the chapter is faithful |
| 4 | **c22 The Duel** | 4 / 9 / 3 | Duel is sound; the exposition after the unmasking has three attribution errors and seven fake reply sets |
| 5 | c16 The Road South | 3 / 8 / 10 | Corolla's account (pre-dates the author's Oder pass and was not rewritten by it) and agent-added bridges |
| 6 | c20 The Long Crossing | 3 / 5 / 6 | Faithful spine; defects where gameplay or flag-spending was bolted on |
| 7 | c23 The Farewell | 2 / 9 / 6 | One attribution error at the top, mistranslations in the farewell vision |
| 8 | c14 The Projector | 2 / 7 / 4 | Agent-written search inverts the source's rule; second Surge calls the wrong glyphs |
| 9 | c17 The Edzzen (residue only) | 2 / 8 / 8 | Slow track 90-150 is stale against the author's `272e724` |
| 10 | c12 Ayonn (agent additions only) | 1 / 10 / 4 | Restored plan scene grafted onto text that had already moved on |
| 11 | c21 The White City | 1 / 3 / 4 | Dream matches the source one for one; one invented scene at the end |
| 12 | c13 The Assault (agent additions only) | 0 / 4 / 5 | Diversion is a siege in the author's text and a feint in the restored parting |
| 13 | **c24 Home** | 0 / 3 / 5 | Timeline holds beat for beat; best chapter of the set |

Suggested reading order for the author's own review: c18 and c19 together (they share the sinking and the flags), then
c22 and c23 together (they share the merge plan), then c15, c16, c20, and the rest.

## Cross-chapter findings (mine, verified in code)

1. **`alttext` on three Choice hubs flips back to the first-visit text on the first arrow key**: c12 node 26, c15 node
   19, c18 node 18. `ChoiceNode.WaitForChoice` redraws `Text`, never `AltText` (`Kriss/Nodes/ChoiceNode.cs`, the
   `Typist.InstantText(Text)` inside the loop). `38305fe` documents this trap and avoids it in c21; `9a06051` then
   added alttext to c12 and c18. Either drop the alttext (content fix) or redraw the text that was shown (one-line
   engine fix). Recommendation: the engine fix, since three hubs want it.
2. **c17's two endings and c18's opening disagree.** c18 node 1 tells every player Efeliah relayed the roof; on c17's
   slow track nothing was relayed (c17 A2, c18 F4). Decide c17's slow-track ending first, then c18 node 1.
3. **Flags.** Across all 24 chapters only `daggerReplica` and `heardRockHistory` are awarded and never read (both on
   the test's allow-list). But several "read" flags are read only by optional flavour that changes nothing
   (`securedMedbay`, `securedGalley`, `corollaSecuredBelow` in c19 node 17; `corollaArmed` in c20, which every player
   has). They pass the test and do not matter to play.
4. **CP437.** Only the ten deliberate `Ø` remain.
5. **A correction to the history's own reading.** `ea2aedc` removed Kriss's spoken "Has he even seen himself?" in c17
   node 5. That line is the source's ("Ma si è visto?", p. 69) and now survives only as a reply the engine never prints.

## What I could not check

- **The GitHub issues 5-26 cited by the commits do not exist on GitHub** (the repository has only pull requests 1-4).
- **There is no `CLAUDE.md`** in the repository on `2nd-half`; no rule from it was applied.
- **Hand versus agent**, line by line: every commit is authored by Dario with an agent co-author. The split in
  `defect-classes.md` is inferred from commit messages.
- Anything that needs a terminal: screen heights, wrapping, the one-second clear, Fight and Surge tuning and feel.
- Page numbers are from the PDF text extraction's page breaks, not from printed folios.
- Chapters c1-c11 were used only as the author's baseline and were not reviewed.

## Questions for the author, each with a recommendation

1. **c18: keep the console puzzle?** Its premise (nobody can steer) inverts the source and c17 node 15.
   *Recommend:* restore Theo's "it was enough to enter the route", turn node 2 into the source's exploration of the ship.
2. **c18: how long is the voyage?** *Recommend:* the source's single night; keep node 7 as that night, drop node 8.
3. **c18/c19: the sinking.** *Recommend:* delete c18 nodes 18/181 (the swim) and end below deck, as the source and c19
   node 1 already say.
4. **c17: the slow track's ending.** *Recommend:* make node 140's fight the first Edzzen through the hatch and rejoin
   node 13, deleting node 150, so both tracks reach c18 with the same facts.
5. **Efeliah's voice in c18-c19: telepathy or speech?** The source has her speak aloud in most of these scenes.
   *Recommend:* follow the source; telepathy then keeps its weight for the moments that need it.
6. **c14: the door.** Opened by resonance (game, in hand-revised text) or walked through with "Beh, apriti sesamo!"
   (source)? *Recommend:* the author's call; no recommendation, it reads as a deliberate redesign.
7. **c13: siege or feint-and-flee?** *Recommend:* the siege of the author's own nodes; reword Efeliah's restored line.
8. **c12: Corolla's objection that nobody knows where the building is**, after Riff has said. *Recommend:* keep the
   restored scene, rewrite the objection (text in `c12.md` F1).
9. **c16: the Math/Efeliah vote report (nodes 17-19)** has no source and its flag gate misfires. *Recommend:* cut it
   and leave `mathAmplifier` unspent, as was done for `daggerReplica`.
10. **c20: the forest-eve light-sphere scene** is invented to spend a flag. *Recommend:* cut, same reasoning.
11. **c20: getting lost in the forest** is not in the source but is the chapter's only play. *Recommend:* keep, but
    stop node 12 blaming Kriss for an error the source does not have.
12. **c22: seven same-target reply sets.** *Recommend:* collapse all seven; none has a second source strand.
13. **c23: the duet Surge shows the red "Let it out!" prompt and a RAGE bar** for a merge of minds. Needs an engine
    option. *Recommend:* a per-challenge label, default unchanged.
14. **c24: no "THE END"** where the novel has "FINE". *Recommend:* the author's call.
15. **Smiurl's colour-changing skin** appears from c12 on and in the author-reviewed c17; no basis was found in the
    novel. *Recommend:* confirm it is intended canon for the game before the later chapters lean on it.
16. **The fake-choice rule.** Collapsing them honestly puts c12, c13, c14, c15, c18, c19 and c22 back over 600 words
    per decision. *Recommend:* accept the honest number rather than add more replies; add play only where the source
    has a real second strand.
