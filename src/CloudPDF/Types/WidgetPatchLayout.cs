using CloudPDF.Core;
using global::System.Text.Json;
using global::System.Text.Json.Serialization;

namespace CloudPDF;

[JsonConverter(typeof(WidgetPatchLayout.WidgetPatchLayoutSerializer))]
[Serializable]
public readonly record struct WidgetPatchLayout : IStringEnum
{
    public static readonly WidgetPatchLayout Caption = new(Values.Caption);

    public static readonly WidgetPatchLayout Image = new(Values.Image);

    public static readonly WidgetPatchLayout CaptionBelow = new(Values.CaptionBelow);

    public static readonly WidgetPatchLayout CaptionAbove = new(Values.CaptionAbove);

    public static readonly WidgetPatchLayout CaptionRight = new(Values.CaptionRight);

    public static readonly WidgetPatchLayout CaptionLeft = new(Values.CaptionLeft);

    public static readonly WidgetPatchLayout CaptionOver = new(Values.CaptionOver);

    public WidgetPatchLayout(string value)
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
    public static WidgetPatchLayout FromCustom(string value)
    {
        return new WidgetPatchLayout(value);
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

    public static bool operator ==(WidgetPatchLayout value1, string value2) =>
        value1.Value.Equals(value2);

    public static bool operator !=(WidgetPatchLayout value1, string value2) =>
        !value1.Value.Equals(value2);

    public static explicit operator string(WidgetPatchLayout value) => value.Value;

    public static explicit operator WidgetPatchLayout(string value) => new(value);

    internal class WidgetPatchLayoutSerializer : JsonConverter<WidgetPatchLayout>
    {
        public override WidgetPatchLayout Read(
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
            return new WidgetPatchLayout(stringValue);
        }

        public override void Write(
            Utf8JsonWriter writer,
            WidgetPatchLayout value,
            JsonSerializerOptions options
        )
        {
            writer.WriteStringValue(value.Value);
        }

        public override WidgetPatchLayout ReadAsPropertyName(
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
            return new WidgetPatchLayout(stringValue);
        }

        public override void WriteAsPropertyName(
            Utf8JsonWriter writer,
            WidgetPatchLayout value,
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
        public const string Caption = "caption";

        public const string Image = "image";

        public const string CaptionBelow = "caption-below";

        public const string CaptionAbove = "caption-above";

        public const string CaptionRight = "caption-right";

        public const string CaptionLeft = "caption-left";

        public const string CaptionOver = "caption-over";
    }
}
