using System;
using System.Text.Json.Serialization;
using AmazonGlueDatabrew.Core.Enum;

namespace AmazonGlueDatabrew.Models.Enums;

/// <summary>
/// The data format of the output of the job.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<FormatAwsGlueDataBrewJobsApi>))]
public sealed class FormatAwsGlueDataBrewJobsApi : OpenStringEnum<FormatAwsGlueDataBrewJobsApi>
{
    private FormatAwsGlueDataBrewJobsApi(string value) : base(value)
    {
    }

    public static readonly FormatAwsGlueDataBrewJobsApi Csv = new("CSV");

    public static readonly FormatAwsGlueDataBrewJobsApi Json = new("JSON");

    public static readonly FormatAwsGlueDataBrewJobsApi Parquet = new("PARQUET");

    public static readonly FormatAwsGlueDataBrewJobsApi Glueparquet = new("GLUEPARQUET");

    public static readonly FormatAwsGlueDataBrewJobsApi Avro = new("AVRO");

    public static readonly FormatAwsGlueDataBrewJobsApi Orc = new("ORC");

    public static readonly FormatAwsGlueDataBrewJobsApi Xml = new("XML");

    public static readonly FormatAwsGlueDataBrewJobsApi Tableauhyper = new("TABLEAUHYPER");

    public TResult Match<TResult>(Func<TResult> onCsv,
        Func<TResult> onJson,
        Func<TResult> onParquet,
        Func<TResult> onGlueparquet,
        Func<TResult> onAvro,
        Func<TResult> onOrc,
        Func<TResult> onXml,
        Func<TResult> onTableauhyper,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Csv => onCsv(),
            _ when this == Json => onJson(),
            _ when this == Parquet => onParquet(),
            _ when this == Glueparquet => onGlueparquet(),
            _ when this == Avro => onAvro(),
            _ when this == Orc => onOrc(),
            _ when this == Xml => onXml(),
            _ when this == Tableauhyper => onTableauhyper(),
            _ => otherwise(Value)
        };

    public void Match(Action onCsv,
        Action onJson,
        Action onParquet,
        Action onGlueparquet,
        Action onAvro,
        Action onOrc,
        Action onXml,
        Action onTableauhyper,
        Action<string> otherwise)
    {
        if (this == Csv) onCsv();
        else if (this == Json) onJson();
        else if (this == Parquet) onParquet();
        else if (this == Glueparquet) onGlueparquet();
        else if (this == Avro) onAvro();
        else if (this == Orc) onOrc();
        else if (this == Xml) onXml();
        else if (this == Tableauhyper) onTableauhyper();
        else otherwise(Value);
    }
}
