using Necrofancy.PrepareProcedurally.Solving.StateEdits;

namespace Necrofancy.PrepareProcedurally.Rules;

public abstract class Fudge : IPawnFudge
{
    public void FudgePawnGeneration(Fudging fudging)
    {
        PrePawnGeneration(fudging);

        try
        {
            using (EditSequence.Apply(PawnSpecificFudges(fudging)))
                Generate(fudging);
        }
        catch (Exception e)
        {
            DoUnguidedReroll(fudging, e);
            throw;
        }

        // I swear this was not meant to read like minced-oath censoring of swears; it just ended up that way
        if (fudging.Slot.Pawn is null)
        {
            DoUnguidedReroll(fudging);
            return;
        }

        PostPawnGeneration(fudging);
    }

    protected abstract IEnumerable<Hack> PawnSpecificFudges(Fudging fudging);

    protected virtual void PrePawnGeneration(Fudging fudging) { }

    protected virtual void Generate(Fudging fudging) => StartingPawnUtility.RandomizeInPlace(fudging.Slot.Pawn);

    protected virtual void DoUnguidedReroll(Fudging fudging, Exception e = null)
    {
        Logging.Error("Pawn generation failed, trying to reroll without fudges." + e);
        var rerolled = StartingPawnUtility.NewGeneratedStartingPawn(fudging.Slot.Index);
        Find.GameInitData.startingAndOptionalPawns[fudging.Slot.Index] = rerolled;
    }

    protected virtual void PostPawnGeneration(Fudging fudging) { }
}
