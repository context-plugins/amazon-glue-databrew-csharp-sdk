using AmazonGlueDatabrew.Models;

namespace AmazonGlueDatabrew.Requests.Rulesets;

/// <summary>
/// The inputs of the CreateRuleset operation.
/// </summary>
public sealed record CreateRulesetRequest
{
    public RulesetsRequest? Body { get; init; }
}
