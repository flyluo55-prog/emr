using Emr.DocumentEngine.Core;

namespace Emr.DocumentEngine.Nodes;

/// <summary>内嵌图片引用。第一版只保存资源引用，不负责上传或存储二进制内容。</summary>
public sealed class InlineImageNode : DocumentNode
{
    private string _alternativeText;
    public InlineImageNode(string resourceId, string alternativeText)
    {
        ResourceId = string.IsNullOrWhiteSpace(resourceId) ? throw new ArgumentException("资源 ID 不能为空。", nameof(resourceId)) : resourceId.Trim();
        _alternativeText = alternativeText ?? string.Empty;
    }
    public string ResourceId { get; }
    public string AlternativeText { get => _alternativeText; set { _alternativeText = value ?? string.Empty; NotifyChanged(); } }
}
