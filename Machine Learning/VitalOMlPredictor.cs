using Microsoft.ML;

namespace VitalO.MachineLearning
{
    public class VitalOMlPredictor
    {
        private readonly MLContext _mlContext = new();

        public VitalOClassificationPrediction Predict(string modelZipPath, VitalOClassificationInput input)
        {
            if (string.IsNullOrWhiteSpace(modelZipPath) || !File.Exists(modelZipPath))
            {
                throw new FileNotFoundException($"ML.NET model artifact not found at '{modelZipPath}'.", modelZipPath);
            }

            ITransformer model = _mlContext.Model.Load(modelZipPath, out _);
            var engine = _mlContext.Model.CreatePredictionEngine<VitalOClassificationInput, VitalOClassificationPrediction>(model);

            return engine.Predict(input);
        }

        public string? PredictWeightedEnsemble(
            IEnumerable<(string ZipPath, decimal Weight)> weightedModels,
            VitalOClassificationInput input)
        {
            var scoresByLabel = new Dictionary<string, double>(StringComparer.OrdinalIgnoreCase);

            foreach (var (zipPath, weight) in weightedModels)
            {
                if (string.IsNullOrWhiteSpace(zipPath) || !File.Exists(zipPath))
                {
                    continue;
                }

                var prediction = Predict(zipPath, input);
                if (string.IsNullOrWhiteSpace(prediction.PredictedLabel))
                {
                    continue;
                }

                double contribution = (double)(weight <= 0m ? 1m : weight);
                scoresByLabel[prediction.PredictedLabel] =
                    scoresByLabel.GetValueOrDefault(prediction.PredictedLabel) + contribution;
            }

            return scoresByLabel
                .OrderByDescending(kvp => kvp.Value)
                .Select(kvp => kvp.Key)
                .FirstOrDefault();
        }
    }
}