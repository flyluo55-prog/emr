namespace Emr.DocumentEngine.Core;

/// <summary>所有文档节点的基类。节点只能属于一棵文档树。</summary>
public abstract class DocumentNode
{
    protected DocumentNode() => NodeId = Guid.NewGuid();

    public Guid NodeId { get; }
    public ContainerNode? Parent { get; internal set; }
    public DocumentNode? Root
    {
        get
        {
            DocumentNode current = this;
            while (current.Parent is not null) current = current.Parent;
            return current;
        }
    }

    protected void NotifyChanged() => (Root as EmrDocument)?.MarkChanged();
}
