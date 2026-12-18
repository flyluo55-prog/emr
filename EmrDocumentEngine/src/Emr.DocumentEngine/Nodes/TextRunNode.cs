using Emr.DocumentEngine.Core;
using Emr.DocumentEngine.Styles;

namespace Emr.DocumentEngine.Nodes;

/// <summary>文本用或图加引用的应时问题的方件。</summary>
public sealed class TextRunNode : DocumentNode
{
    private string _text;
    private TextStyle _style;
    public TextRunNode(string text, TextStyle? style = null)
    {
        _text = text ?? throw new ArgumentNullException(nameof(text));
        _style = (style ?? new TextStyle()).Validate();
    }
    public string Text
    {
        get => _text;
        set { _text = value ?? throw new ArgumentNullException(nameof(value)); NotifyChanged(); }
    }
    public TextStyle Style
    {
        get => _style;
        set { _style = (value ?? throw new ArgumentNullException(nameof(value))).Validate(); NotifyChanged(); }
    }
}
