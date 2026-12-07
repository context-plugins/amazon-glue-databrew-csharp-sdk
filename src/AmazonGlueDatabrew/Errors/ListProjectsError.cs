using System;
using System.Diagnostics.CodeAnalysis;
using System.Threading.Tasks;
using AmazonGlueDatabrew.Core.ErrorResponse;
using AmazonGlueDatabrew.Core.Models;
using AmazonGlueDatabrew.Models;

namespace AmazonGlueDatabrew.Errors;

public sealed class ListProjectsError : ApiError
{
    private readonly Optional<ValidationExceptionModel> _validationExceptionModelValue;

    private ListProjectsError(Optional<ValidationExceptionModel> validationExceptionModelValue,
        Optional<RawError> fallback) : base(fallback)
    {
        _validationExceptionModelValue = validationExceptionModelValue;
    }

    private static ListProjectsError AsValidationExceptionModel(ValidationExceptionModel value) =>
        new(Optional<ValidationExceptionModel>.Some(value), default);

    private static ListProjectsError AsFallback(RawError value) => new(default, Optional<RawError>.Some(value));

    public bool TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value) =>
        _validationExceptionModelValue.TryGetValue(out value);

    public TResult Match<TResult>(Func<ValidationExceptionModel, TResult> onValidationExceptionModel,
        Func<RawError, TResult> otherwise) =>
        this switch
        {
            _ when TryGetValidationExceptionModel(out var validationExceptionModelValue) => onValidationExceptionModel(
                validationExceptionModelValue),
            _ when TryGetRawError(out var fallback) => otherwise(fallback),
            _ => throw new InvalidOperationException($"{nameof(ListProjectsError)} holds no value.")
        };

    public void Match(Action<ValidationExceptionModel> onValidationExceptionModel, Action<RawError> otherwise)
    {
        if (TryGetValidationExceptionModel(out var validationExceptionModelValue)) onValidationExceptionModel(
            validationExceptionModelValue);
        else if (TryGetRawError(out var fallback)) otherwise(fallback);
        else throw new InvalidOperationException($"{nameof(ListProjectsError)} holds no value.");
    }

    private static Task<ListProjectsError> Create(FailedResponse response) =>
        response.StatusCode switch
        {
            400 => response.Json<ValidationExceptionModel>().As(AsValidationExceptionModel),
            _ => response.RawBody().As(AsFallback)
        };

    internal static ApiErrorResponse<ListProjectsError> Response { get; } = new(Create);
}
