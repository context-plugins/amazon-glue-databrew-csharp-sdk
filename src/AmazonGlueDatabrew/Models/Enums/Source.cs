using System;
using System.Text.Json.Serialization;
using AmazonGlueDatabrew.Core.Enum;

namespace AmazonGlueDatabrew.Models.Enums;

/// <summary>
/// The location of the data for the dataset, either Amazon S3 or the Glue Data Catalog.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<Source>))]
public sealed class Source : OpenStringEnum<Source>
{
    private Source(string value) : base(value)
    {
    }

    public static readonly Source S3 = new("S3");

    public static readonly Source DataCatalog = new("DATA-CATALOG");

    public static readonly Source Database = new("DATABASE");

    public TResult Match<TResult>(Func<TResult> onS3,
        Func<TResult> onDataCatalog,
        Func<TResult> onDatabase,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == S3 => onS3(),
            _ when this == DataCatalog => onDataCatalog(),
            _ when this == Database => onDatabase(),
            _ => otherwise(Value)
        };

    public void Match(Action onS3, Action onDataCatalog, Action onDatabase, Action<string> otherwise)
    {
        if (this == S3) onS3();
        else if (this == DataCatalog) onDataCatalog();
        else if (this == Database) onDatabase();
        else otherwise(Value);
    }
}
