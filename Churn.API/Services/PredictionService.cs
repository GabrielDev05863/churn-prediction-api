using Microsoft.ML;
using Microsoft.ML.Data;

public class PredictionService
{
    private readonly PredictionEngine<ClienteData, ClientePrediction> _engine;

    public PredictionService()
    {
        var context = new MLContext();
        var model = context.Model.Load("model.zip", out _);
        _engine = context.Model.CreatePredictionEngine<ClienteData, ClientePrediction>(model);
    }

    public ClientePrediction Predict(ClienteData cliente)
    {
        return _engine.Predict(cliente);
    }
}
