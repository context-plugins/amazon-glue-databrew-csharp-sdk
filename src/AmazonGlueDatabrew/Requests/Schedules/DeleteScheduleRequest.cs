namespace AmazonGlueDatabrew.Requests.Schedules;

/// <summary>
/// The inputs of the DeleteSchedule operation.
/// </summary>
public sealed record DeleteScheduleRequest
{
    /// <summary>
    /// The name of the schedule to be deleted.
    /// </summary>
    public required string Name { get; init; }
}
