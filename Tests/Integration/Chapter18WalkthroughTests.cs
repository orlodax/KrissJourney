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
/// Drives c18 ("THE SOLAR SHIP") through a real <see cref="GameEngine"/>/<see cref="TerminalMock"/>
/// pair, following the same pattern as <see cref="Chapter16WalkthroughTests"/> for Dialogue/Choice
/// and <see cref="Chapter14And15WalkthroughTests"/> for the Action node (node 2, where Kriss
/// looks around the ship, driven the same way node 17's table-talk Action is there:
/// <c>ActAsync</c> waits on the "\>" prompt and types a command).
///
/// Node 19 (the ship capsizing, with everyone below) is islast with no childid, so <see cref="KrissJourney.Kriss.Nodes.NodeBase.AdvanceToNext"/>
/// calls <see cref="GameEngine.StartNextChapter"/> unconditionally once its own "press a key" prompt
/// is answered. Since this engine's chapter list has been reflectively narrowed to just chapter 18,
/// that surfaces as a clean, deterministic ArgumentNullException from StartChapter ("Chapter with ID
/// 19 not found.") - proof the walk reached node 19 and nothing past it.
/// </summary>
[TestClass]
public class Chapter18WalkthroughTests
{
    const string ContinuePrompt = "Press a key to continue...";
    const string ActionPrompt = "\\>";

    TerminalMock terminal;

    [TestInitialize]
    public void TestInitialize()
    {
        CommandLineOptions.IsDebug = true; // strips Typist's flow/pause delays
        terminal = new TerminalMock();
        TerminalFacade.SetTestTerminal(terminal);
    }

    /// <summary>
    /// Every node in the real chapter 18 JSON deserializes, every childid (node-level, Choice,
    /// Action/ActionObject, and Dialogue reply/childid) resolves to a node that actually exists in
    /// the chapter, every Dialogue reply's nextline resolves to a linename that exists in the same
    /// node, and node ids are unique. Cheapest possible check, and the one most likely to catch a
    /// typo before a full walkthrough would.
    /// </summary>
    [TestMethod]
    public void Chapter18_EveryChildIdAndNextLineResolves_AndIdsAreUnique()
    {
        GameEngine engine = BuildScopedEngine(18);
        Chapter chapter = GetChapter(engine, 18);

        List<int> ids = [.. chapter.Nodes.Select(n => n.Id)];
        Assert.AreEqual(ids.Count, ids.Distinct().Count(), "Node ids should be unique within c18.");

        HashSet<int> idSet = [.. ids];

        foreach (KrissJourney.Kriss.Nodes.NodeBase node in chapter.Nodes)
        {
            if (node.ChildId != 0)
                Assert.IsTrue(idSet.Contains(node.ChildId), $"Node {node.Id}'s own childid {node.ChildId} does not resolve.");

            switch (node)
            {
                case KrissJourney.Kriss.Nodes.ChoiceNode choiceNode:
                    foreach (Choice choice in choiceNode.Choices)
                        Assert.IsTrue(idSet.Contains(choice.ChildId), $"Node {node.Id}'s choice '{choice.Desc}' childid {choice.ChildId} does not resolve.");
                    break;

                case KrissJourney.Kriss.Nodes.ActionNode actionNode:
                    foreach (KrissJourney.Kriss.Models.Action action in actionNode.Actions)
                    {
                        if (action.ChildId.HasValue)
                            Assert.IsTrue(idSet.Contains(action.ChildId.Value), $"Node {node.Id}'s action childid {action.ChildId} does not resolve.");

                        foreach (ActionObject obj in action.Objects)
                            if (obj.ChildId.HasValue)
                                Assert.IsTrue(idSet.Contains(obj.ChildId.Value), $"Node {node.Id}'s action-object childid {obj.ChildId} does not resolve.");
                    }
                    break;

                case KrissJourney.Kriss.Nodes.DialogueNode dialogueNode:
                    List<string> lineNames = [.. dialogueNode.Dialogues.Where(d => d.LineName != null).Select(d => d.LineName)];

                    foreach (DialogueLine line in dialogueNode.Dialogues)
                    {
                        if (line.ChildId.HasValue)
                            Assert.IsTrue(idSet.Contains(line.ChildId.Value), $"Node {node.Id}'s dialogue childid {line.ChildId} does not resolve.");

                        if (line.Replies == null)
                            continue;

                        foreach (Reply reply in line.Replies)
                        {
                            if (reply.ChildId.HasValue)
                                Assert.IsTrue(idSet.Contains(reply.ChildId.Value), $"Node {node.Id}'s reply '{reply.Line}' childid {reply.ChildId} does not resolve.");

                            if (!string.IsNullOrEmpty(reply.NextLine))
                                Assert.IsTrue(lineNames.Contains(reply.NextLine), $"Node {node.Id}'s reply '{reply.Line}' nextline '{reply.NextLine}' does not resolve to a linename in the same node.");
                        }
                    }
                    break;
            }
        }
    }

    /// <summary>
    /// Walks the whole chapter in the source's order: the bedside (node 1, where Theo has already
    /// entered the route in the on-board computer), the open sea and the pursuers (nodes 3-4),
    /// Kriss's look around the ship (node 2, left through the gilded door), the ocean-meditation and
    /// homesickness dialogues in the glass room (nodes 5-6, taking node 5's "share" reply; node 6 asks nothing), the evening
    /// cabin scene (node 7, the one night aboard, which asks nothing either), the dawn of the storm (node 9), Corolla at the hatch (node 13, taking the
    /// reply that leaves her to Efeliah), Theo's order to clear the deck and the sinking, below deck (nodes 16, 17 and 19).
    /// </summary>
    [TestMethod]
    public void Chapter18_WalksFromNode1ThroughNode19_ExploresTheShipAndMeetsTheStorm()
    {
        GameEngine engine = BuildScopedEngine(18);
        SetCurrentChapter(engine, 18);
        TestStatusManager statusManager = GetStatusManager(engine);

        ArgumentNullException stoppedAt = null;

        Task script = Task.Run(async () =>
        {
            int idx = 0;

            // Node 1 is one Dialogue node of ten lines: it pauses twice on the way (after Efeliah's
            // line about the medicines, and after Theo's about the ship), so the header and the
            // waking are not scrolled away, and once more on Smiurl's childid line at the end.
            idx = await ContinueAsync(idx);                                              // node 1: Efeliah's medicines, break
            idx = await ContinueAsync(idx);                                              // node 1: Theo's solar ship, break
            idx = await ContinueAsync(idx);                                              // node 1: Smiurl's childid line -> node 3

            idx = await ContinueAsync(idx);                                              // node 3 -> node 4
            idx = await ContinueAsync(idx);                                              // node 4 -> node 2 (Action)

            idx = await ActAsync(idx, "look stern");                                     // node 2: the old helm and the computers
            idx = await ActAsync(idx, "look portholes");                                 // node 2: the movement at the corner of his eye
            idx = await ActAsync(idx, "open door");                                      // node 2 -> node 5 (no answer, no extra prompt)

            idx = await ContinueAsync(idx);                                              // node 5: Efeliah's "Stay." break
            idx = await ChooseAsync(idx, "Ask her to share it with you.");               // node 5: reply -> linename "share"
            idx = await ContinueAsync(idx);                                              // node 5: "share" line's childid -> node 6

            idx = await ContinueAsync(idx);                                              // node 6: Efeliah's comfort, break
            idx = await ContinueAsync(idx);                                              // node 6: Smiurl and Theo overhead, childid line -> node 7

            idx = await ContinueAsync(idx);                                              // node 7: Corolla's "stop torturing the dwarf" break
            idx = await ContinueAsync(idx);                                              // node 7: Corolla's childid line -> node 9 (the next dawn; there is no node 8)

            idx = await ContinueAsync(idx);                                              // node 9: Theo's cut-off line and the sky, break
            idx = await ContinueAsync(idx);                                              // node 9: Smiurl's childid line -> node 13 (Dialogue: Corolla at the hatch)

            idx = await ChooseAsync(idx, "Say nothing, and leave her to Efeliah.", ConsoleKey.DownArrow);
                                                                                           // node 13: reply -> node 15; neither reply grants a flag
            idx = await ContinueAsync(idx);                                              // node 15 -> node 16

            idx = await ContinueAsync(idx);                                              // node 16 (everyone below) -> node 17
            idx = await ContinueAsync(idx);                                              // node 17 (hours of storm) -> node 19

            idx = await ContinueAsync(idx);                                              // node 19 -> StartNextChapter(19), out of scope
        });

        try
        {
            engine.LoadNode(1);
            Assert.Fail("Expected the walk to end trying to start chapter 19, which this scoped engine does not have loaded.");
        }
        catch (ArgumentNullException ex)
        {
            stoppedAt = ex;
        }

        Assert.IsTrue(script.Wait(TimeSpan.FromSeconds(30)), "Input script timed out.");
        Assert.IsNotNull(stoppedAt);
        Assert.AreEqual("Chapter with ID 19 not found.", stoppedAt.ParamName,
            "The walk should stop only because chapter 19 is outside this test's scoped chapter list, not for any earlier reason.");
        Assert.AreEqual(0, terminal.KeyQueueCount, "Every queued key should have been consumed exactly once.");

        string output = terminal.GetOutput();
        Assert.IsTrue(output.Contains("CHAPTER 18"), "Should have rendered c18's own header at node 1.");
        Assert.IsTrue(output.Contains("it was enough to enter the route in the on-board computer"),
            "Theo has set the course himself at node 1, as in the source: nobody has to work it out.");
        Assert.IsTrue(output.Contains("Do you think they can catch us?"),
            "It is Kriss who asks Theo about the one ship that follows them, as in the source (node 4).");
        Assert.IsFalse(output.Contains("two or three old vessels"), "One vessel follows, not several.");
        Assert.IsTrue(output.Contains("an old-style helm"), "Looking at the stern cabin at node 2 should describe the helm.");
        Assert.IsTrue(output.Contains("something move"), "Looking at the portholes at node 2 should give the movement in the water.");
        Assert.IsTrue(output.Contains("Stay."), "Going through the door at node 2 should lead to Efeliah in the glass room (node 5).");
        Assert.IsTrue(output.Contains("like sunflowers"), "The solar sails turn to the sun like sunflowers, as in the source (node 3).");
        Assert.IsTrue(output.Contains("I just want to go home"), "Should have reached Kriss's homesickness reveal (node 6).");
        Assert.IsTrue(output.Contains("It looks like a storm is coming."),
            "The scene in the glass room ends on Smiurl and Theo, overhead, sighting the storm (node 6).");
        Assert.IsTrue(output.Contains("We keep going."), "Should have reached node 7's evening scene.");
        Assert.IsTrue(output.Contains("At dawn you are all woken by the swell"),
            "The storm comes the dawn after the escape, as in the source (node 9).");
        Assert.IsFalse(output.Contains("Three days pass") || output.Contains("fifth day"),
            "The voyage lasts one night: nothing may count days at sea.");
        Assert.IsTrue(output.Contains("a camel with diarrhoea"), "Corolla's own line from the source at the hatch (node 13).");
        Assert.IsTrue(output.Contains("walks her back down by the elbow"), "Should have taken node 13's second reply (node 15: Efeliah takes her below).");
        Assert.IsFalse(output.Contains("rigging"), "The solar ship has no rigging to fight: its sails fold into the masts (node 16).");
        Assert.IsFalse(output.Contains("To hell with it!"), "The other reply's exchange was not taken.");
        Assert.IsTrue(output.Contains("you all withdraw to your cabins"), "Everyone goes below before the ship is lost (node 16).");
        Assert.IsTrue(output.Contains("The ship is almost upside down when the water pours in."),
            "The ship goes down with Kriss inside it, as c19 node 1 remembers (node 19).");
        Assert.IsTrue(output.Contains("And then darkness."), "Should have flowed all the way to node 19's closing beat.");
        Assert.IsFalse(output.Contains("You are underwater"), "Nobody is washed overboard: the swim is gone.");

        Assert.IsTrue(output.Contains("Bring below everything that could fly away in the storm"),
            "Theo's order comes after Corolla has gone below, as in the source (node 16).");
        Assert.IsFalse(output.Contains("make a joke of it") || output.Contains("let it sit"),
            "Nodes 6 and 7 no longer offer two replies that led to the same line.");
        Assert.IsFalse(output.Contains("medical bay"), "The source's ship has no medical bay: the medbay-or-galley choice is gone.");

        Assert.IsFalse(statusManager.IsItemInInventory("securedMedbay") || statusManager.IsItemInInventory("securedGalley"),
            "The storm-prep flags went with the choice that awarded them: nothing read them.");
    }

    /// <summary>
    /// Node 2 is a look around, not a lock: nothing in it is gated, looking at things never
    /// advances, and it awards no flag (the console puzzle's three clue flags went with the
    /// puzzle). The only way on is the gilded door, and it is open from the first prompt.
    /// </summary>
    [TestMethod]
    public void Chapter18Node2_LookingAroundNeverAdvances_AndTheDoorIsNeverGated()
    {
        GameEngine engine = BuildScopedEngine(18);
        SetCurrentChapter(engine, 18);
        Chapter chapter = GetChapter(engine, 18);

        KrissJourney.Kriss.Nodes.ActionNode node2 = (KrissJourney.Kriss.Nodes.ActionNode)chapter.Nodes.Single(n => n.Id == 2);

        foreach (KrissJourney.Kriss.Models.Action action in node2.Actions)
        {
            Assert.IsNull(action.Condition, "No verb at node 2 is gated.");
            Assert.IsNull(action.Effect, "No verb at node 2 awards a flag.");

            foreach (ActionObject obj in action.Objects)
            {
                Assert.IsNull(obj.Condition, $"'{obj.Objs[0]}' at node 2 must not be gated.");
                Assert.IsNull(obj.Effect, $"'{obj.Objs[0]}' at node 2 must not award a flag.");
            }
        }

        List<ActionObject> exits = [.. node2.Actions.SelectMany(a => a.Objects).Where(o => o.ChildId.HasValue)];
        Assert.AreEqual(1, exits.Count, "Node 2 has exactly one way on.");
        Assert.AreEqual(5, exits[0].ChildId, "The door leads to the glass room, where Efeliah is (node 5).");

        Task script = Task.Run(async () =>
        {
            int idx = 0;

            idx = await ActAsync(idx, "look cabins");                                    // Corolla dozing, three more cabins
            idx = await ActAsync(idx, "look door");                                      // describes the door, does not go through it
            await WaitForOutputIndexAsync(ActionPrompt, idx);                            // proves the prompt reappeared instead of advancing
        });

        // ActionNode.PrepareForAction blocks on ReadKey forever once the script above has finished
        // queuing its keys, which is exactly the state this test wants to inspect.
        Task loadTask = Task.Run(() => engine.LoadNode(2));

        Assert.IsTrue(script.Wait(TimeSpan.FromSeconds(30)), "Input script timed out.");

        string output = terminal.GetOutput();
        Assert.IsTrue(output.Contains("a yacht for the very rich"), "Looking at the cabins should describe them.");
        Assert.IsTrue(output.Contains("One leaf is ajar."), "Looking at the door should describe it.");
        Assert.IsFalse(output.Contains("Stay."), "Looking at the door must not go through it.");
    }

    /// <summary>
    /// The chapter ends as the source and c19 node 1 have it: everyone in their cabins, the water
    /// pouring into the capsizing hull, darkness. The swim that used to follow (nodes 18 and 181:
    /// Kriss washed overboard, a which-way-is-up choice, a field of wreckage) is gone, and must not
    /// come back in another shape: from the second storm choice on, nothing is left to choose.
    /// corollaSecuredBelow went with it, because both replies of node 13 put Corolla in her bunk.
    /// Node 13 itself is the source's scene (Corolla at the hatch in her blanket, the camel, "not
    /// even twenty-four hours", "To hell with it!"); node 14, the invented exchange at her bunk
    /// that stood in for it, is gone.
    /// </summary>
    [TestMethod]
    public void Chapter18_SinksBelowDeck_WithNoSwimAndNoChoiceAfterNode13()
    {
        Chapter chapter = GetChapter(BuildScopedEngine(18), 18);

        Assert.IsFalse(chapter.Nodes.Any(n => n.Id is 18 or 181), "Nodes 18 and 181 (the invented swim) are deleted.");
        Assert.IsFalse(chapter.Nodes.Any(n => n.Id == 14), "Node 14 (the invented exchange at Corolla's bunk) is deleted.");
        Assert.IsFalse(chapter.Nodes.Any(n => n.Id is 10 or 11 or 12), "Nodes 10-12 (the invented medbay-or-galley choice) are deleted.");
        Assert.IsFalse(chapter.Nodes.OfType<KrissJourney.Kriss.Nodes.ChoiceNode>().Any(), "c18 has no Choice node left, and awards no flag.");

        foreach (int id in new[] { 15, 16, 17, 19 })
            Assert.IsInstanceOfType<KrissJourney.Kriss.Nodes.StoryNode>(chapter.Nodes.Single(n => n.Id == id),
                $"Node {id} is a plain Story beat: there is no decision after node 13.");

        Assert.AreEqual(16, chapter.Nodes.Single(n => n.Id == 15).ChildId);
        Assert.AreEqual(17, chapter.Nodes.Single(n => n.Id == 16).ChildId);
        Assert.AreEqual(19, chapter.Nodes.Single(n => n.Id == 17).ChildId);

        KrissJourney.Kriss.Nodes.NodeBase node19 = chapter.Nodes.Single(n => n.Id == 19);
        Assert.IsTrue(node19.IsLast, "Node 19 hands over to c19.");
        Assert.IsFalse(node19.IsClosing, "Node 19 is not a game over.");

        KrissJourney.Kriss.Nodes.DialogueNode node13 = (KrissJourney.Kriss.Nodes.DialogueNode)chapter.Nodes.Single(n => n.Id == 13);
        List<Reply> replies = [.. node13.Dialogues.Where(d => d.Replies != null).SelectMany(d => d.Replies)];
        Assert.AreEqual(2, replies.Count, "Node 13 asks once: talk Corolla down, or leave her to Efeliah.");
        Assert.AreEqual("day", replies[0].NextLine, "The first reply plays the source's exchange inside node 13.");
        Assert.AreEqual(15, replies[1].ChildId, "The second reply leaves her to Efeliah (node 15).");
        Assert.AreEqual(16, node13.Dialogues[^1].ChildId, "Corolla's exit rejoins the common line at node 16.");
        // Dialogue replies cannot carry an effect, so no flag is awarded here: Corolla is below
        // either way, and there is nothing for c19 to read.
    }

    /// <summary>
    /// Efeliah speaks aloud where the source has her speak aloud (the bedside, "Stay.", the
    /// comfort she whispers in Kriss's ear, node 7's evening, and her scolding of Corolla on deck), and in the mind only where
    /// the source says "nella sua mente": the chorus of the sea and why she cannot share it.
    /// </summary>
    [TestMethod]
    public void Chapter18_EfeliahIsTelepathicOnlyForTheChorus()
    {
        Chapter chapter = GetChapter(BuildScopedEngine(18), 18);

        string[] telepathic =
        [
            "I am listening.",
            "The sea, its depths...",
            "On Noi-Hert,",
            "You don't have to ask.#",
            "Your mind, though exceptional,",
        ];

        List<DialogueLine> hers = [.. chapter.Nodes.OfType<KrissJourney.Kriss.Nodes.DialogueNode>()
            .SelectMany(n => n.Dialogues)
            .Where(d => d.Actor == EnCharacter.Efeliah)];

        Assert.AreEqual(11, hers.Count, "Efeliah has eleven lines in c18: six aloud, five in the mind.");

        foreach (DialogueLine line in hers)
            Assert.AreEqual(telepathic.Any(t => line.Line.StartsWith(t, StringComparison.Ordinal)), line.IsTelepathy,
                $"'{line.Line}' has the wrong voice.");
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

    static Chapter GetChapter(GameEngine engine, int chapterId)
    {
        FieldInfo chaptersField = typeof(GameEngine).GetField("chapters", BindingFlags.NonPublic | BindingFlags.Instance);
        List<Chapter> chapters = (List<Chapter>)chaptersField.GetValue(engine);
        return chapters.Single(c => c.Id == chapterId);
    }

    /// <summary>
    /// Reflectively grabs the <see cref="TestStatusManager"/> BuildScopedEngine constructed the
    /// engine with, so a script can assert on inventory/visited-node state through the exact
    /// same StatusManager the engine itself reads and writes - not a second, disconnected one.
    /// </summary>
    static TestStatusManager GetStatusManager(GameEngine engine)
    {
        FieldInfo statusManagerField = typeof(GameEngine).GetField("statusManager", BindingFlags.NonPublic | BindingFlags.Instance);
        return (TestStatusManager)statusManagerField.GetValue(engine);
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

    /// <summary>
    /// Waits for an ActionNode's own command prompt (Typist.RenderPrompt's "\>" - like a
    /// Choice/reply prompt, it prints no "press a key" banner before blocking on raw input),
    /// then types the given command followed by Enter.
    /// </summary>
    async Task<int> ActAsync(int startIndex, string command)
    {
        int idx = await WaitForOutputIndexAsync(ActionPrompt, startIndex);
        terminal.EnqueueText(command);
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
