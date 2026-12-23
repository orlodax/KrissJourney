using System.Collections.Generic;

namespace KrissJourney.Kriss.Models;

public class Encounter
{
    public IEnumerable<Foe> Foes { get; set; }
    public string DefeatMessage { get; set; }
    public string VictoryMessage { get; set; }

    /// <summary>
    /// What the fight prints when a foe's health reaches zero. Null (the default) prints
    /// "&lt;foe name&gt; is defeated!"; an empty string prints nothing; any other text is printed
    /// in its place. For fights whose victory text is not a defeat of the foe (c22 node 3).
    /// </summary>
    public string FoeDefeatedMessage { get; set; }
    public int QteCycles { get; set; } = 3;
    public int QteLength { get; set; } = 20;
    public float QteSpeedFactor { get; set; } = 1f;
    public int QteWidth { get; set; } = 2;
}

public class Foe
{
    public string Name { get; set; }
    public int Health { get; set; }
    public int Damage { get; set; }
    public int AttacksPerRound { get; set; } = 1;
}
