using Emr.DocumentEngine.Core;

namespace Emr.DocumentEngine.Nodes;

public enum ParagraphAlignment { Left, Center, Right, Justify }

public sealed class ParagraphNode : ContainerNode
{
    private ParagraphAlignment _alignment = ParagraphAlignment.Left;
    private decimal _spaceBeforePt;
    private decimal _spaceAfterPt;
    private decimal _firstLineIndentPt;
    private bool _keepWithNext;

    public ParagraphAlignment Alignment { get => _alignment; set { _alignment = value; NotifyChanged(); } }
    public decimal SpaceBeforePt { get => _spaceBeforePt; set { _spaceBeforePt = NonNegative(value, nameof(value)); NotifyChanged(); } }
    public decimal SpaceAfterPt { get => _spaceAfterPt; set { _spaceAfterPt = NonNegative(value, nameof(value)); NotifyChanged(); } }
    public decimal FirstLineIndentPt { get => _firstLineIndentPt; set { _firstLineIndentPt = NonNegative(value, nameof(value)); NotifyChanged(); } }
    public bool KeepWithNext { get => _keepWithNext; set { _keepWithNext = value; NotifyChanged(); } }

    protected override bool Accepts(DocumentNode child) => child is TextRunNode or MedicalFieldNode or InlineImageNode;
    private static decimal NonNegative(decimal value, string name) => value < 0 ? throw new ArgumentOutOfRangeException(name) : value;
}
