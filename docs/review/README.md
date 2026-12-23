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
