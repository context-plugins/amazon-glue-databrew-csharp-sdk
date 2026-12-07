namespace AmazonGlueDatabrew.Requests.Schedules;

/// <summary>
/// The inputs of the DescribeSchedule operation.
/// </summary>
public sealed record DescribeScheduleRequest
{
    /// <summary>
    /// The name of the schedule to be described.
    /// </summary>
    public required string Name { get; init; }
}
