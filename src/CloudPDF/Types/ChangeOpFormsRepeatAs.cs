using CloudPDF.Core;
using global::System.Text.Json;
using global::System.Text.Json.Serialization;

namespace CloudPDF;

[JsonConverter(typeof(ChangeOpFormsRepeatAs.ChangeOpFormsRepeatAsSerializer))]
[Serializable]
public readonly record struct ChangeOpFormsRepeatAs : IStringEnum
{
    public static readonly ChangeOpFormsRepeatAs Boxes = new(Values.Boxes);

    public static readonly ChangeOpFormsRepeatAs Fields = new(Values.Fields);

    public ChangeOpFormsRepeatAs(string value)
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
    public static ChangeOpFormsRepeatAs FromCustom(string value)
    {
        return new ChangeOpFormsRepeatAs(value);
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

    public static bool operator ==(ChangeOpFormsRepeatAs value1, string value2) =>
        value1.Value.Equals(value2);

    public static bool operator !=(ChangeOpFormsRepeatAs value1, string value2) =>
        !value1.Value.Equals(value2);

    public static explicit operator string(ChangeOpFormsRepeatAs value) => value.Value;

    public static explicit operator ChangeOpFormsRepeatAs(string value) => new(value);

    internal class ChangeOpFormsRepeatAsSerializer : JsonConverter<ChangeOpFormsRepeatAs>
    {
        public override ChangeOpFormsRepeatAs Read(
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
            return new ChangeOpFormsRepeatAs(stringValue);
        }

        public override void Write(
            Utf8JsonWriter writer,
            ChangeOpFormsRepeatAs value,
            JsonSerializerOptions options
        )
        {
            writer.WriteStringValue(value.Value);
        }

        public override ChangeOpFormsRepeatAs ReadAsPropertyName(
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
            return new ChangeOpFormsRepeatAs(stringValue);
        }

        public override void WriteAsPropertyName(
            Utf8JsonWriter writer,
            ChangeOpFormsRepeatAs value,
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
        public const string Boxes = "boxes";

        public const string Fields = "fields";
    }
}
