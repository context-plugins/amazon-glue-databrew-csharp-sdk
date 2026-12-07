using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonGlueDatabrew.Core.Extensions;
using AmazonGlueDatabrew.Core.Models;

namespace AmazonGlueDatabrew.Models;

public record SchedulesRequestUpdateSchedule
{
    /// <summary>
    /// The name or names of one or more jobs to be run for this schedule.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("JobNames")]
    public IReadOnlyList<string>? JobNames { get; init; }

    /// <summary>
    /// The date or dates and time or times when the jobs are to be run. For more information, see Cron expressions in the Glue DataBrew Developer Guide.
    /// </summary>
    [JsonPropertyName("CronExpression")]
    public required string CronExpression
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(SchedulesRequestUpdateSchedule? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return JobNames.ValueEquals(other.JobNames)
            && CronExpression.ValueEquals(other.CronExpression)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(JobNames);
        hash.AddValue(CronExpression);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
