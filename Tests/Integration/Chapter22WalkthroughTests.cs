using System;
using System.Linq;
using System.Threading.Tasks;
using KrissJourney.Kriss.Helpers;
using KrissJourney.Kriss.Models;
using KrissJourney.Kriss.Nodes;
using KrissJourney.Kriss.Services;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace KrissJourney.Tests.Integration;

/// <summary>
/// Drives c22 ("SABERINNE"), substantially rewritten by this batch, on the
/// <see cref="ChapterWalkthroughTestBase"/> harness.
///
/// The duel is deliberately three-phased and only the first phase is winnable: node 3 is a real
/// Fight, nodes 4-9 are two forks whose branches all converge because losing ground is the point,
/// and node 11 is the Surge that ends it. Everything after node 12 is the long revelation, which
/// holds no decision at all: its reply blocks are single prompts (the player pulls the next line),
/// because in the source Saberinne's exposition is uninterrupted. The full walk plays the whole
/// chapter; a shorter walk takes the other tactic at both of phase two's forks.
/// </summary>
[TestClass]
public class Chapter22WalkthroughTests : ChapterWalkthroughTestBase
{
    const string SurgeSuccessMarker = "The sword loses its weight, and vanishes from the wall";
    const string FightVictoryMarker = "the warrior meets your lunge with lightning speed";

    [TestMethod]
    [Timeout(300000)]
    public void FullDuel_WinsPhaseOneLosesGroundReleasesTheSurgeAndHearsTheWholeRevelation()
    {
        GameEngine engine = BuildScopedEngine(22);
        SetCurrentChapter(engine, 22);

        Task script = Task.Run(async () =>
        {
            int idx = 0;

            idx = await ContinueAsync(idx);                                          // node 1 -> node 2
            idx = await ContinueAsync(idx);                                          // node 2: break after the description of the warrior
            idx = await ContinueAsync(idx);                                          // node 2: her name, childid line -> node 3

            idx = await ContinueAsync(idx);                                          // node 3: "Prepare to fight!"
            idx = await DriveFightAsync(idx, FightVictoryMarker, qteLength: 42);
            idx = await ContinueAsync(idx);                                          // node 3: victory message -> node 4

            idx = await ChooseAsync(idx, "Meet the sabers blade for blade, force against force."); // node 4 -> node 5
            idx = await ContinueAsync(idx);                                          // node 5 -> node 7
            idx = await ChooseAsync(idx, "Feint low, then reverse the blade at the last instant."); // node 7 -> node 8
            idx = await ContinueAsync(idx);                                          // node 8 -> node 10
            idx = await ContinueAsync(idx);                                          // node 10 -> node 11

            idx = await ContinueAsync(idx);                                          // node 11: "Let it out!"
            idx = await PlaySurgeToVictoryAsync(idx, glyphCount: 16);
            idx = await WaitForOutputIndexAsync(SurgeSuccessMarker, idx, timeoutMs: 15000);
            idx = await ContinueAsync(idx);                                          // node 11: success message -> node 12

            idx = await ContinueAsync(idx);                                          // node 12: the unmasking -> node 13
            idx = await ContinueAsync(idx);                                          // node 13 -> node 14
            idx = await ContinueAsync(idx);                                          // node 14 -> node 15

            idx = await ChooseAsync(idx, "Hold her gaze, and listen.");               // node 15 -> node 16 (reply carries a childid)
            idx = await ContinueAsync(idx);                                          // node 16: break after her account of her own mind
            idx = await ChooseAsync(idx, "Wait for her to explain.");                 // node 16 -> node 17
            idx = await ContinueAsync(idx);                                          // node 17: break after "telekinesis"
            idx = await ContinueAsync(idx);                                          // node 17: break after the Oxengutter night and the door
            idx = await ChooseAsync(idx, "No. I don't believe that.");                // node 17 -> "stops"
            idx = await ContinueAsync(idx);                                          // node 17: childid line -> node 18

            idx = await ContinueAsync(idx);                                          // node 18: break before "It is no longer enough."
            idx = await ContinueAsync(idx);                                          // node 18 -> node 19
            idx = await ChooseAsync(idx, "Say nothing, and let her go on.");          // node 19 -> node 20
            idx = await ContinueAsync(idx);                                          // node 20: break after "I knew the Master"
            idx = await ContinueAsync(idx);                                          // node 20: childid line -> node 21

            idx = await ContinueAsync(idx);                                          // node 21: break after "And so you don't."
            idx = await ContinueAsync(idx);                                          // node 21: the hedge maze -> node 22
            idx = await ContinueAsync(idx);                                          // node 22: break after "not a single word"
            idx = await ContinueAsync(idx);                                          // node 22: break after Theo at the window
            idx = await ContinueAsync(idx);                                          // node 22: break after "it could be possible..."
            idx = await WaitForOutputIndexAsync("I heard you!", idx);                // node 22: Kriss says it aloud, on screen
            idx = await ContinueAsync(idx);                                          // node 22: break after his line
            idx = await ContinueAsync(idx);                                          // node 22: Efeliah's childid line -> node 23

            idx = await ChooseAsync(idx, "Put a hand on her shoulder.");              // node 23 -> "bound"
            idx = await ContinueAsync(idx);                                          // node 23: childid line -> node 24

            idx = await ContinueAsync(idx);                                          // node 24 (islast) -> StartNextChapter(23)
        });

        RunWalkToChapterEnd(engine, script, startNodeId: 1, expectedNextChapterId: 23, scriptTimeoutSeconds: 240);

        string output = Terminal.GetOutput();
        Assert.IsTrue(output.Contains("CHAPTER 22"), "Should have rendered c22's own header at node 1.");
        Assert.IsTrue(output.Contains("I am Saberinne."), "She names herself before the duel, and again after the helm comes off.");
        Assert.IsTrue(output.Contains(FightVictoryMarker), "Phase one is winnable and should have been won.");
        Assert.IsFalse(output.Contains("is defeated!"),
            "Winning the Fight is not defeating the warrior: the victory text opens with the lunge being parried.");
        Assert.IsTrue(output.Contains("It buys you nothing."), "Should take node 5, the brute-force tactic.");
        Assert.IsTrue(output.Contains("the wall is closer now than"), "Should take node 8, the feint-reversal tactic.");
        Assert.IsTrue(output.Contains("could claim they had, and were still alive"), "The faceless-helm beat at node 10 must survive.");
        Assert.IsTrue(output.Contains(SurgeSuccessMarker), "The Surge at node 11 should have been won.");
        Assert.IsTrue(output.Contains("It is a woman."), "Node 12 is the unmasking.");
        Assert.IsTrue(output.Contains("which has the features of a goddess"), "Node 12: the face that makes Efeliah and Smiurl kneel in node 13.");
        Assert.IsFalse(output.Contains("outside of time"), "Her age is Corolla's inference in the garden (node 19), not something the unmasking tells.");
        Assert.IsTrue(output.Contains("You would call it, a little imprecisely, telekinesis"),
            "c22 is where the word telekinesis is finally allowed to be said.");
        Assert.IsTrue(output.Contains("As I can see even now") && output.Contains("Nobody but me could have felt\nKriss arrive from so far away."),
            "Node 16: she is the one reading his mind, and she says what her own mind is before comparing his to it.");
        Assert.IsTrue(output.Contains("put our two universes\nin contact"),
            "Node 16: the mechanism of the crossing, which is why the additional dimensions come up at all.");
        Assert.IsTrue(output.Contains("trying to\nshield the thought from everyone else") && output.Contains("Saberinne confirms it aloud."),
            "Node 17: Ef shields her aside and Saberinne answers it aloud, which is what node 22's shield line pays off.");
        Assert.IsTrue(output.Contains("or when you hung between sleep and waking"),
            "Node 17: why the call only ever reached Kriss half-asleep (pays off c20).");
        Assert.IsTrue(output.Contains("possible for you all to arrive here, this night"),
            "Node 17: the story's only explanation of how the party entered the besieged city (pays off c21).");
        Assert.IsTrue(output.Contains("is what keeps you from actually managing it"), "Node 17's \"stops\" line closes the mountain beat.");
        Assert.IsTrue(output.Contains("Wait a moment, do you remember the legend?") && output.Contains("\"Which legend?\" the others ask."),
            "Node 20: Kriss's question is a line the engine prints, and the others ask which legend before he tells it.");
        Assert.IsTrue(output.Contains("That's funny. I knew nothing about that!"),
            "Node 20: the dream is the one thing Saberinne did not know.");
        Assert.IsTrue(output.Contains("That seems really surprising to me, given the circumstances..."),
            "Node 20: Kriss's remark is printed as his own line.");
        Assert.IsTrue(output.Contains("Saberinne puts a finger to your lips"),
            "Node 21: the finger goes to his lips (\"gli porto' un dito alle labbra\"), not to her own.");
        Assert.IsTrue(output.Contains("Your lips burn as if fire were being poured over them"),
            "Node 21: the beat that makes \"we did nothing but exchange our thoughts\" something Efeliah can call a lie.");
        Assert.IsFalse(output.Contains("We'll be by the fountain."), "Node 21: the others simply move away; Corolla has no line there.");
        Assert.IsTrue(output.Contains("Saberinne leads you all to your quarters"),
            "Node 22: she takes them indoors before she withdraws, so the window and the bed have a room to be in.");
        Assert.IsTrue(output.Contains("In the garden we did nothing but exchange our thoughts"),
            "Node 22: Kriss volunteers the garden line himself.");
        Assert.IsTrue(output.Contains("I heard you!"),
            "Kriss's answer to the shielded thought is a spoken line the engine prints, not a reply it swallows.");
        Assert.IsTrue(output.Contains("So far, only Saberinne has ever"), "Should reach Efeliah's shielded-thought payoff at node 22.");
        Assert.IsTrue(output.Contains("Nothing bad has happened to me, Corolla, I promise you."),
            "Kriss's reassurance at node 23 is part of his spoken line, not a reply the engine never echoes.");
        Assert.IsTrue(output.Contains("is bound to Saberinne's"), "Should reach the binding at node 23.");
        Assert.IsTrue(output.Contains("With that, you each retire to your own rooms."), "Should reach the chapter's last line at node 24.");
        // c23 opens on dinner the same evening and announces the plan there ("Tomorrow, at dawn...").
        // c22 must not spend that a chapter early, nor put Kriss to bed before the dinner.
        Assert.IsFalse(output.Contains("Tomorrow"), "c22 must not announce tomorrow: that is c23's reveal.");
        Assert.IsFalse(output.Contains("Sleep takes you"), "Kriss does not sleep at the end of c22: c23 opens the same evening.");

        Assert.IsFalse(output.Contains("You veer wide, aiming for the gap"), "Never node 6 on this walk.");
        Assert.IsFalse(output.Contains("You abandon caution entirely"), "Never node 9 on this walk.");
    }

    /// <summary>
    /// The other tactic at each of phase two's forks. Starts at node 4 so the losing-ground
    /// branches can be covered without replaying the Fight, and stops at the Surge's own prompt.
    /// </summary>
    [TestMethod]
    [Timeout(120000)]
    public void PhaseTwoAlternateTactics_LoseTheSameGroundAndReachTheSameWall()
    {
        GameEngine engine = BuildScopedEngine(22);
        SetCurrentChapter(engine, 22);

        Task script = Task.Run(async () =>
        {
            int idx = 0;

            idx = await ChooseAsync(idx, "Break the rhythm, cut in from an angle left unguarded.", ConsoleKey.DownArrow); // node 4 -> node 6
            idx = await ContinueAsync(idx);                                          // node 6 -> node 7
            idx = await ChooseAsync(idx, "Abandon finesse. Throw everything into one overhead cut.", ConsoleKey.DownArrow); // node 7 -> node 9
            idx = await ContinueAsync(idx);                                          // node 9 -> node 10
            idx = await ContinueAsync(idx);                                          // node 10 -> node 11 (Surge), whose own prompt is left unanswered

            await WaitForOutputIndexAsync("The blade rests, patient, against your throat.", idx);
        });

        RunWalkToUnansweredPrompt(engine, script, startNodeId: 4);

        string output = Terminal.GetOutput();
        Assert.IsTrue(output.Contains("You veer wide, aiming for the gap"), "Should take node 6 this time.");
        Assert.IsTrue(output.Contains("You abandon caution entirely"), "Should take node 9 this time.");
        Assert.IsTrue(output.Contains("Suddenly you find the wall at your back"), "Both forks must converge on node 10 all the same.");
        Assert.IsFalse(output.Contains("You throw your whole weight behind the next exchange"), "Never node 5 on this walk.");
        Assert.IsFalse(output.Contains("You drop low, and at the very last instant"), "Never node 8 on this walk.");
    }

    /// <summary>
    /// Replaces the walk that took "the other reply" at every prompt of the revelation: there is
    /// no other reply any more. Every pair was two wordings pointing at the same target, and
    /// DialogueNode never echoes the chosen reply, so both rows printed the same thing. Each block
    /// is now one prompt. This pins that shape: a reply block in c22 that offers more than one row
    /// must lead to more than one place.
    /// </summary>
    [TestMethod]
    public void Chapter22Structure_NoReplyBlockOffersRewordingsOfOneAnswer()
    {
        Chapter chapter = GetScopedChapters(BuildScopedEngine(22)).Single();

        foreach (DialogueNode node in chapter.Nodes.OfType<DialogueNode>())
            foreach (DialogueLine line in node.Dialogues.Where(l => l.Replies is { Count: > 1 }))
                Assert.IsTrue(
                    line.Replies.Select(r => (r.ChildId, r.NextLine)).Distinct().Count() > 1,
                    $"Node {node.Id}: a reply block whose rows all lead to the same place is a reworded press-a-key, not a choice.");

        // The two source lines that used to ride on replies are spoken lines now.
        DialogueNode back = (DialogueNode)chapter.Nodes.Single(n => n.Id == 22);
        Assert.IsTrue(back.Dialogues.Any(l => l.Actor == EnCharacter.Kriss && l.Line == "I heard you!"),
            "\"Ti ho sentito!\" must be a Kriss line in node 22.");

        // "Nel giardino non abbiamo fatto altro che scambiarci i nostri pensieri" is Kriss's claim,
        // and "Mente" is Efeliah's verdict on it. Given to Efeliah, she would be calling her own
        // sentence a lie.
        // Node 20: "La cosa mi sembra davvero sorprendente, date le circostanze..." is Kriss's
        // remark. Saberinne says only that she knew nothing of the dream; she does not explain it.
        DialogueNode garden = (DialogueNode)chapter.Nodes.Single(n => n.Id == 20);
        DialogueLine surprising = garden.Dialogues.Single(l => l.Line.Contains("given the circumstances"));
        Assert.AreEqual(EnCharacter.Kriss, surprising.Actor, "The remark on the dream is Kriss's, per source ch. XXIII.");
        Assert.IsFalse(garden.Dialogues.Any(l => l.Actor == EnCharacter.Saberinne && l.Line.Contains("on his own")),
            "The source gives no ruling on where the Master's dream came from.");
        DialogueLine master = garden.Dialogues.Single(l => l.Line.StartsWith("I knew the Master."));
        Assert.IsTrue(master.Line.Contains("Your community is the product"),
            "She tells Efeliah what came of that meeting before Kriss brings up the legend.");

        DialogueLine alibi = back.Dialogues.Single(l => l.Line.StartsWith("In the garden we did nothing but"));
        Assert.AreEqual(EnCharacter.Kriss, alibi.Actor, "The garden claim is Kriss's, per source ch. XXIII.");
        DialogueLine verdict = back.Dialogues.Single(l => l.Line == "He's lying.");
        Assert.AreEqual(EnCharacter.Efeliah, verdict.Actor);
        Assert.IsTrue(verdict.IsTelepathy, "Efeliah thinks it at Corolla; it is not said aloud.");
        Assert.IsTrue(back.Dialogues.IndexOf(alibi) < back.Dialogues.IndexOf(verdict),
            "The claim must come before the thought that calls it a lie.");
    }

    /// <summary>
    /// The revelation is long and almost all Dialogue. A beat is what DialogueNode prints before
    /// it stops for a key: up to a break, a reply prompt, or the line that leaves the node. No beat
    /// may run past about a screen (30 rows, counted from the line breaks in the JSON), because an
    /// arrow key on a reply prompt clears and reprints the whole beat, and a longer one has
    /// scrolled off the top by then. A break that shares a line with a childid would ask for two
    /// keys in a row, and one that shares a line with replies would leave the prompt alone on an
    /// empty screen.
    /// </summary>
    [TestMethod]
    public void Chapter22Structure_NoDialogueBeatRunsPastAScreen()
    {
        Chapter chapter = GetScopedChapters(BuildScopedEngine(22)).Single();
        static int Rows(string s) => string.IsNullOrEmpty(s) ? 0 : s.Count(c => c == '\n') + 1;

        foreach (DialogueNode node in chapter.Nodes.OfType<DialogueNode>())
        {
            int rows = Rows(node.Text);

            foreach (DialogueLine line in node.Dialogues)
            {
                rows += (line.PreComment != null ? Rows(line.PreComment) + 2 : 0) + Rows(line.Line) + Rows(line.Comment) + 2;

                bool leaves = line.ChildId.HasValue || line.Replies is { Count: > 0 };
                Assert.IsFalse(line.Break && leaves, $"Node {node.Id}: a break on a line that also exits or prompts.");

                if (line.Break || leaves)
                {
                    Assert.IsTrue(rows <= 30, $"Node {node.Id}: a beat of {rows} rows with no break.");
                    rows = 0;
                }
            }
        }
    }

    /// <summary>
    /// Structural pass. The interesting shape here is that phase two is deliberately unwinnable:
    /// both forks converge, so no tactic can be "the right one". That is worth pinning, because
    /// a later edit giving one branch its own childid would quietly turn a scripted defeat into
    /// a puzzle the player can fail at.
    /// </summary>
    [TestMethod]
    public void Chapter22Structure_PhaseTwoIsUnwinnableByConstructionAndTheDuelIsCalibrated()
    {
        Chapter chapter = GetScopedChapters(BuildScopedEngine(22)).Single();

        Assert.AreEqual(22, chapter.Id, "The Id field inside c22.json must match its filename.");
        ChapterStructureAssertions.AssertReferencesResolve(chapter);
        ChapterStructureAssertions.AssertChapterEndsAt(chapter, endsAtNodeId: 24);

        foreach ((int fork, int[] branches, int join) in new[]
        {
            (4, new[] { 5, 6 }, 7),
            (7, new[] { 8, 9 }, 10),
        })
        {
            ChoiceNode forkNode = (ChoiceNode)chapter.Nodes.Single(n => n.Id == fork);
            CollectionAssert.AreEquivalent(branches, forkNode.Choices.Select(c => c.ChildId).ToArray(),
                $"Node {fork} should offer exactly its two tactics.");

            foreach (int branch in branches)
                Assert.AreEqual(join, chapter.Nodes.Single(n => n.Id == branch).ChildId,
                    $"Node {branch} must converge on {join}: phase two is a scripted loss, not a puzzle.");
        }

        // The Surge that ends the duel is never a Game Over: no failurechildid means the player
        // simply gathers the rage again on the spot.
        SurgeNode release = (SurgeNode)chapter.Nodes.Single(n => n.Id == 11);
        Assert.IsNull(release.Challenge.FailureChildId, "Failing the release must retry in place, not route anywhere.");
        Assert.AreEqual(12, release.ChildId);

        Assert.IsTrue(chapter.Nodes.Any(n => n is FightNode), "Phase one is a real Fight node.");
        Encounter exchange = chapter.Nodes.OfType<FightNode>().Single().Encounter;
        Assert.AreEqual(string.Empty, exchange.FoeDefeatedMessage,
            "The engine's \"<foe> is defeated!\" line stays off: the warrior is not defeated in phase one.");
        // The foe's name is printed every round ("You deal N damage to <name>."). The figure has
        // given a name in a thousand voices, but who is under the helm is node 12's to show.
        Assert.IsFalse(exchange.Foes.Any(f => f.Name.Contains("Saberinne")),
            "The Fight must not label the armored figure 'Saberinne' before the unmasking.");
        // The loser has seen neither the kick nor the wait, and this opponent does not kill.
        Assert.IsFalse(exchange.DefeatMessage.Contains("scramble") || exchange.DefeatMessage.Contains("second chance"),
            "The defeat text must not refer to beats that exist only in the victory text.");
        Assert.IsFalse(exchange.VictoryMessage.Contains("no ground left to give away"),
            "Phase two is about giving ground until the wall; phase one cannot end by saying there is none left.");
        Assert.IsTrue(ProwessHelper.IsDefined(22),
            "A chapter with a Fight node needs its own Prowess entry, not the nearest-chapter fallback.");
    }
}
