using CloudPDF.Core;
using global::System.Text.Json;
using global::System.Text.Json.Serialization;
using OneOf;

namespace CloudPDF;

[Serializable]
public record ChangeOpFormsRepeat : IJsonOnDeserialized
{
    [JsonExtensionData]
    private readonly IDictionary<string, JsonElement> _extensionData =
        new Dictionary<string, JsonElement>();

    [JsonPropertyName("field")]
    public required FormFieldRef Field { get; set; }

    [JsonPropertyName("pages")]
    public required OneOf<ChangeOpFormsRepeatPagesZero, IEnumerable<PageRef>> Pages { get; set; }

    [JsonPropertyName("as")]
    public ChangeOpFormsRepeatAs? As { get; set; }

    [JsonPropertyName("objectNumbers")]
    public IEnumerable<int>? ObjectNumbers { get; set; }

    [JsonIgnore]
    public ReadOnlyAdditionalProperties AdditionalProperties { get; private set; } = new();

    void IJsonOnDeserialized.OnDeserialized() =>
        AdditionalProperties.CopyFromExtensionData(_extensionData);

    /// <inheritdoc />
    public override string ToString()
    {
        return JsonUtils.Serialize(this);
    }
}
