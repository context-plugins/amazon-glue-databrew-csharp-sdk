using AmazonGlueDatabrew.Models;

namespace AmazonGlueDatabrew.Requests.Schedules;

/// <summary>
/// The inputs of the UpdateSchedule operation.
/// </summary>
public sealed record UpdateScheduleRequest
{
    /// <summary>
    /// The name of the schedule to update.
    /// </summary>
    public required string Name { get; init; }

    public SchedulesRequestUpdateSchedule? Body { get; init; }
}
