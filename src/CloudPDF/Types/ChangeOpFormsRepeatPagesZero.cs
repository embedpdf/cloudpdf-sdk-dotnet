using CloudPDF.Core;
using global::System.Text.Json;
using global::System.Text.Json.Serialization;

namespace CloudPDF;

[JsonConverter(typeof(ChangeOpFormsRepeatPagesZero.ChangeOpFormsRepeatPagesZeroSerializer))]
[Serializable]
public readonly record struct ChangeOpFormsRepeatPagesZero : IStringEnum
{
    public static readonly ChangeOpFormsRepeatPagesZero All = new(Values.All);

    public ChangeOpFormsRepeatPagesZero(string value)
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
    public static ChangeOpFormsRepeatPagesZero FromCustom(string value)
    {
        return new ChangeOpFormsRepeatPagesZero(value);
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

    public static bool operator ==(ChangeOpFormsRepeatPagesZero value1, string value2) =>
        value1.Value.Equals(value2);

    public static bool operator !=(ChangeOpFormsRepeatPagesZero value1, string value2) =>
        !value1.Value.Equals(value2);

    public static explicit operator string(ChangeOpFormsRepeatPagesZero value) => value.Value;

    public static explicit operator ChangeOpFormsRepeatPagesZero(string value) => new(value);

    internal class ChangeOpFormsRepeatPagesZeroSerializer
        : JsonConverter<ChangeOpFormsRepeatPagesZero>
    {
        public override ChangeOpFormsRepeatPagesZero Read(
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
            return new ChangeOpFormsRepeatPagesZero(stringValue);
        }

        public override void Write(
            Utf8JsonWriter writer,
            ChangeOpFormsRepeatPagesZero value,
            JsonSerializerOptions options
        )
        {
            writer.WriteStringValue(value.Value);
        }

        public override ChangeOpFormsRepeatPagesZero ReadAsPropertyName(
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
            return new ChangeOpFormsRepeatPagesZero(stringValue);
        }

        public override void WriteAsPropertyName(
            Utf8JsonWriter writer,
            ChangeOpFormsRepeatPagesZero value,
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
        public const string All = "all";
    }
}
