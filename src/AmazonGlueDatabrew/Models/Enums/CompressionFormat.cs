using System;
using System.Text.Json.Serialization;
using AmazonGlueDatabrew.Core.Enum;

namespace AmazonGlueDatabrew.Models.Enums;

/// <summary>
/// The compression algorithm used to compress the output text of the job.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<CompressionFormat>))]
public sealed class CompressionFormat : OpenStringEnum<CompressionFormat>
{
    private CompressionFormat(string value) : base(value)
    {
    }

    public static readonly CompressionFormat Gzip = new("GZIP");

    public static readonly CompressionFormat Lz4 = new("LZ4");

    public static readonly CompressionFormat Snappy = new("SNAPPY");

    public static readonly CompressionFormat Bzip2 = new("BZIP2");

    public static readonly CompressionFormat Deflate = new("DEFLATE");

    public static readonly CompressionFormat Lzo = new("LZO");

    public static readonly CompressionFormat Brotli = new("BROTLI");

    public static readonly CompressionFormat Zstd = new("ZSTD");

    public static readonly CompressionFormat Zlib = new("ZLIB");

    public TResult Match<TResult>(Func<TResult> onGzip,
        Func<TResult> onLz4,
        Func<TResult> onSnappy,
        Func<TResult> onBzip2,
        Func<TResult> onDeflate,
        Func<TResult> onLzo,
        Func<TResult> onBrotli,
        Func<TResult> onZstd,
        Func<TResult> onZlib,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Gzip => onGzip(),
            _ when this == Lz4 => onLz4(),
            _ when this == Snappy => onSnappy(),
            _ when this == Bzip2 => onBzip2(),
            _ when this == Deflate => onDeflate(),
            _ when this == Lzo => onLzo(),
            _ when this == Brotli => onBrotli(),
            _ when this == Zstd => onZstd(),
            _ when this == Zlib => onZlib(),
            _ => otherwise(Value)
        };

    public void Match(Action onGzip,
        Action onLz4,
        Action onSnappy,
        Action onBzip2,
        Action onDeflate,
        Action onLzo,
        Action onBrotli,
        Action onZstd,
        Action onZlib,
        Action<string> otherwise)
    {
        if (this == Gzip) onGzip();
        else if (this == Lz4) onLz4();
        else if (this == Snappy) onSnappy();
        else if (this == Bzip2) onBzip2();
        else if (this == Deflate) onDeflate();
        else if (this == Lzo) onLzo();
        else if (this == Brotli) onBrotli();
        else if (this == Zstd) onZstd();
        else if (this == Zlib) onZlib();
        else otherwise(Value);
    }
}
