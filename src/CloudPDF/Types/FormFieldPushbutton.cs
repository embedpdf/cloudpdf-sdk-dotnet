using CloudPDF.Core;
using global::System.Text.Json;
using global::System.Text.Json.Serialization;

namespace CloudPDF;

[Serializable]
public record FormFieldPushbutton : IJsonOnDeserialized
{
    [JsonExtensionData]
    private readonly IDictionary<string, JsonElement> _extensionData =
        new Dictionary<string, JsonElement>();

    [JsonPropertyName("ref")]
    public required FormFieldRef Ref { get; set; }

    [JsonPropertyName("name")]
    public required string Name { get; set; }

    [JsonPropertyName("origin")]
    public required FormFieldPushbuttonOrigin Origin { get; set; }

    [JsonPropertyName("readOnly")]
    public required bool ReadOnly { get; set; }

    [JsonPropertyName("required")]
    public required bool Required { get; set; }

    [JsonPropertyName("noExport")]
    public required bool NoExport { get; set; }

    [JsonPropertyName("alternateName")]
    public string? AlternateName { get; set; }

    [JsonPropertyName("mappingName")]
    public string? MappingName { get; set; }

    [JsonPropertyName("valueEntry")]
    public required FormValueEntry ValueEntry { get; set; }

    [JsonPropertyName("defaultValueEntry")]
    public required FormValueEntry DefaultValueEntry { get; set; }

    [JsonPropertyName("actions")]
    public PdfFieldActions? Actions { get; set; }

    [JsonPropertyName("groupId")]
    public string? GroupId { get; set; }

    [JsonPropertyName("assignment")]
    public required FieldAssignment Assignment { get; set; }

    [JsonPropertyName("lockedBy")]
    public FieldSignatureLock? LockedBy { get; set; }

    [JsonPropertyName("purpose")]
    public string? Purpose { get; set; }

    [JsonPropertyName("placeholder")]
    public string? Placeholder { get; set; }

    [JsonPropertyName("createdBy")]
    public string? CreatedBy { get; set; }

    [JsonPropertyName("createdAt")]
    public DateTime? CreatedAt { get; set; }

    [JsonPropertyName("filledBy")]
    public string? FilledBy { get; set; }

    [JsonPropertyName("filledByName")]
    public string? FilledByName { get; set; }

    [JsonPropertyName("filledAt")]
    public DateTime? FilledAt { get; set; }

    [JsonPropertyName("importedBy")]
    public string? ImportedBy { get; set; }

    [JsonPropertyName("widgets")]
    public IEnumerable<FormWidget> Widgets { get; set; } = new List<FormWidget>();

    [JsonPropertyName("hasImage")]
    public required bool HasImage { get; set; }

    /// <summary>
    /// Whether the push button is an image field, which a person fills with a picture: it has a widget, and every widget's press runs Acrobat's import-icon script (`event.target.buttonImportIcon()`) and nothing else.
    /// </summary>
    [JsonPropertyName("takesImage")]
    public required bool TakesImage { get; set; }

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
