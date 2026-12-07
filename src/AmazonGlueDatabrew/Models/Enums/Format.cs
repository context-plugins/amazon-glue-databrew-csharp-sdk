using System;
using System.Text.Json.Serialization;
using AmazonGlueDatabrew.Core.Enum;

namespace AmazonGlueDatabrew.Models.Enums;

/// <summary>
/// The file format of a dataset that is created from an Amazon S3 file or folder.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<Format>))]
public sealed class Format : OpenStringEnum<Format>
{
    private Format(string value) : base(value)
    {
    }

    public static readonly Format Csv = new("CSV");

    public static readonly Format Json = new("JSON");

    public static readonly Format Parquet = new("PARQUET");

    public static readonly Format Excel = new("EXCEL");

    public static readonly Format Orc = new("ORC");

    public TResult Match<TResult>(Func<TResult> onCsv,
        Func<TResult> onJson,
        Func<TResult> onParquet,
        Func<TResult> onExcel,
        Func<TResult> onOrc,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Csv => onCsv(),
            _ when this == Json => onJson(),
            _ when this == Parquet => onParquet(),
            _ when this == Excel => onExcel(),
            _ when this == Orc => onOrc(),
            _ => otherwise(Value)
        };

    public void Match(Action onCsv,
        Action onJson,
        Action onParquet,
        Action onExcel,
        Action onOrc,
        Action<string> otherwise)
    {
        if (this == Csv) onCsv();
        else if (this == Json) onJson();
        else if (this == Parquet) onParquet();
        else if (this == Excel) onExcel();
        else if (this == Orc) onOrc();
        else otherwise(Value);
    }
}
