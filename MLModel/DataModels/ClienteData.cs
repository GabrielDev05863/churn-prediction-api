using System;
using Microsoft.ML.Data;

public class ClienteData
{
    [LoadColumn(0)]
    public float Idade { get; set; }

    [LoadColumn(1)]
    public float TempoCliente { get; set; }

    [LoadColumn(2)]
    public float FrequenciaUso { get; set; }

    [LoadColumn(3)]
    public float Reclamacoes { get; set; }

    [LoadColumn(4)]
    public float ValorPago { get; set; }

    [LoadColumn(5)]
    [ColumnName("Label")]
    public bool Cancelou { get; set; }
}