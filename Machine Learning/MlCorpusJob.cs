using Hangfire;
using Microsoft.Extensions.Logging;

namespace VitalO.MachineLearning
{
    public sealed class MlCorpusJob(
        VitalOSampleGenerator generator,
        ILogger<MlCorpusJob> logger)
    {
        // Attempts = 0 so a full disk doesn't re-run half-written 1M-row shards
        [AutomaticRetry(Attempts = 0, OnAttemptsExceeded = AttemptsExceededAction.Fail)]
        public async Task Generate10MAsync(CancellationToken ct = default)
        {
            const string outputDir = "/var/lib/vitalo/ml-corpus-10m";

            logger.LogInformation("Starting 10M sample generation in {OutputDir}", outputDir);

            var shards = await generator.GenerateShardedJsonlAsync(
                outputDirectory: outputDir,
                totalRows: 10_000_000,
                rowsPerShard: 1_000_000,
                baseSeed: 42,
                cancellationToken: ct);

            logger.LogInformation("Done. Created {Count} shard files.", shards.Count);
        }
    }
}