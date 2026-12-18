using Emr.DocumentEngine.Core;
using Emr.DocumentEngine.Styles;

namespace Emr.DocumentEngine.Nodes;

/// <summary>病历中的结构化字段。字段编码稳定，显示名称和值可随业务变化。</summary>
public sealed class MedicalFieldNode : DocumentNode
{
    public MedicalFieldNode(string fieldCode, string displayName, string? value = null, bool isRequired = false, TextStyle? style = null)
    {
        FieldCode = Required(fieldCode, nameof(fieldCode));
        DisplayName = Required(displayName, nameof(displayName));
        Value = value ?? string.Empty;
        IsRequired = isRequired;
        Style = (style ?? new TextStyle()).Validate();
    }

    public string FieldCode { get; }
    public string DisplayName { get; private set; }
    public string Value { get; private set; }
    public bool IsRequired { get; }
    public TextStyle Style { get; private set; }

    public void SetValue(string? value)
    {
        var normalized = value ?? string.Empty;
        if (Value == normalized) return;

        Value = normalized;
        NotifyChanged();
    }

    public void Rename(string displayName)
    {
        DisplayName = Required(displayName, nameof(displayName));
        NotifyChanged();
    }

    public void SetStyle(TextStyle style)
    {
        Style = (style ?? throw new ArgumentNullException(nameof(style))).Validate();
        NotifyChanged();
    }

    private static string Required(string value, string name) =>
        string.IsNullOrWhiteSpace(value)
            ? throw new ArgumentException("值不能为空。", name)
            : value.Trim();
}
