namespace Emr.DocumentEngine.Core;

/// <summary>可包含子节点的文档节点，集中管理父子关系和结构约束。</summary>
public abstract class ContainerNode : DocumentNode
{
    private readonly List<DocumentNode> _children = [];
    public IReadOnlyList<DocumentNode> Children => _children;

    protected abstract bool Accepts(DocumentNode child);

    public void Append(DocumentNode child) => Insert(_children.Count, child);

    public void Insert(int index, DocumentNode child)
    {
        ArgumentNullException.ThrowIfNull(child);
        if (index < 0 || index > _children.Count) throw new ArgumentOutOfRangeException(nameof(index));
        if (!Accepts(child)) throw new InvalidOperationException($"{GetType().Name} 不允许包含 {child.GetType().Name}。");
        if (child.Parent is not null) throw new InvalidOperationException("节点已经属于其他容器，请先从原容器移除。");
        if (ReferenceEquals(child, this) || IsDescendantOf(child)) throw new InvalidOperationException("不能将节点插入自身或其后代，避免形成循环引用。");

        _children.Insert(index, child);
        child.Parent = this;
        NotifyChanged();
    }

    public bool Remove(DocumentNode child)
    {
        ArgumentNullException.ThrowIfNull(child);
        if (!_children.Remove(child)) return false;
        child.Parent = null;
        NotifyChanged();
        return true;
    }

    public void Clear()
    {
        if (_children.Count == 0) return;
        foreach (var child in _children) child.Parent = null;
        _children.Clear();
        NotifyChanged();
    }

    private bool IsDescendantOf(DocumentNode candidate)
    {
        for (DocumentNode? current = this; current is not null; current = current.Parent)
            if (ReferenceEquals(current, candidate)) return true;
        return false;
    }
}
