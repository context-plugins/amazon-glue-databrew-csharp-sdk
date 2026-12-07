using System;
using System.Text.Json.Serialization;
using AmazonGlueDatabrew.Core.Enum;

namespace AmazonGlueDatabrew.Models.Enums;

/// <summary>
/// The encryption mode for the job, which can be one of the following: SSE-KMS - SSE-KMS - Server-side encryption with KMS-managed keys. SSE-S3 - Server-side encryption with keys managed by Amazon S3.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<EncryptionModeAwsGlueDataBrewProfileJobsApi>))]
public sealed class EncryptionModeAwsGlueDataBrewProfileJobsApi : OpenStringEnum<EncryptionModeAwsGlueDataBrewProfileJobsApi>
{
    private EncryptionModeAwsGlueDataBrewProfileJobsApi(string value) : base(value)
    {
    }

    public static readonly EncryptionModeAwsGlueDataBrewProfileJobsApi SseKms = new("SSE-KMS");

    public static readonly EncryptionModeAwsGlueDataBrewProfileJobsApi SseS3 = new("SSE-S3");

    public TResult Match<TResult>(Func<TResult> onSseKms, Func<TResult> onSseS3, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == SseKms => onSseKms(),
            _ when this == SseS3 => onSseS3(),
            _ => otherwise(Value)
        };

    public void Match(Action onSseKms, Action onSseS3, Action<string> otherwise)
    {
        if (this == SseKms) onSseKms();
        else if (this == SseS3) onSseS3();
        else otherwise(Value);
    }
}
