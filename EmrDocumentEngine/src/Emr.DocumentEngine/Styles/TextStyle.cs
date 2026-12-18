namespace Emr.DocumentEngine.Styles;

/// <summary>文本呈现样式。样式是值对象，不包含 UI 或绘图依赖。</summary>
public sealed record TextStyle
{
    public string FontFamily { get; init; } = "Microsoft YaHei";
    public decimal FontSizePt { get; init; } = 12m;
    public bool Bold { get; init; }
    public bool Italic { get; init; }
    public bool Underline { get; init; }

    public TextStyle Validate()
    {
        if (string.IsNullOrWhiteSpace(FontFamily)) throw new ArgumentException("字体名称不能为空。");
        if (FontSizePt <= 0 || FontSizePt > 200) throw new ArgumentOutOfRangeException(nameof(FontSizePt));
        return this;
    }
}
