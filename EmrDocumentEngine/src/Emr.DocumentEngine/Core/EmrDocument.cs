using Emr.DocumentEngine.Nodes;

namespace Emr.DocumentEngine.Core;

/// <summary>电子病历文档聚合根。文档版本用于后续缓存、保存和并发控制。</summary>
public sealed class EmrDocument : ContainerNode
{
    public EmrDocument(string documentType, string title)
    {
        DocumentType = Required(documentType, nameof(documentType));
        Title = Required(title, nameof(title));
    }

    public string DocumentType { get; private set; }
    public string Title { get; private set; }
    public long Version { get; private set; }
    public DateTimeOffset CreatedAt { get; } = DateTimeOffset.UtcNow;
    public DateTimeOffset ModifiedAt { get; private set; } = DateTimeOffset.UtcNow;
    public IReadOnlyList<SectionNode> Sections => Children.Cast<SectionNode>().ToArray();

    protected override bool Accepts(DocumentNode child) => child is SectionNode;

    public void Rename(string title)
    {
        Title = Required(title, nameof(title));
        MarkChanged();
    }

    internal void MarkChanged()
    {
        Version++;
        ModifiedAt = DateTimeOffset.UtcNow;
    }

    private static string Required(string value, string name) =>
        string.IsNullOrWhiteSpace(value) ? throw new ArgumentException("值不能为空。", name) : value.Trim();
}
