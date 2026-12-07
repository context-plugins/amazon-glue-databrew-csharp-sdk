using System;
using System.Text.Json.Serialization;
using AmazonGlueDatabrew.Core.Enum;

namespace AmazonGlueDatabrew.Models.Enums;

/// <summary>
/// A criteria to use for Amazon S3 files sorting before their selection. By default uses DESCENDING order, i.e. most recent files are selected first. Another possible value is ASCENDING.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<Order>))]
public sealed class Order : OpenStringEnum<Order>
{
    private Order(string value) : base(value)
    {
    }

    public static readonly Order Descending = new("DESCENDING");

    public static readonly Order Ascending = new("ASCENDING");

    public TResult Match<TResult>(Func<TResult> onDescending,
        Func<TResult> onAscending,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Descending => onDescending(),
            _ when this == Ascending => onAscending(),
            _ => otherwise(Value)
        };

    public void Match(Action onDescending, Action onAscending, Action<string> otherwise)
    {
        if (this == Descending) onDescending();
        else if (this == Ascending) onAscending();
        else otherwise(Value);
    }
}
