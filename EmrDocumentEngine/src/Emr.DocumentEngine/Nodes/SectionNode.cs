using Emr.DocumentEngine.Core;

namespace Emr.DocumentEngine.Nodes;

public sealed class SectionNode : ContainerNode
{
    public SectionNode(string code, string title)
    {
        Code = Required(code, nameof(code));
        Title = Required(title, nameof(title));
    }

    public string Code { get; }
    public string Title { get; private set; }

    protected override bool Accepts(DocumentNode child) =>
        child is ParagraphNode or TableNode;

    public void Rename(string title)
    {
        Title = Required(title, nameof(title));

        // 子节点树根仍然是文档；由根文档统一递增版本。
        if (Root is EmrDocument document)
            document.MarkChanged();
    }

    private static string Required(string value, string name) =>
        string.IsNullOrWhiteSpace(value)
            ? throw new ArgumentException("值不能为空。", name)
            : value.Trim();
}
