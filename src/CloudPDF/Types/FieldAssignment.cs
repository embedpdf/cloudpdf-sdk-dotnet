// ReSharper disable NullableWarningSuppressionIsUsed
// ReSharper disable InconsistentNaming

using CloudPDF.Core;
using global::System.Text.Json;
using global::System.Text.Json.Nodes;
using global::System.Text.Json.Serialization;

namespace CloudPDF;

[JsonConverter(typeof(FieldAssignment.JsonConverter))]
[Serializable]
public record FieldAssignment
{
    internal FieldAssignment(string type, object? value)
    {
        Kind = type;
        Value = value;
    }

    /// <summary>
    /// Create an instance of FieldAssignment with <see cref="FieldAssignment.Group"/>.
    /// </summary>
    public FieldAssignment(FieldAssignment.Group value)
    {
        Kind = "group";
        Value = value.Value;
    }

    /// <summary>
    /// Create an instance of FieldAssignment with <see cref="FieldAssignment.Anyone"/>.
    /// </summary>
    public FieldAssignment(FieldAssignment.Anyone value)
    {
        Kind = "anyone";
        Value = value.Value;
    }

    /// <summary>
    /// Create an instance of FieldAssignment with <see cref="FieldAssignment.Unassigned"/>.
    /// </summary>
    public FieldAssignment(FieldAssignment.Unassigned value)
    {
        Kind = "unassigned";
        Value = value.Value;
    }

    /// <summary>
    /// Discriminant value
    /// </summary>
    [JsonPropertyName("kind")]
    public string Kind { get; internal set; }

    /// <summary>
    /// Discriminated union value
    /// </summary>
    public object? Value { get; internal set; }

    /// <summary>
    /// Returns true if <see cref="Kind"/> is "group"
    /// </summary>
    public bool IsGroup => Kind == "group";

    /// <summary>
    /// Returns true if <see cref="Kind"/> is "anyone"
    /// </summary>
    public bool IsAnyone => Kind == "anyone";

    /// <summary>
    /// Returns true if <see cref="Kind"/> is "unassigned"
    /// </summary>
    public bool IsUnassigned => Kind == "unassigned";

    /// <summary>
    /// Returns the value as a <see cref="CloudPDF.FieldAssignmentGroup"/> if <see cref="Kind"/> is 'group', otherwise throws an exception.
    /// </summary>
    /// <exception cref="Exception">Thrown when <see cref="Kind"/> is not 'group'.</exception>
    public CloudPDF.FieldAssignmentGroup AsGroup() =>
        IsGroup
            ? (CloudPDF.FieldAssignmentGroup)Value!
            : throw new global::System.Exception("FieldAssignment.Kind is not 'group'");

    /// <summary>
    /// Returns the value as a <see cref="CloudPDF.FieldAssignmentAnyone"/> if <see cref="Kind"/> is 'anyone', otherwise throws an exception.
    /// </summary>
    /// <exception cref="Exception">Thrown when <see cref="Kind"/> is not 'anyone'.</exception>
    public CloudPDF.FieldAssignmentAnyone AsAnyone() =>
        IsAnyone
            ? (CloudPDF.FieldAssignmentAnyone)Value!
            : throw new global::System.Exception("FieldAssignment.Kind is not 'anyone'");

    /// <summary>
    /// Returns the value as a <see cref="CloudPDF.FieldAssignmentUnassigned"/> if <see cref="Kind"/> is 'unassigned', otherwise throws an exception.
    /// </summary>
    /// <exception cref="Exception">Thrown when <see cref="Kind"/> is not 'unassigned'.</exception>
    public CloudPDF.FieldAssignmentUnassigned AsUnassigned() =>
        IsUnassigned
            ? (CloudPDF.FieldAssignmentUnassigned)Value!
            : throw new global::System.Exception("FieldAssignment.Kind is not 'unassigned'");

    public T Match<T>(
        Func<CloudPDF.FieldAssignmentGroup, T> onGroup,
        Func<CloudPDF.FieldAssignmentAnyone, T> onAnyone,
        Func<CloudPDF.FieldAssignmentUnassigned, T> onUnassigned,
        Func<string, object?, T> onUnknown_
    )
    {
        return Kind switch
        {
            "group" => onGroup(AsGroup()),
            "anyone" => onAnyone(AsAnyone()),
            "unassigned" => onUnassigned(AsUnassigned()),
            _ => onUnknown_(Kind, Value),
        };
    }

    public void Visit(
        Action<CloudPDF.FieldAssignmentGroup> onGroup,
        Action<CloudPDF.FieldAssignmentAnyone> onAnyone,
        Action<CloudPDF.FieldAssignmentUnassigned> onUnassigned,
        Action<string, object?> onUnknown_
    )
    {
        switch (Kind)
        {
            case "group":
                onGroup(AsGroup());
                break;
            case "anyone":
                onAnyone(AsAnyone());
                break;
            case "unassigned":
                onUnassigned(AsUnassigned());
                break;
            default:
                onUnknown_(Kind, Value);
                break;
        }
    }

    /// <summary>
    /// Attempts to cast the value to a <see cref="CloudPDF.FieldAssignmentGroup"/> and returns true if successful.
    /// </summary>
    public bool TryAsGroup(out CloudPDF.FieldAssignmentGroup? value)
    {
        if (Kind == "group")
        {
            value = (CloudPDF.FieldAssignmentGroup)Value!;
            return true;
        }
        value = null;
        return false;
    }

    /// <summary>
    /// Attempts to cast the value to a <see cref="CloudPDF.FieldAssignmentAnyone"/> and returns true if successful.
    /// </summary>
    public bool TryAsAnyone(out CloudPDF.FieldAssignmentAnyone? value)
    {
        if (Kind == "anyone")
        {
            value = (CloudPDF.FieldAssignmentAnyone)Value!;
            return true;
        }
        value = null;
        return false;
    }

    /// <summary>
    /// Attempts to cast the value to a <see cref="CloudPDF.FieldAssignmentUnassigned"/> and returns true if successful.
    /// </summary>
    public bool TryAsUnassigned(out CloudPDF.FieldAssignmentUnassigned? value)
    {
        if (Kind == "unassigned")
        {
            value = (CloudPDF.FieldAssignmentUnassigned)Value!;
            return true;
        }
        value = null;
        return false;
    }

    public override string ToString() => JsonUtils.Serialize(this);

    public static implicit operator FieldAssignment(FieldAssignment.Group value) => new(value);

    public static implicit operator FieldAssignment(FieldAssignment.Anyone value) => new(value);

    public static implicit operator FieldAssignment(FieldAssignment.Unassigned value) => new(value);

    [Serializable]
    internal sealed class JsonConverter : JsonConverter<FieldAssignment>
    {
        public override bool CanConvert(global::System.Type typeToConvert) =>
            typeof(FieldAssignment).IsAssignableFrom(typeToConvert);

        public override FieldAssignment Read(
            ref Utf8JsonReader reader,
            global::System.Type typeToConvert,
            JsonSerializerOptions options
        )
        {
            var json = JsonElement.ParseValue(ref reader);
            if (!json.TryGetProperty("kind", out var discriminatorElement))
            {
                throw new JsonException("Missing discriminator property 'kind'");
            }
            if (discriminatorElement.ValueKind != JsonValueKind.String)
            {
                if (discriminatorElement.ValueKind == JsonValueKind.Null)
                {
                    throw new JsonException("Discriminator property 'kind' is null");
                }

                throw new JsonException(
                    $"Discriminator property 'kind' is not a string, instead is {discriminatorElement.ToString()}"
                );
            }

            var discriminator =
                discriminatorElement.GetString()
                ?? throw new JsonException("Discriminator property 'kind' is null");

            // Strip the discriminant property to prevent it from leaking into AdditionalProperties
            var jsonObject = System.Text.Json.Nodes.JsonObject.Create(json);
            jsonObject?.Remove("kind");
            var jsonWithoutDiscriminator =
                jsonObject != null ? JsonSerializer.SerializeToElement(jsonObject, options) : json;

            var value = discriminator switch
            {
                "group" => jsonWithoutDiscriminator.Deserialize<CloudPDF.FieldAssignmentGroup?>(
                    options
                ) ?? throw new JsonException("Failed to deserialize CloudPDF.FieldAssignmentGroup"),
                "anyone" => jsonWithoutDiscriminator.Deserialize<CloudPDF.FieldAssignmentAnyone?>(
                    options
                )
                    ?? throw new JsonException(
                        "Failed to deserialize CloudPDF.FieldAssignmentAnyone"
                    ),
                "unassigned" =>
                    jsonWithoutDiscriminator.Deserialize<CloudPDF.FieldAssignmentUnassigned?>(
                        options
                    )
                        ?? throw new JsonException(
                            "Failed to deserialize CloudPDF.FieldAssignmentUnassigned"
                        ),
                _ => json.Deserialize<object?>(options),
            };
            return new FieldAssignment(discriminator, value);
        }

        public override void Write(
            Utf8JsonWriter writer,
            FieldAssignment value,
            JsonSerializerOptions options
        )
        {
            JsonNode json =
                value.Kind switch
                {
                    "group" => JsonSerializer.SerializeToNode(value.Value, options),
                    "anyone" => JsonSerializer.SerializeToNode(value.Value, options),
                    "unassigned" => JsonSerializer.SerializeToNode(value.Value, options),
                    _ => JsonSerializer.SerializeToNode(value.Value, options),
                } ?? new JsonObject();
            json["kind"] = value.Kind;
            json.WriteTo(writer, options);
        }

        public override FieldAssignment ReadAsPropertyName(
            ref Utf8JsonReader reader,
            global::System.Type typeToConvert,
            JsonSerializerOptions options
        )
        {
            var stringValue =
                reader.GetString()
                ?? throw new JsonException("The JSON property name could not be read as a string.");
            return new FieldAssignment(stringValue, stringValue);
        }

        public override void WriteAsPropertyName(
            Utf8JsonWriter writer,
            FieldAssignment value,
            JsonSerializerOptions options
        )
        {
            writer.WritePropertyName(value.Kind);
        }
    }

    /// <summary>
    /// Discriminated union type for group
    /// </summary>
    [Serializable]
    public struct Group
    {
        public Group(CloudPDF.FieldAssignmentGroup value)
        {
            Value = value;
        }

        internal CloudPDF.FieldAssignmentGroup Value { get; set; }

        public override string ToString() => Value.ToString() ?? "null";

        public static implicit operator FieldAssignment.Group(
            CloudPDF.FieldAssignmentGroup value
        ) => new(value);
    }

    /// <summary>
    /// Discriminated union type for anyone
    /// </summary>
    [Serializable]
    public struct Anyone
    {
        public Anyone(CloudPDF.FieldAssignmentAnyone value)
        {
            Value = value;
        }

        internal CloudPDF.FieldAssignmentAnyone Value { get; set; }

        public override string ToString() => Value.ToString() ?? "null";

        public static implicit operator FieldAssignment.Anyone(
            CloudPDF.FieldAssignmentAnyone value
        ) => new(value);
    }

    /// <summary>
    /// Discriminated union type for unassigned
    /// </summary>
    [Serializable]
    public struct Unassigned
    {
        public Unassigned(CloudPDF.FieldAssignmentUnassigned value)
        {
            Value = value;
        }

        internal CloudPDF.FieldAssignmentUnassigned Value { get; set; }

        public override string ToString() => Value.ToString() ?? "null";

        public static implicit operator FieldAssignment.Unassigned(
            CloudPDF.FieldAssignmentUnassigned value
        ) => new(value);
    }
}
