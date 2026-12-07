using System;
using System.Diagnostics.CodeAnalysis;
using System.Threading.Tasks;
using AmazonGlueDatabrew.Core.ErrorResponse;
using AmazonGlueDatabrew.Core.Models;
using AmazonGlueDatabrew.Models;

namespace AmazonGlueDatabrew.Errors;

public sealed class BatchDeleteRecipeVersionError : ApiError
{
    private readonly Optional<ConflictException> _conflictExceptionValue;

    private readonly Optional<ResourceNotFoundException> _resourceNotFoundExceptionValue;

    private readonly Optional<ValidationExceptionModel> _validationExceptionModelValue;

    private BatchDeleteRecipeVersionError(Optional<ConflictException> conflictExceptionValue,
        Optional<ResourceNotFoundException> resourceNotFoundExceptionValue,
        Optional<ValidationExceptionModel> validationExceptionModelValue,
        Optional<RawError> fallback) : base(fallback)
    {
        _conflictExceptionValue = conflictExceptionValue;
        _resourceNotFoundExceptionValue = resourceNotFoundExceptionValue;
        _validationExceptionModelValue = validationExceptionModelValue;
    }

    private static BatchDeleteRecipeVersionError AsConflictException(ConflictException value) =>
        new(Optional<ConflictException>.Some(value), default, default, default);

    private static BatchDeleteRecipeVersionError AsResourceNotFoundException(ResourceNotFoundException value) =>
        new(default, Optional<ResourceNotFoundException>.Some(value), default, default);

    private static BatchDeleteRecipeVersionError AsValidationExceptionModel(ValidationExceptionModel value) =>
        new(default, default, Optional<ValidationExceptionModel>.Some(value), default);

    private static BatchDeleteRecipeVersionError AsFallback(RawError value) =>
        new(default, default, default, Optional<RawError>.Some(value));

    public bool TryGetConflictException([NotNullWhen(true)] out ConflictException? value) =>
        _conflictExceptionValue.TryGetValue(out value);

    public bool TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value) =>
        _resourceNotFoundExceptionValue.TryGetValue(out value);

    public bool TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value) =>
        _validationExceptionModelValue.TryGetValue(out value);

    public TResult Match<TResult>(Func<ConflictException, TResult> onConflictException,
        Func<ResourceNotFoundException, TResult> onResourceNotFoundException,
        Func<ValidationExceptionModel, TResult> onValidationExceptionModel,
        Func<RawError, TResult> otherwise) =>
        this switch
        {
            _ when TryGetConflictException(out var conflictExceptionValue) => onConflictException(
                conflictExceptionValue),
            _ when TryGetResourceNotFoundException(
                out var resourceNotFoundExceptionValue) => onResourceNotFoundException(resourceNotFoundExceptionValue),
            _ when TryGetValidationExceptionModel(out var validationExceptionModelValue) => onValidationExceptionModel(
                validationExceptionModelValue),
            _ when TryGetRawError(out var fallback) => otherwise(fallback),
            _ => throw new InvalidOperationException($"{nameof(BatchDeleteRecipeVersionError)} holds no value.")
        };

    public void Match(Action<ConflictException> onConflictException,
        Action<ResourceNotFoundException> onResourceNotFoundException,
        Action<ValidationExceptionModel> onValidationExceptionModel,
        Action<RawError> otherwise)
    {
        if (TryGetConflictException(out var conflictExceptionValue)) onConflictException(conflictExceptionValue);
        else if (TryGetResourceNotFoundException(out var resourceNotFoundExceptionValue)) onResourceNotFoundException(
            resourceNotFoundExceptionValue);
        else if (TryGetValidationExceptionModel(out var validationExceptionModelValue)) onValidationExceptionModel(
            validationExceptionModelValue);
        else if (TryGetRawError(out var fallback)) otherwise(fallback);
        else throw new InvalidOperationException($"{nameof(BatchDeleteRecipeVersionError)} holds no value.");
    }

    private static Task<BatchDeleteRecipeVersionError> Create(FailedResponse response) =>
        response.StatusCode switch
        {
            400 => response.Json<ValidationExceptionModel>().As(AsValidationExceptionModel),
            404 => response.Json<ResourceNotFoundException>().As(AsResourceNotFoundException),
            409 => response.Json<ConflictException>().As(AsConflictException),
            _ => response.RawBody().As(AsFallback)
        };

    internal static ApiErrorResponse<BatchDeleteRecipeVersionError> Response { get; } = new(Create);
}
