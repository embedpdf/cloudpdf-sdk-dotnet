using CloudPDF.Core;
using global::System.Text.Json;
using global::System.Text.Json.Serialization;

namespace CloudPDF;

[JsonConverter(typeof(WidgetPlacementLayout.WidgetPlacementLayoutSerializer))]
[Serializable]
public readonly record struct WidgetPlacementLayout : IStringEnum
{
    public static readonly WidgetPlacementLayout Caption = new(Values.Caption);

    public static readonly WidgetPlacementLayout Image = new(Values.Image);

    public static readonly WidgetPlacementLayout CaptionBelow = new(Values.CaptionBelow);

    public static readonly WidgetPlacementLayout CaptionAbove = new(Values.CaptionAbove);

    public static readonly WidgetPlacementLayout CaptionRight = new(Values.CaptionRight);

    public static readonly WidgetPlacementLayout CaptionLeft = new(Values.CaptionLeft);

    public static readonly WidgetPlacementLayout CaptionOver = new(Values.CaptionOver);

    public WidgetPlacementLayout(string value)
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
    public static WidgetPlacementLayout FromCustom(string value)
    {
        return new WidgetPlacementLayout(value);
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

    public static bool operator ==(WidgetPlacementLayout value1, string value2) =>
        value1.Value.Equals(value2);

    public static bool operator !=(WidgetPlacementLayout value1, string value2) =>
        !value1.Value.Equals(value2);

    public static explicit operator string(WidgetPlacementLayout value) => value.Value;

    public static explicit operator WidgetPlacementLayout(string value) => new(value);

    internal class WidgetPlacementLayoutSerializer : JsonConverter<WidgetPlacementLayout>
    {
        public override WidgetPlacementLayout Read(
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
            return new WidgetPlacementLayout(stringValue);
        }

        public override void Write(
            Utf8JsonWriter writer,
            WidgetPlacementLayout value,
            JsonSerializerOptions options
        )
        {
            writer.WriteStringValue(value.Value);
        }

        public override WidgetPlacementLayout ReadAsPropertyName(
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
            return new WidgetPlacementLayout(stringValue);
        }

        public override void WriteAsPropertyName(
            Utf8JsonWriter writer,
            WidgetPlacementLayout value,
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
