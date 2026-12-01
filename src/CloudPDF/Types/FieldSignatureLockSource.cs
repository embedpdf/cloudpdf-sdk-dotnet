using CloudPDF.Core;
using global::System.Text.Json;
using global::System.Text.Json.Serialization;

namespace CloudPDF;

[JsonConverter(typeof(FieldSignatureLockSource.FieldSignatureLockSourceSerializer))]
[Serializable]
public readonly record struct FieldSignatureLockSource : IStringEnum
{
    public static readonly FieldSignatureLockSource Fieldmdp = new(Values.Fieldmdp);

    public static readonly FieldSignatureLockSource Lock = new(Values.Lock);

    public FieldSignatureLockSource(string value)
    {
        Value = value;
    }

    /// <summary>
    /// The string value of the enum.
    /// </summary>
    public string Value { get; }

    /// <summary>
    /// Create a string enum with the given value.
    /// </summary>
    public static FieldSignatureLockSource FromCustom(string value)
    {
        return new FieldSignatureLockSource(value);
    }

    public bool Equals(string? other)
    {
        return Value.Equals(other);
    }

    /// <summary>
    /// Returns the string value of the enum.
    /// </summary>
    public override string ToString()
    {
        return Value;
    }

    public static bool operator ==(FieldSignatureLockSource value1, string value2) =>
        value1.Value.Equals(value2);

    public static bool operator !=(FieldSignatureLockSource value1, string value2) =>
        !value1.Value.Equals(value2);

    public static explicit operator string(FieldSignatureLockSource value) => value.Value;

    public static explicit operator FieldSignatureLockSource(string value) => new(value);

    internal class FieldSignatureLockSourceSerializer : JsonConverter<FieldSignatureLockSource>
    {
        public override FieldSignatureLockSource Read(
            ref Utf8JsonReader reader,
            Type typeToConvert,
            JsonSerializerOptions options
        )
        {
            var stringValue =
                reader.GetString()
                ?? throw new global::System.Exception(
                    "The JSON value could not be read as a string."
                );
            return new FieldSignatureLockSource(stringValue);
        }

        public override void Write(
            Utf8JsonWriter writer,
            FieldSignatureLockSource value,
            JsonSerializerOptions options
        )
        {
            writer.WriteStringValue(value.Value);
        }

        public override FieldSignatureLockSource ReadAsPropertyName(
            ref Utf8JsonReader reader,
            Type typeToConvert,
            JsonSerializerOptions options
        )
        {
            var stringValue =
                reader.GetString()
                ?? throw new global::System.Exception(
                    "The JSON property name could not be read as a string."
                );
            return new FieldSignatureLockSource(stringValue);
        }

        public override void WriteAsPropertyName(
            Utf8JsonWriter writer,
            FieldSignatureLockSource value,
            JsonSerializerOptions options
        )
        {
            writer.WritePropertyName(value.Value);
        }
    }

    /// <summary>
    /// Constant strings for enum values
    /// </summary>
    [Serializable]
    public static class Values
    {
        public const string Fieldmdp = "fieldmdp";

        public const string Lock = "lock";
    }
}
