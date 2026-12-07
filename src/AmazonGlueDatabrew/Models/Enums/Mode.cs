using System;
using System.Text.Json.Serialization;
using AmazonGlueDatabrew.Core.Enum;

namespace AmazonGlueDatabrew.Models.Enums;

/// <summary>
/// A value that determines whether the profile job is run on the entire dataset or a specified number of rows. This value must be one of the following: FULL_DATASET - The profile job is run on the entire dataset. CUSTOM_ROWS - The profile job is run on the number of rows specified in the Size parameter.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<Mode>))]
public sealed class Mode : OpenStringEnum<Mode>
{
    private Mode(string value) : base(value)
    {
    }

    public static readonly Mode FullDataset = new("FULL_DATASET");

    public static readonly Mode CustomRows = new("CUSTOM_ROWS");

    public TResult Match<TResult>(Func<TResult> onFullDataset,
        Func<TResult> onCustomRows,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == FullDataset => onFullDataset(),
            _ when this == CustomRows => onCustomRows(),
            _ => otherwise(Value)
        };

    public void Match(Action onFullDataset, Action onCustomRows, Action<string> otherwise)
    {
        if (this == FullDataset) onFullDataset();
        else if (this == CustomRows) onCustomRows();
        else otherwise(Value);
    }
}
