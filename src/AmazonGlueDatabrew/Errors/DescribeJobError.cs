using System;
using System.Diagnostics.CodeAnalysis;
using System.Threading.Tasks;
using AmazonGlueDatabrew.Core.ErrorResponse;
using AmazonGlueDatabrew.Core.Models;
using AmazonGlueDatabrew.Models;

namespace AmazonGlueDatabrew.Errors;

public sealed class DescribeJobError : ApiError
{
    private readonly Optional<ResourceNotFoundException> _resourceNotFoundExceptionValue;

    private readonly Optional<ValidationExceptionModel> _validationExceptionModelValue;

    private DescribeJobError(Optional<ResourceNotFoundException> resourceNotFoundExceptionValue,
        Optional<ValidationExceptionModel> validationExceptionModelValue,
        Optional<RawError> fallback) : base(fallback)
    {
        _resourceNotFoundExceptionValue = resourceNotFoundExceptionValue;
        _validationExceptionModelValue = validationExceptionModelValue;
    }

    private static DescribeJobError AsResourceNotFoundException(ResourceNotFoundException value) =>
        new(Optional<ResourceNotFoundException>.Some(value), default, default);

    private static DescribeJobError AsValidationExceptionModel(ValidationExceptionModel value) =>
        new(default, Optional<ValidationExceptionModel>.Some(value), default);

    private static DescribeJobError AsFallback(RawError value) => new(default, default, Optional<RawError>.Some(value));

    public bool TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value) =>
        _resourceNotFoundExceptionValue.TryGetValue(out value);

    public bool TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value) =>
        _validationExceptionModelValue.TryGetValue(out value);

    public TResult Match<TResult>(Func<ResourceNotFoundException, TResult> onResourceNotFoundException,
        Func<ValidationExceptionModel, TResult> onValidationExceptionModel,
        Func<RawError, TResult> otherwise) =>
        this switch
        {
            _ when TryGetResourceNotFoundException(
                out var resourceNotFoundExceptionValue) => onResourceNotFoundException(resourceNotFoundExceptionValue),
            _ when TryGetValidationExceptionModel(out var validationExceptionModelValue) => onValidationExceptionModel(
                validationExceptionModelValue),
            _ when TryGetRawError(out var fallback) => otherwise(fallback),
            _ => throw new InvalidOperationException($"{nameof(DescribeJobError)} holds no value.")
        };

    public void Match(Action<ResourceNotFoundException> onResourceNotFoundException,
        Action<ValidationExceptionModel> onValidationExceptionModel,
        Action<RawError> otherwise)
    {
        if (TryGetResourceNotFoundException(out var resourceNotFoundExceptionValue)) onResourceNotFoundException(
            resourceNotFoundExceptionValue);
        else if (TryGetValidationExceptionModel(out var validationExceptionModelValue)) onValidationExceptionModel(
            validationExceptionModelValue);
        else if (TryGetRawError(out var fallback)) otherwise(fallback);
        else throw new InvalidOperationException($"{nameof(DescribeJobError)} holds no value.");
    }

    private static Task<DescribeJobError> Create(FailedResponse response) =>
        response.StatusCode switch
        {
            400 => response.Json<ValidationExceptionModel>().As(AsValidationExceptionModel),
            404 => response.Json<ResourceNotFoundException>().As(AsResourceNotFoundException),
            _ => response.RawBody().As(AsFallback)
        };

    internal static ApiErrorResponse<DescribeJobError> Response { get; } = new(Create);
}
