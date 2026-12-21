using Microsoft.ML.Data;

namespace VitalO.MachineLearning
{
    public class VitalOClassificationInput
    {
        public string Text { get; set; } = string.Empty;
        public string EntityType { get; set; } = string.Empty;
        public float Amount { get; set; }
        public string Label { get; set; } = string.Empty;
    }

    public class VitalOClassificationPrediction
    {
        [ColumnName("PredictedLabel")]
        public string PredictedLabel { get; set; } = string.Empty;

        public float[] Score { get; set; } = [];
    }

    public sealed record MlTrainingResult(
        string ModelPath,
        decimal MicroAccuracy,
        decimal MacroAccuracy);
}
