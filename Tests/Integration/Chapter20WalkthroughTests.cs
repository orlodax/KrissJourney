using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using KrissJourney.Kriss.Models;
using KrissJourney.Kriss.Nodes;
using KrissJourney.Kriss.Services;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace KrissJourney.Tests.Integration;

/// <summary>
/// Drives c20 ("THE LONG CROSSING") - the chapter added by this batch - through a real
/// <see cref="GameEngine"/>/TerminalMock pair, on the harness described in
/// <see cref="ChapterWalkthroughTestBase"/>.
///
/// The first two walks take both options of every one of the chapter's decision points, and
/// differ in one more thing: the first is played by a Kriss who burned a day on the wrong
/// bearing in c19, the second by one who did not. That flag is an inventory condition rather
/// than an isNodeVisited one, so the gated scene is still offered either way and answers with
/// its refusal instead - which is exactly what those two walks check. (c15's corollaArmed is
/// not read here any more: every save has it, and the rifle exchange it gated is the novel's
/// own and now plays for everyone at nodes 5, 6 and 61. Nor is c15's lightSphere: the
/// forest-eve scene that spent it was not in the novel and was cut; Kriss kicks a stone and
/// goes to bed, and node 9 hands straight on to the dawn at node 10.)
///
/// They cannot between them cover the chapter, because the forest crossing is a 2x2 grid rather
/// than a fork: junction 1 routes to a different copy of junction 2 (105 clean, 115 adrift), and
/// the four leaves land on three arrival tiers (late afternoon as in the novel, dusk, last light). Those two walks are the outer diagonal - nothing
/// wrong, and everything wrong - so the two mixed walks below take the middle, which is the only
/// way nodes 107, 109, 116, 118 and the shared late-afternoon arrival 112 are ever seen.
/// </summary>
[TestClass]
public class Chapter20WalkthroughTests : ChapterWalkthroughTestBase
{
    [TestMethod]
    [Timeout(120000)]
    public void CarriedFlagsAndCleanCrossing_ReachesTheMonolithLateInTheAfternoon()
    {
        GameEngine engine = BuildScopedEngine(20);
        SetCurrentChapter(engine, 20);

        // What c19's bearing puzzle would have left in the bag by now.
        engine.AddItemToInventory(new Effect { GainItem = "lostDayAtSea" });

        Task script = Task.Run(async () =>
        {
            int idx = 0;

            idx = await ContinueAsync(idx);                                          // node 1 -> node 2

            idx = await ActAsync(idx, "count days");                                 // node 2: gated flavour, no childid - hands the prompt back
            idx = await DoActionAsync(idx, "hold compass");                          // node 2 -> node 3

            idx = await ContinueAsync(idx);                                          // node 3 -> node 4
            idx = await ContinueAsync(idx);                                          // node 4 -> node 5
            idx = await ContinueAsync(idx);                                          // node 5: the Ayonn memory, childid -> node 6

            idx = await DoActionAsync(idx, "drink");                                 // node 6 -> node 61
            idx = await ContinueAsync(idx);                                          // node 61: "even raw", the fire -> node 7

            idx = await ContinueAsync(idx);                                          // node 7 -> node 9 (the wait for dinner is not a menu)

            idx = await ContinueAsync(idx);                                          // node 9: Corolla's "By the way," break
            idx = await ContinueAsync(idx);                                          // node 9: the break after Corolla's warning; Kriss's one answer follows, no reply
            idx = await ContinueAsync(idx);                                          // node 9: Corolla's verdict break
            idx = await ContinueAsync(idx);                                          // node 9: Kriss's childid line -> node 10

            idx = await ContinueAsync(idx);                                          // node 10 -> node 101

            idx = await ChooseAsync(idx, "Send Smiurl scrambling up the tallest tree in reach."); // node 101 -> node 102
            idx = await ContinueAsync(idx);                                          // node 102 -> node 105

            idx = await ChooseAsync(idx, "Send Smiurl up once more to fix the bearing.");         // node 105 -> node 106
            idx = await ContinueAsync(idx);                                          // node 106 -> node 108
            idx = await ContinueAsync(idx);                                          // node 108 -> node 110
            idx = await ContinueAsync(idx);                                          // node 110 -> node 12

            idx = await ActAsync(idx, "look forest");                                // node 12: no forestLost -> the sharp refusal
            idx = await DoActionAsync(idx, "climb");                                 // node 12 -> node 13
            idx = await ContinueAsync(idx);                                          // node 13 -> node 14
            idx = await ContinueAsync(idx);                                          // node 14 -> node 15

            idx = await ContinueAsync(idx);                                          // node 15: the break after "the whole reason we came this far."
            idx = await ContinueAsync(idx);                                          // node 15 (no reply: Kriss's offer is one speech): islast final line -> StartNextChapter(21)
        });

        RunWalkToChapterEnd(engine, script, startNodeId: 1, expectedNextChapterId: 21);

        string output = Terminal.GetOutput();
        Assert.IsTrue(output.Contains("CHAPTER 20"), "Should have rendered c20's own header at node 1.");
        Assert.IsTrue(output.Contains("You keep forgetting the one you spent chasing the wrong"),
            "With lostDayAtSea in the bag, node 2's day-counting flavour should play its answer, not its refusal.");
        Assert.IsTrue(output.Contains("This laser rifle isn't just a"),
            "Node 5: Corolla finishes her sentence about the rifle for every player, as in the novel.");
        Assert.IsTrue(output.Contains("the gala evening in Ayonn comes back to you"),
            "Node 5: the memory of the gala and the cramp are on the spine, not behind an optional verb.");
        Assert.IsTrue(output.Contains("You drink for a long time."), "Node 6: Kriss drinks once, before he speaks.");
        Assert.IsTrue(output.Contains("Give me that meat, even raw, or I'll die!"), "Node 61: Kriss's line from the novel.");
        Assert.IsTrue(output.Contains("sets a dry trunk alight"),
            "Node 61: Corolla lights the fire with the rifle, the novel's proof that it is not just a decoration.");
        Assert.IsFalse(output.Contains("You drink long and hard"), "Kriss must not drink twice.");
        Assert.IsTrue(output.Contains("A vein of fear."), "Node 3's reveal - a vein of fear in the call - must survive.");
        Assert.IsTrue(output.Contains("as if there were very"), "Node 3: the call sounds as if very little were left, the novel's hint that land is near.");
        Assert.IsFalse(output.Contains("You watch the flames for a long time"),
            "The flavour menu while waiting for dinner (old nodes 8, 81, 82) is gone: node 7 hands straight on to the campfire.");
        Assert.IsTrue(output.Contains("a few trees aren't"), "Should speak the novel's answer at node 9.");
        Assert.IsFalse(output.Contains("a few trees won't stop me"),
            "Node 9 must not offer Kriss's answer as a reply and then have him say it again.");
        Assert.IsTrue(output.Contains("She is almost"), "Corolla is almost smiling, satisfied, as in the novel.");
        Assert.IsTrue(output.Contains("it's the right ground"),
            "Two climbs should reach node 106, the on-track branch.");
        Assert.IsTrue(output.Contains("Every so often Smiurl has to climb a tree taller than the others"),
            "Node 10 should carry the novel's routine: Smiurl climbs now and then, before any junction.");
        Assert.IsTrue(output.Contains("late in the afternoon, with the light still good"),
            "The clean crossing is the novel's own arrival: late afternoon (node 110).");
        Assert.IsFalse(output.Contains("hours of good light"),
            "No tier may arrive with hours of light to spare: node 12, node 13 and c21 all say the day is gone.");
        Assert.IsTrue(output.Contains("took the whole day"), "Node 12's look back must agree with every arrival tier.");
        Assert.IsTrue(output.Contains("after a short walk you decide to go to sleep"),
            "Node 9 should end the night the way the novel does: a kicked stone, a short walk, bed.");
        Assert.IsTrue(output.Contains("You break camp at dawn"), "Node 9 should hand straight on to node 10.");
        Assert.IsTrue(output.Contains("We came through that clean."),
            "A crossing with no wrong turns should get node 12's stock-taking refusal, not its ragged answer.");
        Assert.IsTrue(output.Contains("glad for once of a climb that doesn't ask you to guess"),
            "The climb verb must carry the player off node 12 regardless.");
        Assert.IsTrue(output.Contains("I can't see\nmany defenders"),
            "Node 15: Corolla's objection keeps its second half, the one Kriss's 'you don't understand why' answers.");
        Assert.IsTrue(output.Contains("You don't need to come with me.") && output.Contains("I'll never be able to repay my debt to you..."),
            "Node 15: Kriss makes the whole offer in one breath, as in the novel - no need to come, risked enough, the debt.");
        Assert.IsFalse(output.Contains("Offer to go alone, plainly."), "Node 15 no longer cuts the offer into two framings.");
        Assert.IsTrue(output.Contains("Efeliah speaks, aloud."), "Node 15: it is Efeliah who announces what Kriss wants, not Kriss.");
        Assert.IsFalse(output.Contains("You say it aloud"), "Node 15: the narration must not give Efeliah's line to Kriss.");
        Assert.IsTrue(output.Contains("We won't leave you, boy."), "Should reach Theo's refusal, the chapter's last beat.");

        Assert.IsFalse(output.Contains("It stopped mattering a while ago"), "The day-counting refusal must not play with the flag set.");
        Assert.IsFalse(output.Contains("you're too hungry to insist"), "The rifle exchange is no longer gated, so its refusal is gone.");
        Assert.IsFalse(output.Contains("Smiurl is awake too."),
            "The invented forest-eve scene (old nodes 16-18) is gone.");
        Assert.IsFalse(output.Contains("The trees took more of the day than they ever needed to"),
            "Node 12's ragged stock-taking belongs to a crossing that went wrong.");
        Assert.IsFalse(output.Contains("You've walked in a slow, complete circle"), "Never the full circle on this walk (node 117).");
        Assert.IsFalse(output.Contains("the sun is nearly down"), "Never the last-light arrival on this walk (node 111).");
        Assert.IsFalse(output.Contains("rocky hilltop at dusk"), "Nor the dusk one (node 112).");
    }

    [TestMethod]
    [Timeout(120000)]
    public void NoFlagsAndLostTwice_TakesEveryOtherBranchAndArrivesOnTheLastLight()
    {
        GameEngine engine = BuildScopedEngine(20);
        SetCurrentChapter(engine, 20);

        // Nothing seeded: the day-counting must still be offered, and must answer with its refusal.
        // The rifle exchange is not gated any more and must play all the same.

        Task script = Task.Run(async () =>
        {
            int idx = 0;

            idx = await ContinueAsync(idx);                                          // node 1 -> node 2

            idx = await ActAsync(idx, "count days");                                 // node 2: refused, prompt handed back
            idx = await DoActionAsync(idx, "steer needle");                          // node 2 -> node 3 (a different verb/object pair for the same object)

            idx = await ContinueAsync(idx);                                          // node 3 -> node 4
            idx = await ContinueAsync(idx);                                          // node 4 -> node 5
            idx = await ContinueAsync(idx);                                          // node 5 -> node 6

            idx = await DoActionAsync(idx, "gulp water");                            // node 6 -> node 61 (another verb for the same action)
            idx = await ContinueAsync(idx);                                          // node 61 -> node 7

            idx = await ContinueAsync(idx);                                          // node 7 -> node 9

            idx = await ContinueAsync(idx);                                          // node 9: "By the way," break
            idx = await ContinueAsync(idx);                                          // node 9: the break after Corolla's warning; Kriss's one answer follows, no reply
            idx = await ContinueAsync(idx);                                          // node 9: Corolla's verdict break
            idx = await ContinueAsync(idx);                                          // node 9 -> node 10

            idx = await ContinueAsync(idx);                                          // node 10 -> node 101

            idx = await ChooseAsync(idx, "Keep going a while longer before he climbs again.", ConsoleKey.DownArrow); // node 101 -> node 103
            idx = await ContinueAsync(idx);                                          // node 103 -> node 115, junction 2's adrift copy

            idx = await ChooseAsync(idx, "Keep moving; there's no time to keep stopping.", ConsoleKey.DownArrow); // node 115 -> node 117
            idx = await ContinueAsync(idx);                                          // node 117 -> node 119
            idx = await ContinueAsync(idx);                                          // node 119 -> node 111
            idx = await ContinueAsync(idx);                                          // node 111 -> node 12

            idx = await ActAsync(idx, "look forest");                                // node 12: forestLost is set -> the ragged answer
            idx = await DoActionAsync(idx, "climb");                                 // node 12 -> node 13
            idx = await ContinueAsync(idx);                                          // node 13 -> node 14
            idx = await ContinueAsync(idx);                                          // node 14 -> node 15

            idx = await ContinueAsync(idx);                                          // node 15: the break after "the whole reason we came this far."
            idx = await ContinueAsync(idx);                                          // node 15: islast final line -> StartNextChapter(21)
        });

        RunWalkToChapterEnd(engine, script, startNodeId: 1, expectedNextChapterId: 21);

        string output = Terminal.GetOutput();
        Assert.IsTrue(output.Contains("It stopped mattering a while ago"),
            "Without lostDayAtSea the day-counting object must still be offered and must refuse.");
        Assert.IsTrue(output.Contains("This laser rifle isn't just a"),
            "Without corollaArmed in the bag the rifle exchange plays all the same: nothing gates it now.");
        Assert.IsTrue(output.Contains("Give me that meat, even raw, or I'll die!"), "And so does Kriss's line at node 61.");
        Assert.IsFalse(output.Contains("You spend a while trying to guess which of the sounds"), "Old node 82 is gone with the flavour menu.");
        Assert.IsTrue(output.Contains("a few trees aren't"), "Node 9 has one answer, the novel's.");
        Assert.IsFalse(output.Contains("I'm not thrilled about it"),
            "The invented reluctant answer is gone: Corolla's satisfaction only fits the answer the novel gives.");
        Assert.IsFalse(output.Contains("or\nmaybe its opposite"),
            "Corolla's reaction must not hedge between two answers.");
        Assert.IsTrue(output.Contains("You've walked in a slow, complete circle"), "Guessing twice should reach node 117.");
        Assert.IsTrue(output.Contains("the sun is nearly down, and under the branches behind"),
            "Only the doubly-turned crossing arrives on the last light, and it gets there through node 119 (node 111).");
        Assert.IsTrue(output.Contains("after a short walk you decide to go to sleep"),
            "This walk ends the night the same way and reaches node 10.");
        Assert.IsTrue(output.Contains("The trees took more of the day than they ever needed to"),
            "Two turnings bank forestLost, so node 12's stock-taking should play its ragged answer.");
        Assert.IsTrue(output.Contains("The forest turned you around, and that is"),
            "The ragged answer must put the lost hours on the forest, as the novel's zigzag does.");
        Assert.IsFalse(output.Contains("whose bearings did it"),
            "The novel has no error to blame on Kriss: node 12 must not invent one.");
        Assert.IsTrue(output.Contains("I'll never be able to repay my debt to you..."), "Node 15: the debt is part of the one offer on every walk.");

        Assert.IsFalse(output.Contains("We came through that clean."),
            "Node 12's clean refusal belongs to a crossing that went right.");
        Assert.IsFalse(output.Contains("You keep forgetting the one you spent chasing the wrong"), "The day-count payoff must stay behind its flag.");
        Assert.IsFalse(output.Contains("late in the afternoon, with the light still good"), "Never the late-afternoon arrival on this walk (node 110).");
        Assert.IsFalse(output.Contains("rocky hilltop at dusk"), "Nor the dusk one (node 112).");
    }

    /// <summary>
    /// Climb at junction 1, guess at junction 2: the clean copy of junction 2 (105) and the only
    /// walk that sees 107 and 109. Starts at the forest rather than at node 1 - everything before
    /// node 101 is already walked twice above, and repeating it would only buy the same coverage
    /// a third time.
    /// </summary>
    [TestMethod]
    [Timeout(60000)]
    public void ClimbedThenWentOn_IsTurnedAtTheSecondJunctionAndArrivesAtDusk()
    {
        GameEngine engine = BuildScopedEngine(20);
        SetCurrentChapter(engine, 20);

        Task script = Task.Run(async () =>
        {
            int idx = 0;

            idx = await ChooseAsync(idx, "Send Smiurl scrambling up the tallest tree in reach."); // node 101 -> node 102
            idx = await ContinueAsync(idx);                                          // node 102 -> node 105

            idx = await ChooseAsync(idx, "Keep moving; there's no time to keep stopping.", ConsoleKey.DownArrow); // node 105 -> node 107
            idx = await ContinueAsync(idx);                                          // node 107 -> node 109
            idx = await ContinueAsync(idx);                                          // node 109 -> node 112
            idx = await ContinueAsync(idx);                                          // node 112 -> node 12

            await WaitForOutputIndexAsync("formation of grey rock juts up from the highest point of the hill,", idx);
        });

        RunWalkToUnansweredPrompt(engine, script, startNodeId: 101);

        string output = Terminal.GetOutput();
        Assert.IsTrue(output.Contains("comes back down a minute later utterly certain"), "Junction 1 was climbed, so node 102 confirms the bearing.");
        Assert.IsTrue(output.Contains("the forest quietly takes back"), "Guessing at junction 2 should reach node 107.");
        Assert.IsTrue(output.Contains("how much of the morning went on ground you never"), "Node 109 is the clearing that follows it.");
        Assert.IsTrue(output.Contains("rocky hilltop at dusk"),
            "One turning, wherever it happened, arrives at dusk at node 112.");

        Assert.IsFalse(output.Contains("late in the afternoon, with the light still good"), "Not the clean arrival: the forest turned you once.");
        Assert.IsFalse(output.Contains("the sun is nearly down"), "Not the last-light arrival either: only one junction went wrong.");
        Assert.IsFalse(output.Contains("You've walked in a slow, complete circle"), "The full circle needs both guesses.");
    }

    /// <summary>
    /// The mirror: guess at junction 1, climb at junction 2. That routes through 115, the adrift
    /// copy of the junction, and is the only walk that sees 116 and 118 - and it has to land on
    /// the same node 112 as the walk above, because the chapter tracks how many mistakes were
    /// made, not which one.
    /// </summary>
    [TestMethod]
    [Timeout(60000)]
    public void GuessedThenClimbed_RecoversLateAndArrivesOnTheSameTierAsTheOtherSingleMistake()
    {
        GameEngine engine = BuildScopedEngine(20);
        SetCurrentChapter(engine, 20);

        Task script = Task.Run(async () =>
        {
            int idx = 0;

            idx = await ChooseAsync(idx, "Keep going a while longer before he climbs again.", ConsoleKey.DownArrow); // node 101 -> node 103
            idx = await ContinueAsync(idx);                                          // node 103 -> node 115

            idx = await ChooseAsync(idx, "Send Smiurl up once more to fix the bearing."); // node 115 -> node 116
            idx = await ContinueAsync(idx);                                          // node 116 -> node 118
            idx = await ContinueAsync(idx);                                          // node 118 -> node 112
            idx = await ContinueAsync(idx);                                          // node 112 -> node 12

            await WaitForOutputIndexAsync("formation of grey rock juts up from the highest point of the hill,", idx);
        });

        RunWalkToUnansweredPrompt(engine, script, startNodeId: 101);

        // Node 12's optional stock-taking is the only thing that reads forestLost, and this walk
        // stops short of it, so this assertion is what would notice if junction 1's Effect stopped
        // firing - or if 115's climb somehow cleared it.
        Assert.IsTrue(engine.Evaluate(new Condition { Item = "forestLost" }),
            "Junction 1's guess should have banked forestLost on the way through, and nothing at 115 takes it back.");

        string output = Terminal.GetOutput();
        Assert.IsTrue(output.Contains("uncomfortable sense that a particular root or fallen log"),
            "Going on at junction 1 should play node 103, where the forest does the bending.");
        Assert.IsTrue(output.Contains("he tells it to you straight"), "Climbing at 115 should reach node 116, the late correction.");
        Assert.IsTrue(output.Contains("just as certain the certainty"), "Node 118 is the clearing that follows it.");
        Assert.IsTrue(output.Contains("rocky hilltop at dusk"),
            "Both single-turning branches converge on node 112's dusk arrival.");

        Assert.IsFalse(output.Contains("comes back down a minute later utterly certain"), "Node 102 belongs to the other junction-1 branch.");
        Assert.IsFalse(output.Contains("it's the right ground"), "Node 106 is junction 2's clean copy, which this walk never reaches.");
        Assert.IsFalse(output.Contains("the forest quietly takes back"), "Node 107 belongs to the other single-mistake branch.");
        Assert.IsFalse(output.Contains("You've walked in a slow, complete circle"), "The full circle needs both guesses.");
    }

    /// <summary>
    /// Cheapest-first structural pass over the chapter this batch adds from scratch: ids unique,
    /// every childid resolves, every nextline resolves to a linename in its own node, node 1
    /// exists (it is both the chapter's entry point and where a lost fight would restart it),
    /// and exactly one reachable node carries islast.
    /// </summary>
    [TestMethod]
    public void Chapter20Structure_IdsAreUniqueEveryReferenceResolvesAndOneNodeEndsIt()
    {
        Chapter chapter = GetScopedChapters(BuildScopedEngine(20)).Single();

        Assert.AreEqual(20, chapter.Id, "The Id field inside c20.json must match its filename.");
        ChapterStructureAssertions.AssertReferencesResolve(chapter);
        ChapterStructureAssertions.AssertChapterEndsAt(chapter, endsAtNodeId: 15);

        // The forest-eve scene (16-18) was invention laid over "he went to bed": it must stay cut.
        foreach (int cutId in new[] { 16, 17, 18 })
            Assert.IsFalse(chapter.Nodes.Any(n => n.Id == cutId), $"Node {cutId} was cut with the invented night scene.");

        // So must the two-option flavour menu while waiting for dinner (8, 81, 82): not in the novel, not a decision.
        foreach (int cutId in new[] { 8, 81, 82 })
            Assert.IsFalse(chapter.Nodes.Any(n => n.Id == cutId), $"Node {cutId} was cut with the flavour menu.");
        Assert.AreEqual(9, chapter.Nodes.Single(n => n.Id == 7).ChildId, "Node 7 hands straight on to the campfire.");

        // Three junction nodes, not two: 105 and 115 are the same decision reached from a clean
        // morning and from a lost one. All three must be real climb-or-guess forks, not corridors.
        foreach (int junctionId in new[] { 101, 105, 115 })
        {
            ChoiceNode junction = (ChoiceNode)chapter.Nodes.Single(n => n.Id == junctionId);
            Assert.AreEqual(2, junction.Choices.Count, $"Junction {junctionId} should be a straight climb-or-guess fork.");
            Assert.IsNull(junction.Choices[0].Effect, $"Junction {junctionId}'s climb costs only time.");
        }

        // Where the flag is set. The arrival tier is routed by node id, not by the flag; what reads
        // forestLost is node 12's optional stock-taking, which gives the ragged variant to a player
        // who wandered and its refusal to one who did not. It is a flag rather than a counter: 115
        // is reached only by a player who already holds it, which is why the loop above cannot
        // assert on choices[1].
        Assert.AreEqual("forestLost", ((ChoiceNode)chapter.Nodes.Single(n => n.Id == 101)).Choices[1].Effect?.GainItem,
            "Junction 1's guess is where the flag is earned.");
        Assert.AreEqual("forestLost", ((ChoiceNode)chapter.Nodes.Single(n => n.Id == 105)).Choices[1].Effect?.GainItem,
            "Junction 2's guess earns it too, for the player who got junction 1 right.");
        Assert.IsTrue(((ChoiceNode)chapter.Nodes.Single(n => n.Id == 115)).Choices.All(c => c.Effect is null),
            "115 is only reachable from 103, which already awarded forestLost: awarding it again would be dead JSON.");

        // The 2x2 grid. Junction 1 picks WHICH copy of junction 2 you get; the four leaves then
        // collapse onto three arrival tiers by how many guesses were made, not by which ones.
        Assert.AreEqual(105, chapter.Nodes.Single(n => n.Id == 102).ChildId, "Climbing at junction 1 reaches the clean copy of junction 2.");
        Assert.AreEqual(115, chapter.Nodes.Single(n => n.Id == 103).ChildId, "Guessing at junction 1 reaches the adrift copy of junction 2.");

        foreach ((int leaf, int clearing, int arrival) in new[]
        {
            (106, 108, 110), // both climbs     -> late afternoon, the novel's arrival
            (107, 109, 112), // went on at 105  -> dusk
            (116, 118, 112), // went on at 101  -> dusk, the same tier
            (117, 119, 111), // went on twice   -> last light, dark under the trees
        })
        {
            Assert.AreEqual(clearing, chapter.Nodes.Single(n => n.Id == leaf).ChildId, $"Leaf {leaf} should lead to clearing {clearing}.");
            Assert.AreEqual(arrival, chapter.Nodes.Single(n => n.Id == clearing).ChildId, $"Clearing {clearing} should arrive at {arrival}.");
        }

        // Every arrival rejoins at 12, so no branch of the grid can strand the player.
        foreach (int arrival in new[] { 110, 111, 112 })
            Assert.AreEqual(12, chapter.Nodes.Single(n => n.Id == arrival).ChildId, $"Arrival {arrival} should rejoin the spine at node 12.");
    }

    /// <summary>
    /// Node 6 used to hide the end of Corolla's sentence, the Ayonn memory and Kriss's line behind
    /// an optional "ask rifle" gated on corollaArmed, a flag every save holds. Those beats are the
    /// novel's and now sit on the spine (nodes 5 and 61); node 6 is left with the one thing Kriss
    /// does there, which is drink. It must be ungated and need no object, and nothing in the
    /// chapter may read corollaArmed any more (StoryFlowTests lists it as knowingly unspent).
    /// </summary>
    [TestMethod]
    public void Chapter20Node6_DrinkingIsTheOnlyVerbAndNothingGatesTheRifleExchange()
    {
        Chapter chapter = GetScopedChapters(BuildScopedEngine(20)).Single();
        ActionNode node6 = (ActionNode)chapter.Nodes.Single(n => n.Id == 6);

        Assert.AreEqual(1, node6.Actions.Count, "Node 6 has one action: drinking.");
        Assert.AreEqual("drink", node6.Actions[0].Verbs[0], "TAB shows the first verb, so it must be the plain one.");
        Assert.IsTrue(node6.Actions[0].Verbs.Count > 1, "Several plain verbs should reach it.");
        Assert.AreEqual(61, node6.Actions[0].ChildId);
        Assert.IsNull(node6.Actions[0].Condition, "The way out must never be gated.");
        Assert.AreEqual(0, node6.Actions[0].Objects.Count, "The way out must not need an object to be guessed by name.");

        DialogueNode node5 = (DialogueNode)chapter.Nodes.Single(n => n.Id == 5);
        Assert.IsTrue(node5.Dialogues.Any(l => l.Actor == EnCharacter.Corolla && l.Line is not null && l.Line.Contains("laser rifle")),
            "Corolla's rifle line is speech, in a Dialogue node, in her own colour.");

        DialogueNode node61 = (DialogueNode)chapter.Nodes.Single(n => n.Id == 61);
        Assert.AreEqual(EnCharacter.Kriss, node61.Dialogues[0].Actor, "The 'even raw' line is Kriss's.");
        Assert.AreEqual(7, node61.Dialogues[0].ChildId);
    }

    /// <summary>
    /// Node 12, which this batch turned from a Story node into an Action: the
    /// stock-taking is optional and reads forestLost, so the climb has to be the unconditional way
    /// out. It is the chapter's last node before the monolith, so a gate on it would strand the
    /// player at the summit with nowhere to go.
    /// </summary>
    [TestMethod]
    public void Chapter20Node12_TheClimbIsUnconditionalAndTheStockTakingIsOptional()
    {
        Chapter chapter = GetScopedChapters(BuildScopedEngine(20)).Single();
        ActionNode node12 = (ActionNode)chapter.Nodes.Single(n => n.Id == 12);

        List<Kriss.Models.Action> advancing = [.. node12.Actions.Where(a => a.ChildId.HasValue)];

        Assert.AreEqual(1, advancing.Count, "Exactly one action should leave node 12.");
        Assert.AreEqual(13, advancing[0].ChildId);
        Assert.IsNull(advancing[0].Condition, "The climb must never be gated: it is the only way off the summit.");
        Assert.AreEqual(0, advancing[0].Objects.Count, "The way out must not need an object to be guessed by name.");

        ActionObject stockTaking = node12.Actions.SelectMany(a => a.Objects).Single(o => o.Objs.Contains("forest"));
        Assert.AreEqual("forestLost", stockTaking.Condition.Item,
            "The stock-taking is where c20's own forest crossing is read back.");
        Assert.IsFalse(string.IsNullOrWhiteSpace(stockTaking.Condition.Refusal),
            "An item condition still lists its object, so it needs a refusal for the player who crossed clean.");
        Assert.IsFalse(stockTaking.ChildId.HasValue, "The stock-taking is flavour: it must hand the prompt back, not advance.");
    }
}
