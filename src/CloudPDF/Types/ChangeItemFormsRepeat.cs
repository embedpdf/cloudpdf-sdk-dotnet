using CloudPDF.Core;
using global::System.Text.Json;
using global::System.Text.Json.Serialization;

namespace CloudPDF;

[Serializable]
public record ChangeItemFormsRepeat : IJsonOnDeserialized
{
    [JsonExtensionData]
    private readonly IDictionary<string, JsonElement> _extensionData =
        new Dictionary<string, JsonElement>();

    [JsonPropertyName("undone")]
    public bool? Undone { get; set; }

    [JsonPropertyName("as")]
    public required ChangeItemFormsRepeatAs As { get; set; }

    [JsonPropertyName("fields")]
    public IEnumerable<FormField> Fields { get; set; } = new List<FormField>();

    [JsonPropertyName("widgets")]
    public IEnumerable<WidgetAnnotation> Widgets { get; set; } = new List<WidgetAnnotation>();

    [JsonPropertyName("dropped")]
    public IEnumerable<ChangeItemFormsRepeatDroppedItem> Dropped { get; set; } =
        new List<ChangeItemFormsRepeatDroppedItem>();

    [JsonPropertyName("calculationOrder")]
    public IEnumerable<FormFieldRef>? CalculationOrder { get; set; }

    [JsonPropertyName("meta")]
    public required FormMutationMeta Meta { get; set; }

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
