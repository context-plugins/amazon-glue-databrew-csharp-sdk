using AmazonGlueDatabrew.Models;

namespace AmazonGlueDatabrew.Requests.Schedules;

/// <summary>
/// The inputs of the CreateSchedule operation.
/// </summary>
public sealed record CreateScheduleRequest
{
    public SchedulesRequest? Body { get; init; }
}
