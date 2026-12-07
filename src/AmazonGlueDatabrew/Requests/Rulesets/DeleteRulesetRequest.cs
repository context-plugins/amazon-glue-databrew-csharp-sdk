namespace AmazonGlueDatabrew.Requests.Rulesets;

/// <summary>
/// The inputs of the DeleteRuleset operation.
/// </summary>
public sealed record DeleteRulesetRequest
{
    /// <summary>
    /// The name of the ruleset to be deleted.
    /// </summary>
    public required string Name { get; init; }
}
