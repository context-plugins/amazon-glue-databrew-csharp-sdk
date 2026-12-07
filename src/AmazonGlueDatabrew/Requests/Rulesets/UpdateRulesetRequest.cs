using AmazonGlueDatabrew.Models;

namespace AmazonGlueDatabrew.Requests.Rulesets;

/// <summary>
/// The inputs of the UpdateRuleset operation.
/// </summary>
public sealed record UpdateRulesetRequest
{
    /// <summary>
    /// The name of the ruleset to be updated.
    /// </summary>
    public required string Name { get; init; }

    public RulesetsRequestUpdateRuleset? Body { get; init; }
}
