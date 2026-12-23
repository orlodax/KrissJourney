using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using KrissJourney.Kriss.Helpers;
using KrissJourney.Kriss.Models;
using KrissJourney.Kriss.Nodes;
using KrissJourney.Kriss.Services;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace KrissJourney.Tests.Integration;

/// <summary>
/// Drives c19 ("THE UNDERWATER MUTANTS"), substantially rewritten by this batch, through a real
/// <see cref="GameEngine"/>/TerminalMock pair on the <see cref="ChapterWalkthroughTestBase"/>
/// harness. It is the heaviest chapter in the back half to walk: it carries a Surge (the
/// door-punch at node 5, a random 11-glyph row), a Fight (the grotto at node 19), the apnea
/// swim, and the bearing puzzle that hands c20 its lostDayAtSea flag.
///
/// The full walk plays all of them; two shorter walks start mid-chapter to cover the apnea
/// branches the full one does not take, without paying for a second Fight.
/// </summary>
[TestClass]
public class Chapter19WalkthroughTests : ChapterWalkthroughTestBase
{
    [TestMethod]
    [Timeout(300000)]
    public void FullEscape_PunchesTheDoorSurfacesCleanWinsTheGrottoAndCallsWest()
    {
        GameEngine engine = BuildScopedEngine(19);
        SetCurrentChapter(engine, 19);

        Task script = Task.Run(async () =>
        {
            int idx = 0;

            idx = await ContinueAsync(idx);                                          // node 1 -> node 2
            idx = await ContinueAsync(idx);                                          // node 2 -> node 3
            idx = await ContinueAsync(idx);                                          // node 3: childid line -> node 4

            idx = await ContinueAsync(idx);                                          // node 4: break after Corolla's "fish-men" line
            idx = await ContinueAsync(idx);                                          // node 4: break after Corolla's "I'm sorry..."
            idx = await ContinueAsync(idx);                                          // node 4: break after Smiurl's lore
            idx = await ContinueAsync(idx);                                          // node 4: no reply now; Smiurl's childid line -> node 5

            idx = await ContinueAsync(idx);                                          // node 5: "Let it out!"
            idx = await PlaySurgeToVictoryAsync(idx, glyphCount: 11);
            idx = await WaitForOutputIndexAsync("you begin to scream, and your hand snaps forward", idx, timeoutMs: 15000);
            idx = await ContinueAsync(idx);                                          // node 5: success message -> node 6

            idx = await ContinueAsync(idx);                                          // node 6 -> node 7
            idx = await ContinueAsync(idx);                                          // node 7: break once Efeliah is free and sits up
            idx = await ContinueAsync(idx);                                          // node 7: Kriss's childid line -> node 8
            idx = await ContinueAsync(idx);                                          // node 8 -> node 9
            idx = await ContinueAsync(idx);                                          // node 9 -> node 91
            idx = await ContinueAsync(idx);                                          // node 91 -> node 10
            idx = await ContinueAsync(idx);                                          // node 10 -> node 11
            idx = await ContinueAsync(idx);                                          // node 11 -> node 12

            idx = await ChooseAsync(idx, "Long, steady strokes. Pace yourself.");     // node 12 -> node 1201
            idx = await ChooseAsync(idx, "Keep the same steady rhythm.");             // node 1201 -> node 1211
            idx = await ContinueAsync(idx);                                          // node 1211 -> node 1220
            idx = await ContinueAsync(idx);                                          // node 1220 -> node 1221
            idx = await ContinueAsync(idx);                                          // node 1221: childid line -> node 15

            idx = await ContinueAsync(idx);                                          // node 15 -> node 16
            idx = await ContinueAsync(idx);                                          // node 16: Efeliah's childid line -> node 17
            idx = await ContinueAsync(idx);                                          // node 17 (a Story node now) -> node 18
            idx = await ContinueAsync(idx);                                          // node 18 -> node 19

            idx = await ContinueAsync(idx);                                          // node 19: "Prepare to fight!"
            idx = await DriveFightAsync(idx, "You roll on the ground, pull a steel cable", qteLength: 38);
            idx = await ContinueAsync(idx);                                          // node 19: victory message -> node 20

            idx = await ContinueAsync(idx);                                          // node 20: Kriss's "Can't be that complicated." break
            idx = await ContinueAsync(idx);                                          // node 20: childid line -> node 21

            idx = await ContinueAsync(idx);                                          // node 21: Corolla's break
            idx = await ContinueAsync(idx);                                          // node 21: childid line -> node 210

            idx = await ChooseAsync(idx, "West. It is setting.");                     // node 210 -> node 2101
            idx = await ContinueAsync(idx);                                          // node 2101: Kriss's childid line -> node 211
            idx = await ContinueAsync(idx);                                          // node 211: Smiurl's childid line -> node 22

            idx = await ContinueAsync(idx);                                          // node 22: break after Efeliah's account of the machine
            idx = await ContinueAsync(idx);                                          // node 22: no reply now; Smiurl's childid line -> node 221
            idx = await ContinueAsync(idx);                                          // node 221 (the laughter stops) -> node 23

            idx = await ContinueAsync(idx);                                          // node 23 (islast) -> StartNextChapter(20)
        });

        RunWalkToChapterEnd(engine, script, startNodeId: 1, expectedNextChapterId: 20, scriptTimeoutSeconds: 240);

        string output = Terminal.GetOutput();
        Assert.IsTrue(output.Contains("CHAPTER 19"), "Should have rendered c19's own header at node 1.");
        // Node 4: Corolla's slip is hers, as in the source; no reply of the player's picks her line.
        int slip = output.IndexOf("You mean these monsters are crossbreeds made in a test tube?", StringComparison.Ordinal);
        int sorry = output.IndexOf("\"I'm sorry...\"", StringComparison.Ordinal);
        int leaveIt = output.IndexOf("Leave it, it's nothing...", StringComparison.Ordinal);
        Assert.IsTrue(slip >= 0 && slip < sorry && sorry < leaveIt, "Corolla slips, apologises, and Smiurl waves it off.");
        Assert.IsTrue(output.Contains("you begin to scream, and your hand snaps forward"), "The Surge at node 5 should have been won.");
        // Node 17: under harpoon fire, beside a hull the source says they cannot get near, nobody
        // searches the wreck; and the source is explicit that the minisub holds nothing to eat or drink.
        int harpoon = output.IndexOf("something like a harpoon gun", StringComparison.Ordinal);
        int corridor = output.IndexOf("A side corridor, low and curved", StringComparison.Ordinal);
        Assert.IsTrue(harpoon >= 0 && harpoon < corridor, "The harpoon shot leads straight into the side corridor.");
        Assert.IsFalse(output.Contains("a few things are worth") || output.Contains("galley locker"),
            "The optional wreck search is gone.");
        Assert.IsTrue(output.Contains("nothing to eat or drink aboard"), "Node 21 states the source's fact without hedging.");
        Assert.IsTrue(output.Contains("You roll on the ground, pull a steel cable"), "The grotto fight should have been won.");
        Assert.IsTrue(output.Contains("\"Not a chance!\""), "Kriss refuses the booth and stays with Corolla, as in the source.");
        Assert.IsTrue(output.Contains("\"I am getting tired of this!\""), "Theo announces himself from the platform before coming down the stairs.");
        Assert.IsTrue(output.Contains("School was letting out, down there."), "On the west route Kriss gets as far as the school (node 2101).");
        Assert.IsTrue(output.Contains("South is there!"), "Smiurl finishes the deduction at node 211, as in the source.");
        Assert.IsTrue(output.Contains("It was not a natural phenomenon"), "Should reach Efeliah's storm revelation at node 22.");
        // Node 22: the source's "Sarebbe?" is a line of Kriss's, not two replies that led to the same place.
        int toTell = output.IndexOf("There is something I need to tell you.", StringComparison.Ordinal);
        int whichIs = output.IndexOf("\"Which is?\"", StringComparison.Ordinal);
        int storm = output.IndexOf("It was not a natural phenomenon", StringComparison.Ordinal);
        Assert.IsTrue(toTell >= 0 && toTell < whichIs && whichIs < storm, "Kriss asks, and Efeliah answers.");
        Assert.IsTrue(output.Contains("no less human than we are"), "Should reach the closing line at node 23.");

        // Node 10, source order: the water appears while the hostage is still held, Kriss sees its grin
        // beside him ("schiuso": parted, not closed), and only then lets it go.
        int water = output.IndexOf("a sound of water, under your feet", StringComparison.Ordinal);
        int grin = output.IndexOf("has parted its mouth in a kind of grin", StringComparison.Ordinal);
        int release = output.IndexOf("You let the mutant go.", StringComparison.Ordinal);
        Assert.IsTrue(water >= 0 && water < grin && grin < release,
            "In the tunnel the water comes first, then the hostage's grin, then its release.");

        // Nodes 9 and 91: in the source the party cannot go on and stands watching the city, until
        // Efeliah tears them away. They do not take it in at a run.
        int school = output.IndexOf("Children coming out of school...", StringComparison.Ordinal);
        int stop = output.IndexOf("You cannot go on.", StringComparison.Ordinal);
        int resume = output.IndexOf("You start running again.", StringComparison.Ordinal);
        Assert.IsTrue(school >= 0 && school < stop && stop < resume && resume < water,
            "The party stops to watch the city after the children come out, and runs again before the water.");
        Assert.IsFalse(output.Contains("you do not stop, cannot stop"), "The city is not seen on the run.");

        Assert.IsFalse(output.Contains("A full day gone"), "Calling west correctly must skip the wrong-bearing node (212).");
        Assert.IsFalse(output.Contains("You don't decide to let the air go."), "The steady swim must not touch the drowning node.");
    }

    /// <summary>
    /// The second stroke decides too. Pacing the swim and then sprinting for the air is the
    /// source's own swim ("Diede un'ultima bracciata, ormai non doveva mancare molto"): he drowns
    /// within sight of it and Theo brings him back. Starts at node 12 so the apnea puzzle can be
    /// covered without replaying the Surge and the Fight.
    /// </summary>
    [TestMethod]
    [Timeout(120000)]
    public void ApneaSwim_SteadyThenHard_DrownsWithinSightOfTheAir()
    {
        GameEngine engine = BuildScopedEngine(19);
        SetCurrentChapter(engine, 19);

        Task script = Task.Run(async () =>
        {
            int idx = 0;

            idx = await ChooseAsync(idx, "Long, steady strokes. Pace yourself.");     // node 12 -> node 1201
            idx = await ChooseAsync(idx, "The curve's close. Push harder now.", ConsoleKey.DownArrow); // node 1201 -> node 1212
            idx = await ContinueAsync(idx);                                          // node 1212 -> node 13
            idx = await ContinueAsync(idx);                                          // node 13 -> node 14
            idx = await ContinueAsync(idx);                                          // node 14: childid line -> node 15

            await WaitForOutputIndexAsync("You make for the portal at the top of the tunnel", idx);
        });

        RunWalkToUnansweredPrompt(engine, script, startNodeId: 12);

        string output = Terminal.GetOutput();
        int lastStroke = output.IndexOf("You give one last stroke.", StringComparison.Ordinal);
        int airGoes = output.IndexOf("You don't decide to let the air go.", StringComparison.Ordinal);
        Assert.IsTrue(lastStroke >= 0 && lastStroke < airGoes, "Node 1212's last stroke runs into the drowning at node 13.");
        Assert.IsTrue(output.Contains("If I'm alive, it's because of you."), "Theo brings him back at node 14.");
        Assert.IsFalse(output.Contains("You haul yourself past the last of the rising rock"),
            "The clean-exit node must not play on a drowning run.");
    }

    /// <summary>
    /// And the other way round: a swimmer who went off too hard can still save himself by easing
    /// off, so the second menu after a hard start is no longer a choice between two drownings.
    /// </summary>
    [TestMethod]
    [Timeout(120000)]
    public void ApneaSwim_HardThenEaseOff_SurfacesWithNothingToSpare()
    {
        GameEngine engine = BuildScopedEngine(19);
        SetCurrentChapter(engine, 19);

        Task script = Task.Run(async () =>
        {
            int idx = 0;

            idx = await ChooseAsync(idx, "Kick hard, straight for the light.", ConsoleKey.DownArrow); // node 12 -> node 1202
            idx = await ChooseAsync(idx, "Try to ease off. Save what's left.");       // node 1202 -> node 1213
            idx = await ContinueAsync(idx);                                          // node 1213 -> node 1220
            idx = await ContinueAsync(idx);                                          // node 1220 -> node 1221
            idx = await ContinueAsync(idx);                                          // node 1221 -> node 15

            await WaitForOutputIndexAsync("You make for the portal at the top of the tunnel", idx);
        });

        RunWalkToUnansweredPrompt(engine, script, startNodeId: 12);

        string output = Terminal.GetOutput();
        Assert.IsTrue(output.Contains("You force your arms to slow"), "Should take node 1213, the eased-off branch.");
        Assert.IsTrue(output.Contains("You haul yourself past the last of the rising rock"), "Should surface at node 1220.");
        Assert.IsFalse(output.Contains("If I'm alive, it's because of you"),
            "Surviving the swim must skip the drowning node entirely.");
    }

    /// <summary>
    /// Sprinting all the way drowns short of the curve, and drowning is not a Game Over: Theo
    /// brings him back and the chapter goes on through the same node 15.
    /// </summary>
    [TestMethod]
    [Timeout(120000)]
    public void ApneaSwim_HardThenHard_DrownsAndIsBroughtBack()
    {
        GameEngine engine = BuildScopedEngine(19);
        SetCurrentChapter(engine, 19);

        Task script = Task.Run(async () =>
        {
            int idx = 0;

            idx = await ChooseAsync(idx, "Kick hard, straight for the light.", ConsoleKey.DownArrow); // node 12 -> node 1202
            idx = await ChooseAsync(idx, "Keep kicking. No turning back now.", ConsoleKey.DownArrow); // node 1202 -> node 1214
            idx = await ContinueAsync(idx);                                          // node 1214 -> node 13
            idx = await ContinueAsync(idx);                                          // node 13 -> node 14
            idx = await ContinueAsync(idx);                                          // node 14: childid line -> node 15

            await WaitForOutputIndexAsync("You make for the portal at the top of the tunnel", idx);
        });

        RunWalkToUnansweredPrompt(engine, script, startNodeId: 12);

        string output = Terminal.GetOutput();
        Assert.IsTrue(output.Contains("your lungs stop"), "Should take node 1214, the all-out branch.");
        Assert.IsTrue(output.Contains("If I'm alive, it's because of you."), "Drowning must be survivable: Theo brings him back at node 14.");
        Assert.IsFalse(output.Contains("GAME OVER"), "The apnea swim is a branch, not a death.");
        Assert.IsFalse(output.Contains("You haul yourself past the last of the rising rock"), "The clean-exit node must not play on a drowning run.");
        Assert.IsTrue(output.Contains("You don't decide to let the air go."), "Node 13 should open on the loss of air.");
        Assert.IsFalse(output.Contains("Long strokes") || output.Contains("the curve arriving, then past it"),
            "A run that sprinted and gave out short of the curve must not then be told it paced itself past the curve.");
    }

    /// <summary>
    /// A wrong heading really costs a day: the sun sets within the hour, the night passes, and it
    /// is the next evening's low sun that Smiurl reads (the source's reasoning needs a sun in the
    /// sky), with the stars confirming him afterwards, as in the source. c20 reads the flag back
    /// as a whole lost day.
    /// </summary>
    [TestMethod]
    [Timeout(120000)]
    public void WrongBearing_LosesAWholeDayBeforeSmiurlReadsTheNextSunset()
    {
        GameEngine engine = BuildScopedEngine(19);
        SetCurrentChapter(engine, 19);

        Task script = Task.Run(async () =>
        {
            int idx = 0;

            idx = await ChooseAsync(idx, "East. It has just risen.", ConsoleKey.DownArrow); // node 210 -> node 212
            idx = await ContinueAsync(idx);                                          // node 212 -> node 22

            await WaitForOutputIndexAsync("There is something I need to tell you.", idx);
        });

        RunWalkToUnansweredPrompt(engine, script, startNodeId: 210);

        string output = Terminal.GetOutput();
        int sunset = output.IndexOf("The sun goes down within the hour", StringComparison.Ordinal);
        int nextEvening = output.IndexOf("It is the next evening, with the sun low again", StringComparison.Ordinal);
        int smiurl = output.IndexOf("keeps solar time, that is west.", StringComparison.Ordinal);
        int stars = output.IndexOf("When the sun dies and the sky fills with stars", StringComparison.Ordinal);
        Assert.IsTrue(sunset >= 0 && sunset < nextEvening && nextEvening < smiurl && smiurl < stars,
            "The wrong-bearing clock must run: first sunset, the next evening, Smiurl's low sun, then the stars.");
        Assert.IsTrue(output.Contains("A full day gone"), "The lost day is stated once it has really passed.");
        Assert.IsFalse(output.Contains("South is there!"), "A wrong heading must skip the correct-bearing node (211).");
    }

    /// <summary>
    /// The third answer is Kriss's own proposal in the source ("Perche' non aspettiamo fino al
    /// calar del sole?"): he cannot tell, and suggests waiting for the stars. It is at those words
    /// that Smiurl lights up, so this route costs nothing and reaches the same node 211.
    /// </summary>
    [TestMethod]
    [Timeout(120000)]
    public void WaitingForTheStars_IsKrissSourceProposal_AndSmiurlAnswersIt()
    {
        GameEngine engine = BuildScopedEngine(19);
        SetCurrentChapter(engine, 19);

        Task script = Task.Run(async () =>
        {
            int idx = 0;

            idx = await ChooseAsync(idx, "I can't tell. Wait for night: the others know the stars.",
                ConsoleKey.DownArrow, ConsoleKey.DownArrow);                         // node 210 -> node 2102
            idx = await ContinueAsync(idx);                                          // node 2102 -> node 211
            idx = await ContinueAsync(idx);                                          // node 211 -> node 22

            await WaitForOutputIndexAsync("There is something I need to tell you.", idx);
        });

        RunWalkToUnansweredPrompt(engine, script, startNodeId: 210);

        string output = Terminal.GetOutput();
        int proposal = output.IndexOf("Why don't we wait until the sun goes down?", StringComparison.Ordinal);
        int south = output.IndexOf("South is there!", StringComparison.Ordinal);
        Assert.IsTrue(proposal >= 0 && proposal < south, "Kriss proposes the stars, then Smiurl points south.");
        Assert.IsFalse(output.Contains("A full day gone"), "Deferring to the stars must not lose the day.");
    }

    /// <summary>
    /// Structural pass: ids unique, references resolve, one reachable islast, the apnea fork's
    /// four leaves land where the chapter's own recaps say they do, and the chapter's Fight node
    /// has a real calibrated Prowess rather than one inherited through the fallback.
    /// </summary>
    [TestMethod]
    public void Chapter19Structure_ApneaForkConvergesAndTheGrottoFightIsCalibrated()
    {
        Chapter chapter = GetScopedChapters(BuildScopedEngine(19)).Single();

        Assert.AreEqual(19, chapter.Id, "The Id field inside c19.json must match its filename.");
        ChapterStructureAssertions.AssertReferencesResolve(chapter);
        ChapterStructureAssertions.AssertChapterEndsAt(chapter, endsAtNodeId: 23);

        // Two survive, two drown, and both drownings rejoin the story rather than ending it. Each
        // second menu has one arm of each kind, so neither is a choice between two same outcomes.
        Assert.AreEqual(1220, chapter.Nodes.Single(n => n.Id == 1211).ChildId);
        Assert.AreEqual(13, chapter.Nodes.Single(n => n.Id == 1212).ChildId);
        Assert.AreEqual(1220, chapter.Nodes.Single(n => n.Id == 1213).ChildId);
        Assert.AreEqual(13, chapter.Nodes.Single(n => n.Id == 1214).ChildId);
        Assert.IsFalse(chapter.Nodes.OfType<DialogueNode>().SelectMany(n => n.Dialogues).Any(d => d.Replies?.Count > 0),
            "No Dialogue of c19 asks the player for a reply: node 22's two both led to the same line.");
        Assert.IsFalse(chapter.Nodes.Single(n => n.Id == 13).IsClosing, "Drowning here is a branch, not a Game Over.");

        Assert.IsFalse(chapter.Nodes.Any(n => n is ActionNode),
            "Node 17's search of the wreck (which gave nothing and read c18's storm-prep flags) was cut as unsourced.");
        Assert.IsTrue(chapter.Nodes.Any(n => n is FightNode), "c19 still holds the grotto fight.");
        Assert.IsTrue(ProwessHelper.IsDefined(19),
            "A chapter with a Fight node needs its own Prowess entry, not the nearest-chapter fallback.");

        // The bearing puzzle: one wrong answer (east), which costs the day c20 reads back. West and
        // "wait for the stars" each open with a different line of Kriss's (2101, 2102) and both hand
        // the deduction to Smiurl at node 211, without the flag.
        ChoiceNode bearing = (ChoiceNode)chapter.Nodes.Single(n => n.Id == 210);
        Assert.AreEqual(1, bearing.Choices.Count(c => c.ChildId == 212), "Exactly one heading is wrong.");
        Assert.IsTrue(bearing.Choices.Where(c => c.ChildId == 212).All(c => c.Effect?.GainItem == "lostDayAtSea"),
            "The wrong heading must set the flag c20 reads back.");
        List<Choice> sound = [.. bearing.Choices.Where(c => c.ChildId != 212)];
        CollectionAssert.AreEquivalent(new[] { 2101, 2102 }, sound.Select(c => c.ChildId).ToArray());
        Assert.IsTrue(sound.All(c => c.Effect == null), "Neither sound answer sets the flag.");
        foreach (Choice c in sound)
            Assert.AreEqual(211, ((DialogueNode)chapter.Nodes.Single(n => n.Id == c.ChildId)).Dialogues.Last().ChildId,
                "Both sound answers reach Smiurl's deduction.");
    }

    /// <summary>
    /// Who speaks, and how. In the source the mutants speak the party's language aloud and Kriss
    /// understands them from the first line; nobody translates. So the scientist's lines belong
    /// to the generic <see cref="EnCharacter.Person"/> actor, never to Kriss (whose colour made him
    /// threaten his own friends) and never to Efeliah's telepathy (which had her announce her own
    /// selection for the probe). Efeliah herself is telepathic only where the source says so:
    /// from the other room while she is held (nodes 3 and 4). Everything else she says in a
    /// Dialogue node of this chapter she says aloud.
    /// </summary>
    [TestMethod]
    public void Chapter19Speakers_TheScientistHasItsOwnVoice_AndEfeliahSpeaksAloudOutsideTheCell()
    {
        Chapter chapter = GetScopedChapters(BuildScopedEngine(19)).Single();

        List<DialogueLine> node3 = ((DialogueNode)chapter.Nodes.Single(n => n.Id == 3)).Dialogues;
        List<DialogueLine> node7 = ((DialogueNode)chapter.Nodes.Single(n => n.Id == 7)).Dialogues;

        string[] scientistLines =
        [
            "I think you will prove useful to us...",
            "The female first, the fair one.# To the psi probe.",
            "They will be here soon, and you will die...",
            "I don't know...",
            "Perhaps...# in the minisub area...",
        ];

        foreach (string text in scientistLines)
        {
            DialogueLine line = node3.Concat(node7).Single(d => d.Line == text);
            Assert.AreEqual(EnCharacter.Person, line.Actor, $"'{text}' is the scientist's own line.");
            Assert.IsFalse(line.IsTelepathy, $"'{text}' is spoken aloud.");
        }

        Assert.IsFalse(node7.Any(d => (d.PreComment ?? "").Contains("translates")), "Nobody translates for the mutants.");

        foreach (DialogueNode node in chapter.Nodes.OfType<DialogueNode>())
            foreach (DialogueLine line in node.Dialogues.Where(d => d.Actor == EnCharacter.Efeliah))
                Assert.AreEqual(node.Id is 3 or 4, line.IsTelepathy,
                    $"Node {node.Id}: Efeliah is telepathic from the probe room (nodes 3-4) and speaks aloud everywhere else.");
    }
}
