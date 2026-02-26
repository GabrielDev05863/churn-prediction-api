using Microsoft.ML;

var context = new MLContext();


//Carregar os dados de treinamento

var basePath = AppContext.BaseDirectory;
var filePath = Path.Combine(basePath, "Data", "churn-data.csv");

Console.WriteLine("Caminho usado:");
Console.WriteLine(filePath);
Console.WriteLine("Existe? " + File.Exists(filePath));

var data = context.Data.LoadFromTextFile<ClienteData>(
    path: filePath,
    hasHeader: true,
    separatorChar: ','
);
// Criar pippeline

var pipeline = context.Transforms.Concatenate("Features",
    nameof(ClienteData.Idade),
    nameof(ClienteData.TempoCliente),
    nameof(ClienteData.FrequenciaUso),
    nameof(ClienteData.Reclamacoes),
    nameof(ClienteData.ValorPago)).Append(context.BinaryClassification.Trainers.FastTree());


//Treinar Modelo
var model = pipeline.Fit(data);

//Avaliação do modelo
var predictions = model.Transform(data);
var metrics = context.BinaryClassification.Evaluate(predictions);

Console.WriteLine($"Accuracy: {metrics.Accuracy}");
Console.WriteLine($"AUC: {metrics.AreaUnderRocCurve}");
Console.WriteLine($"F1 Score: {metrics.F1Score}");

//Salvar Modelo

context.Model.Save(model, data.Schema, "model.zip");

Console.WriteLine("modelo treinado e salvo com sucesso ");