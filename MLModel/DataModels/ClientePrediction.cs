using System;
using Microsoft.ML.Data;



public class ClientePrediction
{
    [ColumnName("PredictedLabel")]
    public bool VaiCancelar { get; set; }

    public float Probability { get; set; }
    public float Score { get; set; }
}
