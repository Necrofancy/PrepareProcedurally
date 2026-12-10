using Necrofancy.PrepareProcedurally.Editing;
using Necrofancy.PrepareProcedurally.Solving.StateEdits;

namespace Necrofancy.PrepareProcedurally.Rules;

public interface IPawnFudge
{
    void FudgePawnGeneration(Fudging fudging);
}
