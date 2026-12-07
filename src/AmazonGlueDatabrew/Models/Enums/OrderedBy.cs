using System;
using System.Text.Json.Serialization;
using AmazonGlueDatabrew.Core.Enum;

namespace AmazonGlueDatabrew.Models.Enums;

/// <summary>
/// A criteria to use for Amazon S3 files sorting before their selection. By default uses LAST_MODIFIED_DATE as a sorting criteria. Currently it's the only allowed value.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<OrderedBy>))]
public sealed class OrderedBy : OpenStringEnum<OrderedBy>
{
    private OrderedBy(string value) : base(value)
    {
    }

    public static readonly OrderedBy LastModifiedDate = new("LAST_MODIFIED_DATE");

    public TResult Match<TResult>(Func<TResult> onLastModifiedDate, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == LastModifiedDate => onLastModifiedDate(),
            _ => otherwise(Value)
        };

    public void Match(Action onLastModifiedDate, Action<string> otherwise)
    {
        if (this == LastModifiedDate) onLastModifiedDate();
        else otherwise(Value);
    }
}
