using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Threading.Tasks;
using KrissJourney.Kriss;
using KrissJourney.Kriss.Models;
using KrissJourney.Kriss.Services;
using KrissJourney.Tests.Infrastructure.Mocks;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace KrissJourney.Tests.Integration;

/// <summary>
/// Drives c16 ("THE ROAD SOUTH") through a real <see cref="GameEngine"/>/<see cref="TerminalMock"/>
/// pair, following the same pattern as <see cref="Chapter14And15WalkthroughTests"/>: the engine's own
/// blocking, recursive node.Load() -> AdvanceToNext -> GameEngine.LoadNode chain runs on the test
/// thread, while a background Task plays the part of the player, waiting for each prompt to actually
/// appear in the mock's output before answering it.
///
/// Node 16 is islast with no childid, so <see cref="KrissJourney.Kriss.Nodes.NodeBase.AdvanceToNext"/>
/// calls <see cref="GameEngine.StartNextChapter"/> unconditionally once its own "press a key" prompt is
/// answered. Since this engine's chapter list has been reflectively narrowed to just chapter 16 (c17
/// does not exist as adapted content yet), that surfaces as a clean, deterministic
/// ArgumentNullException from StartChapter ("Chapter with ID 17 not found.") - proof the walk reached
/// node 16 and nothing past it.
/// </summary>
[TestClass]
public class Chapter16WalkthroughTests
{
    const string ContinuePrompt = "Press a key to continue...";

    TerminalMock terminal;

    [TestInitialize]
    public void TestInitialize()
    {
        CommandLineOptions.IsDebug = true; // strips Typist's flow/pause delays
        terminal = new TerminalMock();
        TerminalFacade.SetTestTerminal(terminal);
    }

    /// <summary>
    /// Walks the whole chapter down the "push" branch of node 4's replies: Kriss presses
    /// Corolla on how she knows the distance to the coast, she explodes ("Leave me alone!"), and the
    /// evening camp opens the whole Øder backstory dialogue chain (nodes 9-11), Corolla's morning
    /// "Don't" exchange (node 13), and Efeliah's puzzlement over the pull south (node 15), ending at
    /// node 16's sighting of the coastal town.
    /// The walk carries c15's mathAmplifier on purpose: the novel never hears from Math again after
    /// ch. XV, so nothing in this chapter may read the flag, and the canyon talk (node 3) must follow
    /// node 2 directly, as the source's chapter XVI opens.
    /// </summary>
    [TestMethod]
    public void Chapter16PushBranch_WalksFromNode1ThroughNode16_CorollaExplodesAndTellsTheOderStory()
    {
        GameEngine engine = BuildScopedEngine(16);
        SetCurrentChapter(engine, 16);

        // What watching Efeliah and Math take their prize at c15 node 19 would have left in the bag.
        // It must change nothing here: the flag is knowingly unspent (see StoryFlowTests).
        engine.AddItemToInventory(new Effect { GainItem = "mathAmplifier" });

        ArgumentNullException stoppedAt = null;

        Task script = Task.Run(async () =>
        {
            int idx = 0;

            idx = await ContinueAsync(idx);                                              // node 1 -> node 2
            idx = await ContinueAsync(idx);                                              // node 2 -> node 3

            idx = await ContinueAsync(idx);                                              // node 3: Corolla's "that will probably be a problem" break
            idx = await ContinueAsync(idx);                                              // node 3: Efeliah's "I can hardly argue with that" break
            idx = await ContinueAsync(idx);                                              // node 3: Kriss's childid line -> node 4

            idx = await ChooseAsync(idx, "It's obvious you're hiding something.");        // node 4: reply on Corolla's "No. Nothing." -> node 6 (push branch)

            idx = await ContinueAsync(idx);                                              // node 6 -> node 20
            idx = await ContinueAsync(idx);                                              // node 20 -> node 8

            idx = await ContinueAsync(idx);                                              // node 8 -> node 9
            idx = await ContinueAsync(idx);                                              // node 9: Theo's "I was born in Oder" break

            idx = await ChooseAsync(idx, "\"Born for it?");                               // node 9: row 0 -> linename "bloodline", the royal-line strand
            idx = await ContinueAsync(idx);                                              // node 9: "bloodline" line's own break, then falls through to "attack"
            idx = await ChooseAsync(idx, "\"What changed it?\"");                         // node 9: reply on "attack" -> linename "silence"
            idx = await ContinueAsync(idx);                                              // node 9: Corolla's childid line -> node 10

            idx = await ChooseAsync(idx, "\"And your father?\"");                         // node 10: reply on first line -> linename "father"
            idx = await ContinueAsync(idx);                                              // node 10: "father" line's own break
            idx = await ChooseAsync(idx, "\"Then why did you accept?\"");                 // node 10: row 0 -> linename "accepted", skipping "theoSilent"
            idx = await ChooseAsync(idx, "\"Is that why you helped me?");                 // node 10: reply -> linename "helped"
            idx = await ContinueAsync(idx);                                              // node 10: Corolla's childid line -> node 11

            idx = await ChooseAsync(idx, "\"I'm sorry.");                                 // node 11: reply -> linename "forgiven"
            idx = await ContinueAsync(idx);                                              // node 11: Corolla's childid line -> node 12

            idx = await ContinueAsync(idx);                                              // node 12 -> node 13

            idx = await ChooseAsync(idx, "\"Don't what?\"");                              // node 13: reply -> linename "dontwhat"
            idx = await ContinueAsync(idx);                                              // node 13: Corolla's childid line -> node 14

            idx = await ContinueAsync(idx);                                              // node 14 -> node 15

            idx = await ChooseAsync(idx, "\"Neither do I.\"");                            // node 15: reply -> linename "resign"
            idx = await ChooseAsync(idx, "\"I think it has to do with the call.\"");      // node 15: reply -> linename "callAsked"
            idx = await ContinueAsync(idx);                                              // node 15: Kriss's childid line -> node 16

            idx = await ContinueAsync(idx);                                              // node 16 -> StartNextChapter(17), out of scope
        });

        try
        {
            engine.LoadNode(1);
            Assert.Fail("Expected the walk to end trying to start chapter 17, which this scoped engine does not have loaded.");
        }
        catch (ArgumentNullException ex)
        {
            stoppedAt = ex;
        }

        Assert.IsTrue(script.Wait(TimeSpan.FromSeconds(30)), "Input script timed out.");
        Assert.IsNotNull(stoppedAt);
        Assert.AreEqual("Chapter with ID 17 not found.", stoppedAt.ParamName,
            "The walk should stop only because chapter 17 is outside this test's scoped chapter list, not for any earlier reason.");
        Assert.AreEqual(0, terminal.KeyQueueCount, "Every queued key should have been consumed exactly once.");

        string output = terminal.GetOutput();
        Assert.IsTrue(output.Contains("CHAPTER 16"), "Should have rendered c16's own header at node 1.");
        Assert.IsFalse(output.Contains("Riff is mayor"),
            "Math's vote report has no source (he is not heard from after ch. XV) and must not come back, amplifier or not.");
        Assert.IsFalse(output.Contains("what she was listening to"),
            "No camp choice may stand between node 2 and the source's opening line at node 3.");
        Assert.IsTrue(output.Contains("the equivalent of a shrug"),
            "Kriss is sure Efeliah is reading Corolla, and all she gives him back is a shrug (source ch. XVI).");
        Assert.IsTrue(output.Contains("Is something wrong?"),
            "Kriss asks whether something is wrong, not whether he said something wrong: he does not yet know he caused it.");
        Assert.IsFalse(output.Contains("we're good"),
            "Corolla's answer is the source's flat \"No, niente\", not a modern idiom.");
        Assert.IsTrue(output.Contains("LEAVE ME ALONE!"), "Push branch should reach Corolla's outburst (node 6).");
        Assert.IsTrue(output.Contains("her absence weighs on all of you"),
            "After the outburst Corolla is gone until her voice cuts into Theo's story (source ch. XVI).");
        Assert.IsFalse(output.Contains("sits down apart from the rest of you"),
            "On the push branch nothing may seat Corolla at the camp before she speaks.");
        Assert.IsFalse(output.Contains("Corolla is already there"),
            "The shared camp node must not place Corolla: each branch says where she is.");
        Assert.IsTrue(output.Contains("It is Corolla's voice."),
            "Her voice comes first, and only then is she placed at the fire.");
        Assert.IsTrue(output.Contains("hands that knew the rock"),
            "Asking about the royal line should pull node 9's \"bloodline\" strand.");
        Assert.IsFalse(output.Contains("And he won't."),
            "Taking node 10's \"why did you accept\" arm must skip the \"theoSilent\" line entirely, "
            + "including across the arrow-key redraw, which the break on that line is what prevents.");
        Assert.IsFalse(output.Contains("A hundred and forty people"),
            "The source gives no head-count for the palace survivors; Corolla herself calls them a handful.");
        Assert.IsTrue(output.Contains("Only after losing ten more men, though."),
            "The Horde accepted the exchange only after Corolla cost them ten more men (source ch. XVI).");
        Assert.IsTrue(output.Contains("to crush more defenceless men and women."),
            "The Horde scaled the palace to kill the people inside, which is what Corolla stopped.");
        Assert.IsFalse(output.Contains("before the deal was done"),
            "The Horde did not climb the palace for more treasure: that was a mistranslation.");
        Assert.IsTrue(output.Contains("when you appeared out of nowhere."),
            "Corolla's account must end on Kriss turning up (source ch. XVI): it is what \"Is that why you helped me?\" asks about.");
        Assert.IsFalse(output.Contains("nothing to do with us"),
            "Corolla must not say the Horde's end had nothing to do with them before Kriss asks: that is her answer, two lines later.");
        Assert.IsTrue(output.Contains("We helped you because it was right."), "Should have reached Theo's line in node 10's Øder exchange.");
        Assert.IsTrue(output.IndexOf("You couldn't have.", StringComparison.Ordinal) < output.IndexOf("She is crying.", StringComparison.Ordinal),
            "The fire scene ends on Kriss finding Efeliah in tears, after the apology and its answer (source ch. XVI).");
        Assert.IsFalse(output.Contains("You eat."),
            "The meal is over before Theo speaks (node 8, as in the source); nobody eats a second supper after the story.");
        Assert.IsTrue(output.Contains("That same morning the canyon walls fall back"),
            "The plain is reached the morning after the fire (source ch. XVI), which is the morning node 13 is already set in.");
        Assert.IsFalse(output.Contains("the next morning"),
            "Node 14 must not add a second morning after node 13's.");
        Assert.IsTrue(output.Contains("it meets the sea"),
            "The plain slopes down to the sea (source ch. XVI): the first sight of what the whole chapter walks toward.");
        Assert.IsTrue(output.Contains("you cannot reach it before the sun goes down"),
            "The camp by the trees exists because the town could not be reached before sunset (source ch. XVI).");
        Assert.IsTrue(output.Contains("part of the planet"), "Should have reached node 14's hilltop beat.");
        Assert.IsTrue(output.Contains("There must be."), "Should have reached node 15's closing line.");
        Assert.IsFalse(output.Contains("I have a bad feeling about this."),
            "Smiurl's bad feeling belongs to the next morning (source ch. XVI, c17 node 1), where it is Kriss's thought; "
            + "said aloud here it would make c17's \"Smiurl has already implied this\" false.");
        Assert.IsTrue(output.Contains("Then, at last, dawn comes."), "Should have flowed all the way to node 16's closing beat.");
    }

    /// <summary>
    /// Node 4's other reply: letting it go instead of pushing. Node 7 is a short, distinct beat from
    /// node 6, but both converge on node 8's evening camp and the same Theo-opens-the-story beat at
    /// node 9 - proving the convergence, and that the outburst is unique to the push branch, is enough
    /// without re-walking the whole Øder dialogue chain a second time.
    /// This walk seeds nothing: with or without c15's mathAmplifier the chapter is the same.
    /// </summary>
    [TestMethod]
    public void Chapter16BackOffBranch_ConvergesAtNode8AndStillReachesTheosOpening()
    {
        GameEngine engine = BuildScopedEngine(16);
        SetCurrentChapter(engine, 16);

        InvalidOperationException stoppedAt = null;

        Task script = Task.Run(async () =>
        {
            int idx = 0;

            idx = await ContinueAsync(idx);                                              // node 1 -> node 2
            idx = await ContinueAsync(idx);                                              // node 2 -> node 3

            idx = await ContinueAsync(idx);                                              // node 3: Corolla's "that will probably be a problem" break
            idx = await ContinueAsync(idx);                                              // node 3: Efeliah's "I can hardly argue with that" break
            idx = await ContinueAsync(idx);                                              // node 3: Kriss's childid line -> node 4

            idx = await ChooseAsync(idx, "Let it go, and keep walking in silence.", ConsoleKey.DownArrow); // node 4: second reply -> node 7 (back-off branch)

            idx = await ContinueAsync(idx);                                              // node 7 -> node 8

            idx = await ContinueAsync(idx);                                              // node 8 -> node 9

            // Theo's opening line is deliberately left unanswered beyond this: node 9's first reply
            // prompt has not rendered yet, and answering it is Chapter16PushBranch's job, not this
            // convergence check's. Its text having rendered is proof enough the two branches meet.
            await WaitForOutputIndexAsync("It's time we told you our story.", idx);
        });

        try
        {
            engine.LoadNode(1);
            Assert.Fail("Expected node 9's own reply prompt to time out the mock's ReadKey once the walk reached it unanswered.");
        }
        catch (InvalidOperationException ex)
        {
            stoppedAt = ex;
        }

        Assert.IsTrue(script.Wait(TimeSpan.FromSeconds(30)), "Input script timed out.");
        Assert.IsNotNull(stoppedAt);
        Assert.AreEqual("No keys available in mock terminal", stoppedAt.Message,
            "Expected exception message in testing environment only: System.Console.ReadKey never throws this way.");

        string output = terminal.GetOutput();
        Assert.IsFalse(output.Contains("Nothing that carries a name"),
            "Efeliah must not deny a contact c15 told every player they have: the gated camp scene is gone.");
        Assert.IsTrue(output.Contains("Where is it we must go, exactly?"),
            "Node 2 must lead straight into the source's opening line at node 3.");
        Assert.IsTrue(output.Contains("You let the words die before they reach your mouth."), "Should have taken node 7 (the back-off branch).");
        Assert.IsTrue(output.Contains("sits down apart from the rest of you"),
            "Having let it go, Kriss has Corolla still with the group at the camp, apart (node 7).");
        Assert.IsFalse(output.Contains("her absence weighs on all of you"),
            "Corolla's absence belongs to the push branch only.");
        Assert.IsTrue(output.Contains("It's time we told you our story."), "Should still converge on node 9 (Theo opens the story) via node 8.");
        Assert.IsFalse(output.Contains("LEAVE ME ALONE!"), "The back-off branch should never reach node 6's outburst.");
    }

    /// <summary>
    /// The far side of the two reply branches the Øder scene actually has. Node 9's second row asks
    /// what happened to the city and skips Theo's royal-line answer; node 10's second row puts Theo's
    /// withheld reason to him and gets his silence before Corolla's "I saw Theo" - the same line the
    /// other arm reaches, answering a different question. Walking it proves the branches are real
    /// (the skipped strand never renders, the taken one does) and that the engine's arrow-key redraw
    /// does not leak the strand the player did not ask for.
    /// </summary>
    [TestMethod]
    public void Chapter16OderScene_OtherArms_SkipTheBloodlineAndPullTheosSilence()
    {
        GameEngine engine = BuildScopedEngine(16);
        SetCurrentChapter(engine, 16);

        InvalidOperationException stoppedAt = null;

        Task script = Task.Run(async () =>
        {
            int idx = 0;

            idx = await ContinueAsync(idx);                                              // node 1 -> node 2
            idx = await ContinueAsync(idx);                                              // node 2 -> node 3

            idx = await ContinueAsync(idx);                                              // node 3: Corolla's break
            idx = await ContinueAsync(idx);                                              // node 3: Efeliah's break
            idx = await ContinueAsync(idx);                                              // node 3: Kriss's childid line -> node 4

            idx = await ChooseAsync(idx, "Let it go, and keep walking in silence.", ConsoleKey.DownArrow); // node 4 -> node 7
            idx = await ContinueAsync(idx);                                              // node 7 -> node 8
            idx = await ContinueAsync(idx);                                              // node 8 -> node 9
            idx = await ContinueAsync(idx);                                              // node 9: Theo's "I was born in Oder" break

            idx = await ChooseAsync(idx, "\"What happened to the city?\"", ConsoleKey.DownArrow);
                                                                                           // node 9: row 1 -> "attack", skipping "bloodline"
            idx = await ChooseAsync(idx, "\"What changed it?\"");                         // node 9: single reply -> "silence"
            idx = await ContinueAsync(idx);                                              // node 9: Corolla's childid line -> node 10

            idx = await ChooseAsync(idx, "\"And your father?\"");                         // node 10: single reply -> "father"
            idx = await ContinueAsync(idx);                                              // node 10: "father" line's own break
            idx = await ChooseAsync(idx, "\"Theo never said what changed his mind.\"", ConsoleKey.DownArrow);
                                                                                           // node 10: row 1 -> "theoSilent"
            idx = await ContinueAsync(idx);                                              // node 10: "theoSilent" break, then falls through to "accepted"

            // Stop here: node 10's "helped" prompt is the push branch's business. Reaching it unanswered
            // is what times the mock's ReadKey out, which is this test's terminator.
            await WaitForOutputIndexAsync("Is that why you helped me?", idx);
        });

        try
        {
            engine.LoadNode(1);
            Assert.Fail("Expected node 10's remaining reply prompt to time out the mock's ReadKey once the walk reached it unanswered.");
        }
        catch (InvalidOperationException ex)
        {
            stoppedAt = ex;
        }

        Assert.IsTrue(script.Wait(TimeSpan.FromSeconds(30)), "Input script timed out.");
        Assert.IsNotNull(stoppedAt);
        Assert.AreEqual("No keys available in mock terminal", stoppedAt.Message,
            "Expected exception message in testing environment only: System.Console.ReadKey never throws this way.");

        string output = terminal.GetOutput();
        Assert.IsFalse(output.Contains("hands that knew the rock"),
            "Asking about the city instead of the royal line must skip node 9's \"bloodline\" strand, "
            + "including across the arrow-key redraw, which the break on that line is what prevents.");
        Assert.IsTrue(output.Contains("None of that would come to pass."),
            "Both of node 9's arms must still reach the attack.");
        Assert.IsTrue(output.Contains("And he won't."),
            "Node 10's second arm should pull Theo's refusal to answer.");
        Assert.IsTrue(output.Contains("I saw Theo."),
            "Both of node 10's arms converge on the same line, which is the answer to whichever was asked.");
    }

    // ---- helpers -------------------------------------------------------------------

    /// <summary>
    /// Loads every real chapter through the production embedded-resource pipeline
    /// (<see cref="GameEngine.Run"/>), then reflectively narrows the engine's private
    /// chapter list down to just the requested ids. The chapters themselves are the exact
    /// objects the real deserializer produced - only which ones the engine can see is scoped.
    /// </summary>
    static GameEngine BuildScopedEngine(params int[] chapterIds)
    {
        GameEngine engine = new(new TestStatusManager());
        engine.Run();

        FieldInfo chaptersField = typeof(GameEngine).GetField("chapters", BindingFlags.NonPublic | BindingFlags.Instance);
        List<Chapter> allChapters = (List<Chapter>)chaptersField.GetValue(engine);
        List<Chapter> scoped = [.. chapterIds.Select(id => allChapters.Single(c => c.Id == id))];
        chaptersField.SetValue(engine, scoped);

        return engine;
    }

    static void SetCurrentChapter(GameEngine engine, int chapterId)
    {
        FieldInfo chaptersField = typeof(GameEngine).GetField("chapters", BindingFlags.NonPublic | BindingFlags.Instance);
        List<Chapter> chapters = (List<Chapter>)chaptersField.GetValue(engine);
        Chapter chapter = chapters.Single(c => c.Id == chapterId);

        PropertyInfo currentChapterProperty = typeof(GameEngine).GetProperty(nameof(GameEngine.CurrentChapter));
        currentChapterProperty.SetValue(engine, chapter);
    }

    /// <summary>Waits for the next generic "press a key" prompt and answers it with Enter.</summary>
    async Task<int> ContinueAsync(int startIndex, int timeoutMs = 5000)
    {
        int idx = await WaitForOutputIndexAsync(ContinuePrompt, startIndex, timeoutMs);
        terminal.EnqueueKeys(ConsoleKey.Enter);
        return idx;
    }

    /// <summary>
    /// Waits for a marker unique to a Choice/Dialogue-reply prompt (which, unlike
    /// <see cref="KrissJourney.Kriss.Helpers.Typist.WaitForKey"/>, prints no "press a key" banner
    /// before its raw ReadKey), then plays the given navigation keys followed by Enter.
    /// </summary>
    async Task<int> ChooseAsync(int startIndex, string marker, params ConsoleKey[] navigation)
    {
        int idx = await WaitForOutputIndexAsync(marker, startIndex);
        if (navigation.Length > 0)
            terminal.EnqueueKeys(navigation);
        terminal.EnqueueKeys(ConsoleKey.Enter);
        return idx;
    }

    async Task<int> WaitForOutputIndexAsync(string marker, int startIndex, int timeoutMs = 5000)
    {
        System.Diagnostics.Stopwatch sw = System.Diagnostics.Stopwatch.StartNew();
        while (sw.ElapsedMilliseconds < timeoutMs)
        {
            string output = terminal.GetOutput();
            int idx = output.IndexOf(marker, startIndex, StringComparison.Ordinal);
            if (idx >= 0)
                return idx + marker.Length;
            await Task.Delay(10);
        }

        throw new TimeoutException(
            $"Marker not found in output within {timeoutMs}ms: '{marker}'.\n---- output so far ----\n{terminal.GetOutput()}");
    }
}
