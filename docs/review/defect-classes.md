# What the writer agent got wrong: defect classes from the correction history

Scope: the bulk draft `ced2e90` ("Draft the second half: chapters c12-c22", 2026-07-31, later renumbered to c12-c24 by
`c4e4a44`) and the 20 commits after it on `2nd-half` up to `272e724`. Every example below is quoted from a real diff.

## How to read the provenance column

Every commit is authored by Dario and all but one carry a `Co-Authored-By: Claude ...` trailer, so git authorship cannot
separate hand from agent. What the history does let me tell (status: **inferred from commit messages**, not from metadata):

| Weight | What | Evidence |
|---|---|---|
| **A1: author's own hand** | c17 node 1 ending, node 4 split into 4/41, node 5 rewording, bar fight retune, small wording trims | `ea2aedc`: "Also carries the author's pending c17 edits: node 4 split into 4/41, the tribunal rewording, the bar fight retuned" |
| **A2: author-directed, agent-typed, in his own review session** | c17 rooftop and escape (`ea2aedc`, `272e724`, December); c16 Oder scene and its hand polish (`2421014`, September 18) | Single-chapter commits, weeks apart, each fixing things only a reader of the source would ask for |
| **B: agent audit, author-approved** | Everything dated 2026-08-03 to 2026-09-05 (issues 5-26): restructure, playability passes, CP437, flags | Batch commits; `523b1d2` says "Everything it found that touches meaning, voice or a scene's shape was left for the author" |

c11, c12, c13 and the first half of c14 are called "strict bar ... hand-revised by the author" in `9a06051` and `3b6ed05`:
their older prose is the author's, and only what the August/September agents added to them is agent text.

The GitHub issues cited (5-26) **do not exist on GitHub**: `gh api repos/orlodax/krissjourney/issues?state=all` returns only
pull requests 1-4. I could not read them; the commit messages are the only record. There is also no `CLAUDE.md` anywhere in
the repository on `2nd-half`, so no rule from it was applied.

---

## Source map (corrected during the review)

The game's chapter numbers do not track the novel's. Verified by the per-chapter reviews:

| Game | Novel | Game | Novel |
|---|---|---|---|
| c12 | XI-XII | c19 | XVIII-XX |
| c13 | XIII (first two thirds) | c20 | XXI |
| c14 | XIII (last third, pp. 55-57) | c21 | XXII |
| c15 | XIV-XV | c22 | XXIII |
| c16 | XVI first half (pp. 65-67) | c23 | XXIV-XXV |
| c17 | XVI second half (pp. 68-71) | c24 | XXVI |
| c18 | XVII (pp. 73-75) | | |

---

## D1. Invention over a gap in the source  (A2, B)

**Mistake.** Where the novel passes over something in a line, or the agent wanted a transition, it wrote new story:
monologues, montages, action sequences, quips.
**Why it is wrong.** The game adapts a finished novel. Invented events contradict later source beats and dilute the voice.
The author removes them rather than polishing them.

- `76acd8d` c24, removed outright: `"You go to your room and sit on your bed\nand wait to feel something,\nand what you feel is silence.##\n\nWhere for most of a year there had been always something:\nthe sense of other minds nearby, the gol..."` and a "months pass" school montage putting Sabrina's arrival "on a Tuesday in winter". Source: she arrives the Monday after the Sunday argument.
- `272e724` c17 node 13 (A2), deleted: `$c<<That actually worked.# I want to be very clear, to myself,\nthat I had no idea it would.>>$C` and `Theo is already casting off the mooring lines` (the ship was never moored).
- `9a06051` c18: the whole underwater swim is "draft invention over a gap the novel passes over in a line".

**Detect.** For each node ask "which source sentence is this?". No answer = invention. High-risk shapes: a `$c<<...>>`
thought that is a joke; any passage of time; any physical action sequence between two source scenes; chapters written
from a stub (c20).

## D2. Dropped or flattened source beat  (A2, B)

**Mistake.** A beat the novel has is missing, usually a decision, a short exchange, or a small physical gesture.
**Why.** These are the beats that characterise people, and several are exactly where the player could be given a decision.

- `272e724` c17 node 10. Before: `"You haul yourself through the hatch after him, and the wind on the lighthouse roof\nhits you like something solid..."`. After: `"$R\"You first.\"$C# Corolla laces her fingers under your foot and boosts you up,\nand you haul yourself through the hatch after Smiurl."`
- `272e724` c17 node 12, Kriss's trance before the leap restored: `"You are staring down at the rigging, lost in it ... Without quite knowing why, you begin to back away, slowly, across the roof"`.
- `9a06051`: c12 "was missing Kriss's plan and the vote entirely (ch. XII pp. 49-50)"; c13 the parting from Riff. `38305fe`: c23's mind-merge explanation "announced and never stated". `1790cd1`: c16 lost the watched march and the plain. Two whole source chapters (XIV-XV and XXI) had no game chapter at all (`c4e4a44`).

**Detect.** Beat table: list the source chapter's beats in order, map each to a node. Empty rows are findings.

## D3. Wrong attribution: who does, says or starts what  (A1, A2)

**Mistake.** An action or line is given to the wrong character, or a character asserts what they do not know.
**Why.** It changes who the characters are. This is the class the author's own c17 commits are mostly about.

- `272e724` c17 node 7. Before, the plan arrives ready-made and Corolla commands it: `$g<<The ships!>>$C# Efeliah says in your head.# $g<<Theo!# The ships!>>$C ... $R\"Diversionary run.# Up there, the promontory!# Go!\"$C`. After, Kriss's half-thought sparks Efeliah: `$c\"What if...\"$C##\n\nYou get no further than that.# $g\"Of course!\"$C# Efeliah exclaims.# $g\"Theo, with me:# the ships!\"$C`.
- `ea2aedc` c17 node 14: a Dialogue line `"actor": "Corolla", ... "line": "Corolla!"` put Kriss's cry in Corolla's mouth and colour. Commit title: "Kriss is the one who shouts".
- `87363d6` c18: Theo's `"I have set the route in the navigation computer.#\nWe are underway."` on a ship nobody knows how to steer.

**Detect.** For every spoken line and every initiative ("X decides", "X understands", "X orders"), find the source
sentence and compare the subject. In Dialogue nodes compare `actor` with the name in the surrounding comment.

## D4. Impossible knowledge and premature reveal  (A2, B)

**Mistake.** The narration shows what the viewpoint cannot perceive, lets characters act on information they were never
given, or spends a reveal early.
**Why.** Second person makes Kriss's senses the camera. The source is careful about this and uses Efeliah's telepathy as the relay.

- `272e724` c17 node 13. Before, Kriss on the deck sees the roof: `Above you, on the roof: Corolla has turned from the railing.# Smiurl is still\ncrouched at the hatch`. After: `Past the overhang of the rock\nthe lighthouse is only a very small tower against the sky,\nand of its roof you can see nothing at all.##\n\n$g<<Corolla has turned from the railing,>>$C# Efeliah's voice says in your mind`.
- Same commit: "The party never knew the ship was coming" - added the glimpse of the ship on the run up and Efeliah's `$g<<Below you,# on the sea.>>$C`.
- `38305fe` c22: `She carries two swords: long, slightly curved sabers` ten nodes before the unmasking; "Nodes 1-11 carry no she/her/woman in any player-facing string" afterwards.

**Detect.** For each node: where is Kriss standing, what is in line of sight, who told him? For each reveal: grep the
nodes before it for the revealed fact (pronouns, names, titles).

## D5. Continuity inside the chapter, and per branch  (A2, B)

**Mistake.** Counts, positions, wounds, order of events or dates disagree between nodes, most often on the less-travelled branch.
**Why.** The agent wrote each node locally and never replayed both branches end to end.

- `272e724` c17 node 131: `Below, on the deck, the three of you look up.` -> `On the deck, the four of you look up`.
- Same commit, slow path: `blood on her sleeve\nwhere she caught a stray blade` for `a shallow line across her back`; fixed to `blood running\nfrom a stray blade she caught shielding him`. And node 12's wait answer `Corolla's hand finds your shoulder and simply shoves.#\nYou do not so much decide to jump as discover that you already have.` narrated a jump that the slow path's roof fight then precedes.
- Same commit: the ship `moving parallel to the coast` -> `lies the ship you glimpsed on the way up, still now` (source: it waits under the rock).
- `38305fe` c23 node 3: "picked line rendered the opposite of what the player chose".

**Detect.** Walk every path separately (fast/slow, success/failure, each reply arm) and keep a ledger: who is present,
who is hurt where, who holds what, where the ship or the sun is.

## D6. Slips out of second person present  (B)

- `523b1d2` c17 node 2: `Kriss leads, and they walk, and nothing dares break the silence but their footsteps` -> `You lead, and you walk ... your own footsteps`.
- `523b1d2` c19 node 5: `Kriss, the moment that pain reaches him, feels himself go cold with fury.\nHe begins to pace the narrow cell` -> `The moment that pain reaches you, you feel yourself go cold with fury,\nand you begin to pace`.
- Eleven fixed so far (`0068091` one, `523b1d2` four, `9a06051` seven). They cluster where the agent translated a source paragraph closely: the novel is third person past.

**Detect.** Outside quotes and `<<>>`: `\bKriss\b` as a subject, `\b(he|his|him|they|their)\b` referring to the party, past-tense verbs.

## D7. Wrong node type for the content  (B, A2)

**Mistake.** Speech hand-painted with `$X"..."$C` inside Story text, Choice descriptions or Action answers; a Dialogue
node used as a container for narration; a reply carrying information the story needs.
**Why (engine).** `ChoiceNode` writes `desc` raw; `DialogueNode` never echoes the chosen reply; only Choice and Action
evaluate conditions.

- `0068091` c16 node 4: `"desc": "\"Come on,\" you say.# \"It's obvious you're hiding something.\""` (the `#` printed literally) became a Dialogue reply `"line": "\"Come on. It's obvious you're hiding something.\""`.
- `ea2aedc` c17 node 14: "a Dialogue with no replies" holding three screens of narration in `precomment`/`comment` became Story nodes 14/141/142.
- `dade86e` c15 node 19: three characters' lines inside Action `answer` text.

- A1 `ea2aedc` c17 node 5: the Dialogue line `"actor": "Kriss", "line": "Has he even seen himself?"` was deleted while the reply with the same words stayed. The line is the source's ("Ma si è visto?", PDF p. 69), so this is not a D1 removal; I read it as the author declining to have the player pick a sentence and then watch it typed again. **Inferred**, and the engine never echoes a reply, so the source line is now unprinted: see `c17.md` F5.

**Detect.** `$[RgBYcmG]"` inside Story `text` with two or more speakers; Dialogue nodes whose `precomment` is longer than
their `line`; Choice `desc` containing quotes.

## D8. Colour and markup errors  (B)

- `0068091` c16 node 6, Kriss's line in Corolla's red: `$R\"Come on,\"$C# you say.# $R\"It's obvious you're hiding something.\"$C` -> `$c\"Come on.# It's obvious you're hiding something.\"$C# you say.`
- `76acd8d` c24: the mother's line in `$c` (Kriss) and the father's in `$G` (Saberinne's green): `Your father: $G\"But you haven't recovered yet`.
- `0068091`: spoken lines wrapped in `<<>>` (c19 n20/n23, c21 n4), Efeliah's telepathy in speech quotes (c17 n7).

**Detect.** For each `$X"..."` check X against the speaker named next to it; `<<` only for thought and telepathy; grep
`[$#]` in `desc` and reply `line`.

## D9. Characters outside CP437  (B)

- `523b1d2`: 31 ellipsis characters and 6 em dashes. `"Not as far as we know.# Anyway—"` -> `Anyway..."`; `kind…` -> `kind...`.
- `Ø` in `Øder` is kept on purpose (CP437 has no `Ø`; "measure it on the Steam Deck").

**Detect.** Encode every player-facing string as cp437; anything that fails. Currently only the ten `Ø` remain (verified by script).

## D10. Choices that are not choices  (A2, B)

**Mistake.** Options that differ only in wording and reach the same node with the same output; one-option menus; failure
text identical to success text.
**Why.** The author's rule, `2421014`: convergence is legitimate when the options "differ in who Kriss is being" (c2's
bluster or apology). When they differ only in wording, collapse to a single reply, or make a real branch from a second
strand the source has.

- `2421014` c16 node 9: `"\"What happened?\""` and `"\"A city that never knew war... how did the Horde ever reach it?\""`, both `"nextline": "attack"`, became a real branch (`"\"Born for it? Like your people were born for the mountains?\""` -> `bloodline`). Six other pairs collapsed to one reply. "a reported 10 decision points ... becomes an honest 4".
- `9a06051` c14 node 900: `"Let the ascent carry you."` / `"Try to steady yourself as you climb."`, both `"childid": 901`, collapsed to a continue.
- `9a06051` c11: four Surge failure messages "byte-identical to their success messages".

**Detect.** Reply sets or choice sets whose targets are all equal (script: SAME-TARGET). Then read the two arms: is the
difference who Kriss is, or only phrasing?

## D11. Pacing: words per decision and two reveals on one screen  (A1, B)

- The program's own metric: 3,232 words per player decision across c11-c24 in the draft; target 600.
- A1, `ea2aedc`: the author split c17 node 4 after `$g\"We are not alone.\"$C##` so the swarm gets its own screen (new node 41), and node 13 after Smiurl's catch (new 131). `2421014` split c16 node 6 after the echo (new 20).

**Detect.** Count words between real decisions (excluding D10 fakes). In long Story nodes look for a line that is a
cliffhanger with text after it.

## D12. Flags written and never read  (B)

- `9a06051`: `edzzenclose`, `guardBaton`, `foundLocker`, `securedRigging` removed as "dead in every chapter that awarded them"; Math's amplifier was promised and never granted; a test passed only because the flag was spelled `mathAmplifier` and the test asked for `amplifier`.

**Detect.** Collect every `gainitem` and every condition `item` across all 24 chapters and diff the sets. Today only
`daggerReplica` and `heardRockHistory` are unread, both on the test's reasoned allow-list (verified by script).

## D13. Unfair input  (B)

- `dade86e` c15 node 19: prizes claimable only by typing an object the player had no way to know (`take sphere`), and an ungated `leave`.
- `9a06051` c18 node 181: "the only guess-and-die in c11-c24: two options, nothing to tell them apart, one instantly fatal", and it carried `"isclosing": true`, ejecting to the main menu.

**Detect.** For each Action: is every required noun on screen, and is `verbs[0]`/`objs[0]` (what TAB shows) sensible?
For each fatal or costly option: what on screen tells the player?

## D14. The writer agent's voice  (A1, A2)

**Mistake.** A small set of mannerisms repeated until they become the texture of the prose.
**Why.** They are not the author's voice. Measured: the stage direction "says it" occurs **2 times in c1-c10** (the
author's own chapters) and **about 90 times in c12-c24**. Wherever the author reviewed by hand he removed it.

- A1 `ea2aedc` c17 node 5: `"comment": "You say it, perhaps not quietly enough."` -> `"You say, perhaps not quietly enough."`; `"He says it without inflection, looking at the creature on the bar."` -> `"He ironizes without inflection, looking at the creature on the bar."`
- A2 `2421014` c16: `"You say it, grinning."` -> `"You tease him."`; `"He says it, offended, while the others chuckle."` -> `"He retorts, while the others chuckle."`; `It is an innocent question.#\nYou say it easily, curious, the way you might ask...` -> `It is an innocent question,#\nasked easily, the way you might ask...`
- A1 `ea2aedc` c17 node 1, the narrator's joke had been put inside Kriss's thought: `$c<<I have a bad feeling about this.#\nSmiurl has already said this out loud.# I choose to keep mine internal.>>$C` -> `$c<<I have a bad feeling about this.>>$C#\n\nSmiurl has already implied this out loud.# You choose to keep it for yourself.`
- A1 small trims: `breathing.` -> `breathing heavy.`; `follows you up it` -> `follows you up`; `"...what?"` -> `"...# What??"`; `the Edzzen` -> `the 'Edzzen'` on first hearing.

Related habits visible in the uncorrected chapters: "the way you would ..." similes attached to speech tags, aphoristic
glosses after a plain statement, wry understatement at moments of danger.

**Detect.** `\b(he|she|you) says? it\b`; `the way (you|she|he)`; `which is ` clauses that explain the sentence before;
`<<...>>` thoughts containing third-person observations.

## D15. Engine traps the content walked into  (B)

- Dialogue arrow-key redraw rewinds to the previous break: adjacent reply blocks ate keypresses (`0068091`); a skipped branch arm without a `break` is redrawn (`2421014`).
- `selectedRow` is shared across a node's reply blocks: a 3-reply block followed by a 2-reply block indexed past the list (`b6dab51`, c21 node 4).
- `alttext` on a Choice hub "shows one frame and then flips" because `WaitForChoice` re-renders `text` (`38305fe`).
- `islast` + `isclosing` on a death node (`9a06051`); a duel the player must lose cannot be a Fight node (`38305fe`).

**Detect.** Script checks in this review: Dialogue nodes ending without a pause, alttext on Choice nodes, same-target
replies, raw markup in `desc`/reply.

## D16. Wrong word, typo, mistranslation  (B)

- `523b1d2` c19 node 5: `who has always been close to you,\nclosed to each of you` -> `close`.

**Detect.** Read aloud; compare proper nouns with the source and with c1-c10.

---

## Frequency in the correction history (what the agent did most)

Ranked by how much of the corrective work each class consumed (my judgment from diff size and commit count; **inferred**):

1. **D11 + D7: scenes written as prose to watch, not play.** Twelve of the twenty commits are "becomes playable".
2. **D2: dropped source beats**, including two entire source chapters.
3. **D10: fake choices**, introduced by the *fixing* agents while chasing the density metric, then removed (`38305fe`, `9a06051`, `2421014`).
4. **D3 / D4 / D5: who, what can be seen, continuity.** Found only when the author read a chapter himself against the source (c17). No agent audit caught them. This is the class most likely to be still sitting in c18-c24.
5. **D1: invention.**
6. **D14: voice**, corrected only by hand, in two chapters.
7. D6, D8, D9, D12, D13, D15, D16: mechanical, mostly already swept.

A caution that follows from item 3: several agent passes optimised "words per decision" and produced decisions that
were not decisions. Treat any reported decision count in a commit message as a claim to re-verify, not a fact.
