using Hangfire;
using Microsoft.Extensions.Logging;
using VitalO.Context;
using VitalO.Entities;
using VitalO.MachineLearning;

namespace VitalO.Jobs
{
    public sealed class MlTrainingJob(
        VitalOContext dbContext,
        VitalOMlTrainer trainer,
        ILogger<MlTrainingJob> logger)
    {
        [AutomaticRetry(Attempts = 0, OnAttemptsExceeded = AttemptsExceededAction.Fail)]
        public async Task TrainVersionAsync(
            string modelName,
            string versionLabel,
            string corpusDirectory = "/var/lib/vitalo/ml-corpus-10m",
            string outputZipPath = "/var/lib/vitalo/models/vitalo-v1.zip",
            long maxSyntheticRows = 450_000,
            CancellationToken ct = default)
        {
            var runner = new VitalOMlTrainingRunner(dbContext, trainer);

            MlTrainingResult result = await runner.TrainFromShardsAndFeedbackAsync(
                corpusDirectory: corpusDirectory,
                outputZipPath: outputZipPath,
                maxSyntheticRows: maxSyntheticRows,
                cancellationToken: ct);

            // Optional: record ArtifactPath, MicroAccuracy, and MacroAccuracy on a candidate AIModel row
            // before activating it via your AIModelService[cite: 48].
            logger.LogInformation(
                "Trained {Name} {Version} -> {Path} (Micro={Micro}, Macro={Macro})",
                modelName, versionLabel, result.ModelPath, result.MicroAccuracy, result.MacroAccuracy);
        }
    }
}