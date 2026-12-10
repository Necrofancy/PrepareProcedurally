using System.Threading.Tasks;
using VerifyXunit;
using Xunit;
using Xunit.Abstractions;

namespace Necrofancy.PrepareProcedurally.Test
{
    [UsesVerify]
    public class UnderstandingFinalSkill
    {
        private readonly ITestOutputHelper testOutputHelper;

        public UnderstandingFinalSkill(ITestOutputHelper testOutputHelper)
        {
            this.testOutputHelper = testOutputHelper;
        }

        private static readonly SimpleCurve LevelRandomCurve = new SimpleCurve
        {
            new CurvePoint(0f, 0f),
            new CurvePoint(0.5f, 150f),
            new CurvePoint(4f, 150f),
            new CurvePoint(5f, 25f),
            new CurvePoint(10f, 5f),
            new CurvePoint(15f, 0f)
        };

        [Fact]
        public Task UnderstandingAnimalsSkillChance()
        {
            using var randState = new ConstantRandSeed(123456);
            const int total = 1000000;
            int[] skills = new int[16];
            const int rolls = total;
            for (int i = 0; i < rolls; i++)
            {
                int num = (int)Rand.ByCurve(LevelRandomCurve);
                skills[num]++;
            }

            var finalTally = new List<string>(skills.Length);
            for (int i = 0; i < 16; i++)
            {
                var count = skills[i];
                float percent = (float)count / total;
                var message = $"Animals Skill {i:00}    {count:00000000}   ({percent:P}%))";
                finalTally.Add(message);
            }

            return Verifier.Verify(finalTally);
        }

        [Fact]
        public Task UnderstandingPassionPoints()
        {
            using var randState = new ConstantRandSeed(123456);

            int[] counts = new int[20];
            const int rolls = 1000000;
            for (int i = 0; i < rolls; i++)
            {
                // this is what a generation will come up with.
                float value = 5f + Mathf.Clamp(Rand.Gaussian(), -4f, 4f);

                int unitOfPointFive = (int)(value * 2);
                counts[unitOfPointFive]++;
            }

            List<string> totals = [];
            float pointsUsable = 0;
            foreach (var count in counts)
            {
                var percent = (float)count / rolls;
                var message = $"Effective Passion Points {pointsUsable:F1}: {count:0000000} ({percent:P}%)";
                totals.Add(message);
                testOutputHelper.WriteLine(message);
                pointsUsable += 0.5f;
            }

            return Verifier.Verify(totals);
        }

        [Fact]
        public Task VerifyCurveRanges()
        {
            Dictionary<int, float> values = new Dictionary<int, float>();
            for (int i = 0; i <= 100; i++)
            {
                float percent = i * 0.01f;
                float skillLevel = LevelRandomCurve.AssumingPercentRoll(percent);
                values[i] = skillLevel;
            }

            return Verifier.Verify(values);
        }

        [Fact]
        public Task VerifyIntRanges()
        {
            IntRange defaultSkillRolls = new IntRange(0, 4);
            Dictionary<int, float> values = new Dictionary<int, float>();
            for (int i = 0; i <= 100; i += 5)
            {
                float percent = i * 0.01f;
                float skillLevel = defaultSkillRolls.AssumingPercentRoll(percent);
                values[i] = skillLevel;
            }

            return Verifier.Verify(values);
        }

        [Fact]
        public Task VerifyFloatRanges()
        {
            FloatRange backstoryMultiplierRolls = new FloatRange(1f, 1.4f);
            Dictionary<int, float> values = new Dictionary<int, float>();
            for (int i = 0; i <= 100; i += 5)
            {
                float percent = i * 0.01f;
                float skillLevel = backstoryMultiplierRolls.AssumingPercentRoll(percent);
                values[i] = skillLevel;
            }

            return Verifier.Verify(values);
        }
    }
}
