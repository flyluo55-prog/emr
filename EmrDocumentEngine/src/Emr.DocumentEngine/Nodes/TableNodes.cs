using Emr.DocumentEngine.Core;

namespace Emr.DocumentEngine.Nodes;

public sealed class TableNode : ContainerNode
{
    private string? _caption;
    private decimal? _preferredWidthPt;
    public string? Caption { get => _caption; set { _caption = value; NotifyChanged(); } }
    public decimal? PreferredWidthPt
    {
        get => _preferredWidthPt;
        set { _preferredWidthPt = value is < 0 ? throw new ArgumentOutOfRangeException(nameof(value)) : value; NotifyChanged(); }
    }
    protected override bool Accepts(DocumentNode child) => child is TableRowNode;
}

public sealed class TableRowNode : ContainerNode
{
    protected override bool Accepts(DocumentNode child) => child is TableCellNode;
}

public sealed class TableCellNode : ContainerNode
{
    private int _columnSpan = 1;
    private int _rowSpan = 1;
    private bool _isHeader;
    public int ColumnSpan { get => _columnSpan; set { _columnSpan = Positive(value, nameof(value)); NotifyChanged(); } }
    public int RowSpan { get => _rowSpan; set { _rowSpan = Positive(value, nameof(value)); NotifyChanged(); } }
    public bool IsHeader { get => _isHeader; set { _isHeader = value; NotifyChanged(); } }
    protected override bool Accepts(DocumentNode child) => child is ParagraphNode;
    private static int Positive(int value, string name) => value < 1 ? throw new ArgumentOutOfRangeException(name) : value;
}
