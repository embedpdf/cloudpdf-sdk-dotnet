using CloudPDF.Core;
using global::System.Text.Json;
using global::System.Text.Json.Serialization;

namespace CloudPDF;

[JsonConverter(
    typeof(ChangeItemFormsRepeatDroppedItemReason.ChangeItemFormsRepeatDroppedItemReasonSerializer)
)]
[Serializable]
public readonly record struct ChangeItemFormsRepeatDroppedItemReason : IStringEnum
{
    public static readonly ChangeItemFormsRepeatDroppedItemReason NameConflict = new(
        Values.NameConflict
    );

    public static readonly ChangeItemFormsRepeatDroppedItemReason NoField = new(Values.NoField);

    public static readonly ChangeItemFormsRepeatDroppedItemReason UnsupportedKind = new(
        Values.UnsupportedKind
    );

    public static readonly ChangeItemFormsRepeatDroppedItemReason ScriptNotAllowed = new(
        Values.ScriptNotAllowed
    );

    public static readonly ChangeItemFormsRepeatDroppedItemReason UnsupportedAction = new(
        Values.UnsupportedAction
    );

    public ChangeItemFormsRepeatDroppedItemReason(string value)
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
    public static ChangeItemFormsRepeatDroppedItemReason FromCustom(string value)
    {
        return new ChangeItemFormsRepeatDroppedItemReason(value);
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

    public static bool operator ==(ChangeItemFormsRepeatDroppedItemReason value1, string value2) =>
        value1.Value.Equals(value2);

    public static bool operator !=(ChangeItemFormsRepeatDroppedItemReason value1, string value2) =>
        !value1.Value.Equals(value2);

    public static explicit operator string(ChangeItemFormsRepeatDroppedItemReason value) =>
        value.Value;

    public static explicit operator ChangeItemFormsRepeatDroppedItemReason(string value) =>
        new(value);

    internal class ChangeItemFormsRepeatDroppedItemReasonSerializer
        : JsonConverter<ChangeItemFormsRepeatDroppedItemReason>
    {
        public override ChangeItemFormsRepeatDroppedItemReason Read(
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
            return new ChangeItemFormsRepeatDroppedItemReason(stringValue);
        }

        public override void Write(
            Utf8JsonWriter writer,
            ChangeItemFormsRepeatDroppedItemReason value,
            JsonSerializerOptions options
        )
        {
            writer.WriteStringValue(value.Value);
        }

        public override ChangeItemFormsRepeatDroppedItemReason ReadAsPropertyName(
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
            return new ChangeItemFormsRepeatDroppedItemReason(stringValue);
        }

        public override void WriteAsPropertyName(
            Utf8JsonWriter writer,
            ChangeItemFormsRepeatDroppedItemReason value,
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
        public const string NameConflict = "name-conflict";

        public const string NoField = "no-field";

        public const string UnsupportedKind = "unsupported-kind";

        public const string ScriptNotAllowed = "script-not-allowed";

        public const string UnsupportedAction = "unsupported-action";
    }
}
