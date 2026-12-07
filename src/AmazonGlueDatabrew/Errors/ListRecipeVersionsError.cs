using System;
using System.Diagnostics.CodeAnalysis;
using System.Threading.Tasks;
using AmazonGlueDatabrew.Core.ErrorResponse;
using AmazonGlueDatabrew.Core.Models;
using AmazonGlueDatabrew.Models;

namespace AmazonGlueDatabrew.Errors;

public sealed class ListRecipeVersionsError : ApiError
{
    private readonly Optional<ValidationExceptionModel> _validationExceptionModelValue;

    private ListRecipeVersionsError(Optional<ValidationExceptionModel> validationExceptionModelValue,
        Optional<RawError> fallback) : base(fallback)
    {
        _validationExceptionModelValue = validationExceptionModelValue;
    }

    private static ListRecipeVersionsError AsValidationExceptionModel(ValidationExceptionModel value) =>
        new(Optional<ValidationExceptionModel>.Some(value), default);

    private static ListRecipeVersionsError AsFallback(RawError value) => new(default, Optional<RawError>.Some(value));

    public bool TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value) =>
        _validationExceptionModelValue.TryGetValue(out value);

    public TResult Match<TResult>(Func<ValidationExceptionModel, TResult> onValidationExceptionModel,
        Func<RawError, TResult> otherwise) =>
        this switch
        {
            _ when TryGetValidationExceptionModel(out var validationExceptionModelValue) => onValidationExceptionModel(
                validationExceptionModelValue),
            _ when TryGetRawError(out var fallback) => otherwise(fallback),
            _ => throw new InvalidOperationException($"{nameof(ListRecipeVersionsError)} holds no value.")
        };

    public void Match(Action<ValidationExceptionModel> onValidationExceptionModel, Action<RawError> otherwise)
    {
        if (TryGetValidationExceptionModel(out var validationExceptionModelValue)) onValidationExceptionModel(
            validationExceptionModelValue);
        else if (TryGetRawError(out var fallback)) otherwise(fallback);
        else throw new InvalidOperationException($"{nameof(ListRecipeVersionsError)} holds no value.");
    }

    private static Task<ListRecipeVersionsError> Create(FailedResponse response) =>
        response.StatusCode switch
        {
            400 => response.Json<ValidationExceptionModel>().As(AsValidationExceptionModel),
            _ => response.RawBody().As(AsFallback)
        };

    internal static ApiErrorResponse<ListRecipeVersionsError> Response { get; } = new(Create);
}
