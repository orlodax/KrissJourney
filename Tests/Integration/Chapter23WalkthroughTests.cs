using System;
using System.Linq;
using System.Threading.Tasks;
using KrissJourney.Kriss.Models;
using KrissJourney.Kriss.Nodes;
using KrissJourney.Kriss.Services;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace KrissJourney.Tests.Integration;

/// <summary>
/// Drives c23 ("THE FAREWELL"), substantially rewritten by this batch, on the
/// <see cref="ChapterWalkthroughTestBase"/> harness.
///
/// Its centrepiece is the one duet Surge in the game: node 9 carries duetpattern ".S", so half
/// the row is Saberinne's and resolves on her own beat, and with drain and penalty both at zero
/// it cannot be lost - only stalled. That makes it the one Surge a test cannot play by queuing
/// the whole row at once, since everything pressed on her glyphs is swallowed; see
/// PlayAlternatingDuetSurgeAsync, which presses one glyph per turn off the caret's colour.
/// </summary>
[TestClass]
public class Chapter23WalkthroughTests : ChapterWalkthroughTestBase
{
    const string MergeSuccessMarker = "That enormous power lifts toward the sky";

    [TestMethod]
    [Timeout(300000)]
    public void FullMerge_SaysEveryFarewellPlaysTheDuetAndSweepsTheArmyAway()
    {
        GameEngine engine = BuildScopedEngine(23);
        SetCurrentChapter(engine, 23);

        Task script = Task.Run(async () =>
        {
            int idx = 0;

            idx = await ContinueAsync(idx);                                          // node 1 -> node 2

            // Node 2 has no reply any more: the announcement alternates Saberinne and Kriss as in the
            // source, and runs straight to the break after Kriss's "Tomorrow, at dawn".
            idx = await ContinueAsync(idx);                                          // node 2: Kriss's "Tomorrow, at dawn" break
            idx = await ContinueAsync(idx);                                          // node 2: Smiurl's childid line -> node 3

            idx = await ChooseAsync(idx, "Answer at once, before the presentiment can land."); // node 3: Theo's farewell
            idx = await ContinueAsync(idx);                                          // node 3 -> node 4

            // Corolla's and Efeliah's farewells are plain lines now, as in the source: no mood prompt.
            idx = await ContinueAsync(idx);                                          // node 4: Corolla's whisper, childid line -> node 5
            idx = await ContinueAsync(idx);                                          // node 5: Efeliah's goodbye, childid line -> node 6

            idx = await ChooseAsync(idx, "Hug him back before he lets go.");          // node 6: Smiurl's farewell
            idx = await ContinueAsync(idx);                                          // node 6: "farewellclose" childid line -> node 7

            idx = await ChooseAsync(idx, "Tell her she could not keep it from you for long."); // node 7 -> "presssecret" -> "tomorrow"
            idx = await ContinueAsync(idx);                                          // node 7: Saberinne's childid line -> node 8

            idx = await ContinueAsync(idx);                                          // node 8 -> node 9

            idx = await ContinueAsync(idx);                                          // node 9: "Let go!"
            idx = await PlayAlternatingDuetSurgeAsync(idx, glyphCount: 20, barLabel: "ONE"); // the merge's bar is not "RAGE"
            idx = await WaitForOutputIndexAsync(MergeSuccessMarker, idx, timeoutMs: 30000);
            idx = await ContinueAsync(idx);                                          // node 9: success message -> node 10

            // The army sequence is narration throughout. The source's two moments of volition, the
            // hesitation before the first act (node 10) and the troubled heart before the vortex
            // (node 13), each get a screen of their own and a key press, not a one-option menu.
            idx = await ContinueAsync(idx);                                          // node 10 -> node 101
            idx = await ContinueAsync(idx);                                          // node 101 -> node 11
            idx = await ContinueAsync(idx);                                          // node 11 -> node 12
            idx = await ContinueAsync(idx);                                          // node 12 -> node 13

            idx = await ContinueAsync(idx);                                          // node 13 -> node 14
            idx = await ContinueAsync(idx);                                          // node 14 -> node 15
            idx = await ContinueAsync(idx);                                          // node 15 -> node 16

            // Node 16 is four screens now, one per reveal, instead of one unbroken scroll.
            idx = await ContinueAsync(idx);                                          // node 16: break after "her pain is your pain"
            idx = await ContinueAsync(idx);                                          // node 16: break after the friends' minds
            idx = await ChooseAsync(idx, "Go looking in her mind for the reason.");   // node 16 -> "whyreach" -> "risksrun"
            idx = await ContinueAsync(idx);                                          // node 16: break after "millennia and universes apart"
            idx = await ContinueAsync(idx);                                          // node 16: islast final line -> StartNextChapter(24)
        });

        RunWalkToChapterEnd(engine, script, startNodeId: 1, expectedNextChapterId: 24, scriptTimeoutSeconds: 240);

        string output = Terminal.GetOutput();
        Assert.IsTrue(output.Contains("CHAPTER 23"), "Should have rendered c23's own header at node 1.");
        Assert.IsTrue(output.Contains("As I too told you earlier, our minds can merge, perfectly,"),
            "The merge is announced on the terrace before Saberinne says what the entity would be.");
        Assert.IsTrue(output.Contains("It would keep what makes each of us who we are"),
            "Saberinne concludes with what the entity would be.");
        Assert.IsFalse(output.Contains("And what would we become?") || output.Contains("And what would that let us do?"),
            "Kriss announced the merge himself: he must not ask what it is.");
        Assert.IsTrue(output.Contains("This is my farewell."), "Theo's farewell must land.");
        Assert.IsTrue(output.Contains("the way a hand comes back from something hot."), "Should take Theo's brush-it-off branch.");
        Assert.IsTrue(output.Contains("She smiles at that, and does not deny it,"), "Should press Saberinne about the secret at node 7.");
        int whisper = output.IndexOf("Don't get hurt.", StringComparison.Ordinal);
        int drawsBack = output.IndexOf("Then she draws back slowly, her hands lingering in yours.", StringComparison.Ordinal);
        Assert.IsTrue(whisper >= 0 && drawsBack > whisper, "Corolla whispers in his ear before she draws back ('Poi si stacco'').");
        Assert.IsTrue(output.Contains("Efeliah looks at you with infinite melancholy in her eyes."), "'con infinita malinconia negli occhi'.");
        Assert.IsFalse(output.Contains("the composure cracks completely") || output.Contains("You let her go at her own pace")
            || output.Contains("until she is the one who glances away") || output.Contains("You say nothing, and she seems to prefer it"),
            "Corolla's and Efeliah's farewells carry no reply and none of the behaviour the arms invented for them.");
        Assert.IsTrue(output.Contains("You catch him properly this time"), "Should take Smiurl's returned-hug branch.");
        Assert.IsTrue(output.Contains("Neither will I."), "Both Smiurl branches converge on the same closing line.");
        int question = output.IndexOf("Do you think so too, that I will never see them again?", StringComparison.Ordinal);
        int answer = output.IndexOf("Who can say, Kriss?", StringComparison.Ordinal);
        Assert.IsTrue(question >= 0 && answer > question && !output.Substring(question, answer - question).Contains("[CONSOLE CLEARED]"),
            "Saberinne's answer shares the screen with Kriss's question: no break between them.");
        Assert.IsTrue(output.Contains("Time will bring you answers"), "Node 7's \"tomorrow\" line closes the last night.");
        Assert.IsTrue(output.Contains(MergeSuccessMarker), "The duet Surge at node 9 should have been played out to its end.");
        Assert.IsTrue(output.Contains("[DarkCyan]ONE   [/DarkCyan]"), "The merge's bar carries its own label and colour.");
        Assert.IsFalse(output.Contains("RAGE") || output.Contains("Let it out!"), "The merge is not rage: none of the rage framing may show in c23.");
        Assert.IsFalse(output.Contains("it hesitates.#\nThen") || output.Contains("it begins."),
            "The hesitation is no longer spent inside the Surge's success message.");
        int hesitates = output.IndexOf("For only a moment, the thing you have become hesitates.", StringComparison.Ordinal);
        int panic = output.IndexOf("The deepest and most total panic floods the minds", StringComparison.Ordinal);
        Assert.IsTrue(hesitates >= 0 && panic > hesitates,
            "'Esito' solo un momento, poi ... agi'': the hesitation comes before the panic, not after it.");
        Assert.IsTrue(output.Contains("Then, exercising nothing more than your will, you act."), "The first act follows the hesitation.");
        Assert.IsTrue(output.Contains("but at their own allies, who now turn on them in fury."), "The archers' volley falls on their allies, as in the source.");
        Assert.IsTrue(output.Contains("At that sight, your heart is troubled."), "'A quella vista il suo cuore si turbo'': the second moment of volition.");
        Assert.IsTrue(output.Contains("With one last impulse, you will that ruin swept from before you."), "The last impulse is narrated.");
        Assert.IsFalse(output.Contains("You know his name.") || output.Contains("how closely it intends")
            || output.Contains("whether you mean to be present") || output.Contains("the comfort of not having seen"),
            "The novel's entity carries no guilt for the rout: none of the invented interiority may show.");
        Assert.IsTrue(output.Contains("An enormous black vortex descends"), "Should reach the vortex, now Story node 14.");
        Assert.IsTrue(output.Contains("Elder Long perceives the pulse"), "The c8 callback at node 15 must survive.");
        Assert.IsTrue(output.Contains("The process is now irreversible."), "Should reach the separation at node 16.");
        Assert.IsTrue(output.Contains("They think of you as a brother."),
            "'Lo consideravano come un fratello' is all four companions, not Corolla alone.");
        Assert.IsTrue(output.Contains("as it is in Smiurl's tiny one."),
            "Kriss's image is stamped in Smiurl's own heart too ('come in quello piccolino di Smiurl').");
        Assert.IsFalse(output.Contains("Corolla considers you a brother") || output.Contains("he keeps for Smiurl"),
            "The old reading gave the brother to Corolla alone and left Smiurl out of the vision.");
        Assert.IsTrue(output.Contains("You go looking, and she does not stop you,"), "Should take node 16's first reply.");
        Assert.IsTrue(output.Contains("Never."), "Should reach the chapter's last exchange.");
        Assert.IsTrue(output.Contains("It is your own world you belong to..."),
            "'E' al tuo mondo che appartieni': Saberinne, on Noi-Hert, must not call this world his.");
        Assert.IsTrue(output.Contains("Great pain in that sentence."), "The source counts no words ('in quella frase').");
        Assert.IsTrue(output.Contains("You say it together, both of you, not without fear."),
            "'dissero entrambi, non senza timore' belongs to the leap into the unknown.");
        Assert.IsTrue(output.Contains("You say it in a single voice,"),
            "'dissero in una sola voce' belongs to the vow, which is one line said by both.");
        Assert.IsTrue(output.Contains("the two of you vanish in a blinding flash of light."),
            "'sparirono' is plural: Saberinne leaves too.");

        Assert.IsFalse(output.Contains("because refusing it is the last thing you have left to give him."), "Never Theo's other branch.");
        Assert.IsFalse(output.Contains("You let him step back on his own terms"), "Never Smiurl's other branch on this walk.");
        Assert.IsFalse(output.Contains("You leave her the one thing she has asked to keep,"), "Never node 7's other branch.");
        Assert.IsFalse(output.Contains("You ask nothing further."), "Never node 16's other branch.");
    }

    /// <summary>
    /// The other option of every farewell that still has one (Theo's, Smiurl's, the last night). Stops at the Surge's own prompt rather than replaying
    /// the duet, which the walk above already covers.
    /// </summary>
    [TestMethod]
    [Timeout(120000)]
    public void AlternateFarewells_TakeTheOtherHalfOfEveryGoodbye()
    {
        GameEngine engine = BuildScopedEngine(23);
        SetCurrentChapter(engine, 23);

        Task script = Task.Run(async () =>
        {
            int idx = 0;

            idx = await ContinueAsync(idx);                                          // node 1 -> node 2

            idx = await ContinueAsync(idx);                                          // node 2: break
            idx = await ContinueAsync(idx);                                          // node 2 -> node 3

            idx = await ChooseAsync(idx, "Let it land, and refuse it anyway.", ConsoleKey.DownArrow); // node 3 -> "theohold"
            idx = await ContinueAsync(idx);                                          // node 3 -> node 4

            idx = await ContinueAsync(idx);                                          // node 4 -> node 5 (no reply)
            idx = await ContinueAsync(idx);                                          // node 5 -> node 6 (no reply)

            idx = await ChooseAsync(idx, "Let him have this on his own terms.", ConsoleKey.DownArrow);
            idx = await ContinueAsync(idx);                                          // node 6 -> node 7

            idx = await ChooseAsync(idx, "Tell her not to say it. Not tonight.", ConsoleKey.DownArrow); // node 7 -> "leavesecret"
            idx = await ContinueAsync(idx);                                          // node 7 -> node 8

            idx = await ContinueAsync(idx);                                          // node 8 -> node 9 (Surge), prompt left unanswered

            await WaitForOutputIndexAsync("Space and time lose part of their meaning.", idx);
        });

        RunWalkToUnansweredPrompt(engine, script, startNodeId: 1);

        string output = Terminal.GetOutput();
        Assert.IsTrue(output.Contains("because refusing it is the last thing you have left to give him."), "Should take Theo's hold-it branch.");
        Assert.IsTrue(output.Contains("We don't care in the least!"), "Corolla's farewell plays through with no reply to pick.");
        Assert.IsTrue(output.Contains("I don't know why, but I feel that Theo is right..."), "So does Efeliah's.");
        Assert.IsTrue(output.Contains("You let him step back on his own terms"), "Should take Smiurl's other branch.");
        Assert.IsTrue(output.Contains("You leave her the one thing she has asked to keep,"), "Should take node 7's leave-it branch.");
        Assert.IsTrue(output.Contains("Neither will I."), "The farewells still converge on the same closing line.");
        Assert.IsTrue(output.Contains("It would keep what makes each of us who we are"), "Node 2 plays through with no reply to pick.");

        Assert.IsFalse(output.Contains("the way a hand comes back from something hot."), "Never Theo's first branch on this walk.");
        Assert.IsFalse(output.Contains("You catch him properly this time"), "Never Smiurl's first branch on this walk.");
        Assert.IsFalse(output.Contains("She smiles at that, and does not deny it,"), "Never node 7's first branch on this walk.");
    }

    /// <summary>
    /// Structural pass, plus the two things about node 9 that make it the game's odd Surge out:
    /// it is a duet, and it is unfailable by tuning rather than by routing.
    /// </summary>
    [TestMethod]
    public void Chapter23Structure_TheMergeIsADuetThatCannotBeLost()
    {
        Chapter chapter = GetScopedChapters(BuildScopedEngine(23)).Single();

        Assert.AreEqual(23, chapter.Id, "The Id field inside c23.json must match its filename.");
        ChapterStructureAssertions.AssertReferencesResolve(chapter);
        ChapterStructureAssertions.AssertChapterEndsAt(chapter, endsAtNodeId: 16);

        SurgeNode merge = (SurgeNode)chapter.Nodes.Single(n => n.Id == 9);
        Assert.AreEqual(".S", merge.Challenge.DuetPattern, "The merge is the one Surge Saberinne plays half of.");
        Assert.AreEqual(0f, merge.Challenge.DrainRate, "Zero drain: the merge cannot be lost by hesitating.");
        Assert.AreEqual(0f, merge.Challenge.Penalty, "Zero penalty: nor by pressing the wrong arrow.");
        Assert.IsNull(merge.Challenge.FailureChildId, "With nothing to fail, there is nowhere for a failure to route.");
        Assert.IsFalse(merge.Challenge.BufferInput,
            "This instance has not opted into buffering: a press on one of her glyphs is still swallowed here.");

        // The army sequence used to be five Choice nodes in a row, then two, each offering two
        // framings of a beat the player could not change, told through a guilt the novel does not
        // have. What is left is the source's two moments of volition (ch. XXIV: "Esito' solo un
        // momento", "A quella vista il suo cuore si turbo'"), each a Story beat on its own screen:
        // neither a pair of framings nor a one-option menu (D10; 9a06051 removed one from c15).
        foreach ((int step, int next) in new[] { (10, 101), (13, 14) })
        {
            NodeBase node = chapter.Nodes.Single(n => n.Id == step);
            Assert.IsInstanceOfType<StoryNode>(node, $"Army step {step} is narration, not a menu.");
            Assert.AreEqual(next, node.ChildId, $"Army step {step} should lead to {next}.");
        }

        Assert.IsFalse(chapter.Nodes.OfType<ChoiceNode>().Any(), "c23 has no Choice node left: nothing in it is a menu.");

        Assert.AreEqual(11, chapter.Nodes.Single(n => n.Id == 101).ChildId, "The panic leads on to the weapons.");
        Assert.IsFalse(chapter.Nodes.Any(n => n.Id is 102 or 131 or 132), "The invented framings are gone.");
        StringAssert.EndsWith(((SurgeNode)chapter.Nodes.Single(n => n.Id == 9)).Challenge.SuccessMessage, "could not begin to conceive.",
            "The Surge's success message stops before the hesitation, which belongs to node 10.");

        // The announcement on the terrace alternates speakers as the source does: Saberinne, Kriss
        // ("Il nostro arrivo"), Saberinne (the siege), Kriss ("Come anch'io vi ho detto prima": the
        // merge is his to announce, he told them in c22), Saberinne (the entity), Kriss (dawn).
        DialogueNode terrace = (DialogueNode)chapter.Nodes.Single(n => n.Id == 2);
        CollectionAssert.AreEqual(
            new[] { EnCharacter.Saberinne, EnCharacter.Kriss, EnCharacter.Saberinne, EnCharacter.Kriss, EnCharacter.Saberinne, EnCharacter.Kriss },
            terrace.Dialogues.Take(6).Select(d => d.Actor).ToArray(),
            "Node 2's announcement must alternate Saberinne and Kriss.");
        StringAssert.StartsWith(terrace.Dialogues[3].Line, "As I too told you earlier, our minds can merge",
            "The merge line belongs to Kriss.");
        Assert.IsTrue(terrace.Dialogues.Take(6).All(d => d.Replies == null || d.Replies.Count == 0),
            "Kriss does not ask what the merge is: he announced it himself.");

        // "Perche'?" si chiese: Kriss asks himself, so it is a thought in the narration, not an
        // actor-less line (which the engine prints as quoted speech in the narrator's colour).
        DialogueNode separation = (DialogueNode)chapter.Nodes.Single(n => n.Id == 16);
        Assert.IsFalse(separation.Dialogues.Any(d => d.Line == "Why?"), "\"Why?\" is not a spoken line.");
        Assert.IsTrue(separation.Dialogues.Any(d => d.Comment != null && d.Comment.StartsWith("$c<<Why?>>$C")),
            "\"Why?\" is Kriss's own thought, in his colour.");

        // One key press between the four reveals of the last scene (he must go back; the friends'
        // minds; she runs the same risk; the vow), so none of them scrolls away unread.
        Assert.AreEqual(3, separation.Dialogues.Count(d => d.Break), "Node 16 breaks three times.");

        foreach (int narrated in new[] { 11, 12, 14, 15 })
            Assert.IsInstanceOfType<StoryNode>(chapter.Nodes.Single(n => n.Id == narrated),
                $"Node {narrated} was a Choice with nothing to decide; this batch made it narration and it must stay that way.");
    }

    /// <summary>
    /// The last decision in the game, taken the other way. The alternate-farewells walk stops at
    /// the Surge, so nothing else reaches node 16, and its second reply needs a DownArrow to be
    /// picked at all. Enters at node 16 directly rather than replaying the duet a second time.
    /// </summary>
    [TestMethod]
    [Timeout(120000)]
    public void AskingNothingAtTheEnd_StillGetsTheReasonAndStillEndsTheChapter()
    {
        GameEngine engine = BuildScopedEngine(23);
        SetCurrentChapter(engine, 23);

        Task script = Task.Run(async () =>
        {
            int idx = 0;

            idx = await ContinueAsync(idx);                                          // node 16: break after "her pain is your pain"
            idx = await ContinueAsync(idx);                                          // node 16: break after the friends' minds
            idx = await ChooseAsync(idx, "Ask nothing more, and let it come or not.", ConsoleKey.DownArrow); // -> "whywait" -> "risksrun"
            idx = await ContinueAsync(idx);                                          // node 16: break after "millennia and universes apart"
            idx = await ContinueAsync(idx);                                          // node 16: islast final line -> StartNextChapter(24)
        });

        RunWalkToChapterEnd(engine, script, startNodeId: 16, expectedNextChapterId: 24);

        string output = Terminal.GetOutput();
        Assert.IsTrue(output.Contains("You ask nothing further."), "Should take node 16's second reply.");
        Assert.IsTrue(output.Contains("the way her pain reaches you:"),
            "Refusing to ask must not cost the revelation: it arrives unoffered instead.");
        Assert.IsTrue(output.Contains("The same risks you run, I run."), "Both replies converge on 'risksrun'.");
        Assert.IsTrue(output.Contains("the two of you vanish in a blinding flash of light."), "The chapter still ends on the joint vow and the flash.");

        Assert.IsFalse(output.Contains("You go looking, and she does not stop you,"), "Never the reaching branch on this walk.");
    }
}
