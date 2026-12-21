using Microsoft.ML;

namespace VitalO.MachineLearning
{
    public class VitalOMlTrainer
    {
        private readonly MLContext _mlContext = new(seed: 42);

        public MlTrainingResult TrainAndSave(
            IEnumerable<VitalOClassificationInput> trainingSamples,
            string outputZipPath)
        {
            var samples = trainingSamples.ToList();
            if (samples.Count < 10)
            {
                throw new InvalidOperationException(
                    "At least 10 labeled samples are required to train and evaluate an ML.NET model.");
            }

            var directory = Path.GetDirectoryName(outputZipPath);
            if (!string.IsNullOrWhiteSpace(directory))
            {
                Directory.CreateDirectory(directory);
            }

            IDataView dataView = _mlContext.Data.LoadFromEnumerable(samples);
            var split = _mlContext.Data.TrainTestSplit(dataView, testFraction: 0.2);

            var pipeline = _mlContext.Transforms.Conversion
                .MapValueToKey(outputColumnName: "Label", inputColumnName: nameof(VitalOClassificationInput.Label))
                .Append(_mlContext.Transforms.Text.FeaturizeText(
                    outputColumnName: "TextFeats",
                    inputColumnName: nameof(VitalOClassificationInput.Text)))
                .Append(_mlContext.Transforms.Text.FeaturizeText(
                    outputColumnName: "EntityTypeFeats",
                    inputColumnName: nameof(VitalOClassificationInput.EntityType)))
                .Append(_mlContext.Transforms.Concatenate(
                    "Features",
                    "TextFeats",
                    "EntityTypeFeats",
                    nameof(VitalOClassificationInput.Amount)))
                .Append(_mlContext.MulticlassClassification.Trainers.SdcaMaximumEntropy(
                    labelColumnName: "Label",
                    featureColumnName: "Features"))
                .Append(_mlContext.Transforms.Conversion.MapKeyToValue(
                    outputColumnName: "PredictedLabel",
                    inputColumnName: "PredictedLabel"));

            ITransformer trainedModel = pipeline.Fit(split.TrainSet);
            IDataView predictions = trainedModel.Transform(split.TestSet);

            var metrics = _mlContext.MulticlassClassification.Evaluate(
                predictions,
                labelColumnName: "Label",
                predictedLabelColumnName: "PredictedLabel");

            _mlContext.Model.Save(trainedModel, dataView.Schema, outputZipPath);

            return new MlTrainingResult(
                outputZipPath,
                Math.Round((decimal)metrics.MicroAccuracy, 4),
                Math.Round((decimal)metrics.MacroAccuracy, 4));
        }
    }
}
