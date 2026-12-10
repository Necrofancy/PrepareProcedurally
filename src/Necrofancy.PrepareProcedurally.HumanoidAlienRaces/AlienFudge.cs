using Necrofancy.PrepareProcedurally.Editing;
using Necrofancy.PrepareProcedurally.Rules;
using Necrofancy.PrepareProcedurally.Solving.StateEdits;

namespace Necrofancy.PrepareProcedurally.HumanoidAlienRaces;

public class AlienFudge : Fudge
{
    protected override IEnumerable<Hack> PawnSpecificFudges(Fudging fudging)
    {
        yield break;
    }
}
