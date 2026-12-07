using System;
using System.Text.Json.Serialization;
using AmazonGlueDatabrew.Core.Enum;

namespace AmazonGlueDatabrew.Models.Enums;

/// <summary>
/// The output mode to write into the database. Currently supported option: NEW_TABLE.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<DatabaseOutputMode>))]
public sealed class DatabaseOutputMode : OpenStringEnum<DatabaseOutputMode>
{
    private DatabaseOutputMode(string value) : base(value)
    {
    }

    public static readonly DatabaseOutputMode NewTable = new("NEW_TABLE");

    public TResult Match<TResult>(Func<TResult> onNewTable, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == NewTable => onNewTable(),
            _ => otherwise(Value)
        };

    public void Match(Action onNewTable, Action<string> otherwise)
    {
        if (this == NewTable) onNewTable();
        else otherwise(Value);
    }
}
