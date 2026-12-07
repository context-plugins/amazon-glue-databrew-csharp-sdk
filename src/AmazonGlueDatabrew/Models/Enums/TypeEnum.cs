using System;
using System.Text.Json.Serialization;
using AmazonGlueDatabrew.Core.Enum;

namespace AmazonGlueDatabrew.Models.Enums;

/// <summary>
/// The type of the dataset parameter, can be one of a 'String', 'Number' or 'Datetime'.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<TypeEnum>))]
public sealed class TypeEnum : OpenStringEnum<TypeEnum>
{
    private TypeEnum(string value) : base(value)
    {
    }

    public static readonly TypeEnum Datetime = new("Datetime");

    public static readonly TypeEnum Number = new("Number");

    public static readonly TypeEnum String = new("String");

    public TResult Match<TResult>(Func<TResult> onDatetime,
        Func<TResult> onNumber,
        Func<TResult> onString,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Datetime => onDatetime(),
            _ when this == Number => onNumber(),
            _ when this == String => onString(),
            _ => otherwise(Value)
        };

    public void Match(Action onDatetime, Action onNumber, Action onString, Action<string> otherwise)
    {
        if (this == Datetime) onDatetime();
        else if (this == Number) onNumber();
        else if (this == String) onString();
        else otherwise(Value);
    }
}
