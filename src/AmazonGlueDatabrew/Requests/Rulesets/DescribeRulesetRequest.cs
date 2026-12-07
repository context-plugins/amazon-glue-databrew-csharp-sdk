namespace AmazonGlueDatabrew.Requests.Rulesets;

/// <summary>
/// The inputs of the DescribeRuleset operation.
/// </summary>
public sealed record DescribeRulesetRequest
{
    /// <summary>
    /// The name of the ruleset to be described.
    /// </summary>
    public required string Name { get; init; }
}
