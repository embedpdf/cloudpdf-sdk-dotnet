using CloudPDF.Core;
using global::System.Text.Json;
using global::System.Text.Json.Serialization;

namespace CloudPDF;

[JsonConverter(typeof(ChangeItemFormsRepeatAs.ChangeItemFormsRepeatAsSerializer))]
[Serializable]
public readonly record struct ChangeItemFormsRepeatAs : IStringEnum
{
    public static readonly ChangeItemFormsRepeatAs Boxes = new(Values.Boxes);

    public static readonly ChangeItemFormsRepeatAs Fields = new(Values.Fields);

    public ChangeItemFormsRepeatAs(string value)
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
    public static ChangeItemFormsRepeatAs FromCustom(string value)
    {
        return new ChangeItemFormsRepeatAs(value);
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

    public static bool operator ==(ChangeItemFormsRepeatAs value1, string value2) =>
        value1.Value.Equals(value2);

    public static bool operator !=(ChangeItemFormsRepeatAs value1, string value2) =>
        !value1.Value.Equals(value2);

    public static explicit operator string(ChangeItemFormsRepeatAs value) => value.Value;

    public static explicit operator ChangeItemFormsRepeatAs(string value) => new(value);

    internal class ChangeItemFormsRepeatAsSerializer : JsonConverter<ChangeItemFormsRepeatAs>
    {
        public override ChangeItemFormsRepeatAs Read(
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
            return new ChangeItemFormsRepeatAs(stringValue);
        }

        public override void Write(
            Utf8JsonWriter writer,
            ChangeItemFormsRepeatAs value,
            JsonSerializerOptions options
        )
        {
            writer.WriteStringValue(value.Value);
        }

        public override ChangeItemFormsRepeatAs ReadAsPropertyName(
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
            return new ChangeItemFormsRepeatAs(stringValue);
        }

        public override void WriteAsPropertyName(
            Utf8JsonWriter writer,
            ChangeItemFormsRepeatAs value,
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
