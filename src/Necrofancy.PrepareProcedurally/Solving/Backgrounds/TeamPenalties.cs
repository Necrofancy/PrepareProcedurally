using Necrofancy.PrepareProcedurally.Solving.Backgrounds;

namespace Necrofancy.PrepareProcedurally.Solving.Weighting;

public static class TeamPenalties
{
    public const float RepeatedForcedTraitFactor = 0.66f;

    public static WeightBackgroundAlgorithm PenalizingRepeatedForcedTraits(
        this WeightBackgroundAlgorithm inner,
        IEnumerable<PawnPossibility> teammates,
        float factor = RepeatedForcedTraitFactor)
    {
        var counts = new Dictionary<(TraitDef, int?), int>();
        foreach (var mate in teammates)
        foreach (var t in mate.Background.Traits)
            counts[(t.def, t.degree)] = counts.TryGetValue((t.def, t.degree), out var n) ? n + 1 : 1;

        if (counts.Count == 0)
            return inner;

        return possibility =>
        {
            var weight = inner(possibility);
            if (weight <= 0)
                return weight;
            foreach (var t in possibility.Traits)
                if (counts.TryGetValue((t.def, t.degree), out var n))
                    weight *= Mathf.Pow(factor, n);
            return weight;
        };
    }
}
