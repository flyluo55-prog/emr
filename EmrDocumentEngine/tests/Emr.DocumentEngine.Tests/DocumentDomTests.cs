using Emr.DocumentEngine.Core;
using Emr.DocumentEngine.Nodes;
using Xunit;

namespace Emr.DocumentEngine.Tests;

public sealed class DocumentDomTests
{
    [Fact]
    public void AppendingNodes_ShouldBuildExpectedParentChain()
    {
        var document = new EmrDocument("INPATIENT_RECORD", "入院记录");
        var section = new SectionNode("HPI", "现病史");
        var paragraph = new ParagraphNode();
        var text = new TextRunNode("患者因胸痛入院。");

        paragraph.Append(text);
        section.Append(paragraph);
        document.Append(section);

        Assert.Same(document, section.Parent);
        Assert.Same(section, paragraph.Parent);
        Assert.Same(paragraph, text.Parent);
        Assert.Same(document, text.Root);
        Assert.Equal(1, document.Sections.Count);
    }

    [Fact]
    public void MedicalField_SetValue_ShouldUpdateValueAndDocumentVersion()
    {
        var document = CreateDocumentWithField(out var field);
        var versionBeforeEdit = document.Version;

        field.SetValue("胸闷");

        Assert.Equal("胸闷", field.Value);
        Assert.Equal(versionBeforeEdit + 1, document.Version);
    }

    [Fact]
    public void MedicalField_SetValueToSameValue_ShouldNotIncrementVersion()
    {
        var document = CreateDocumentWithField(out var field);
        var versionBeforeEdit = document.Version;

        field.SetValue("胸痛");

        Assert.Equal(versionBeforeEdit, document.Version);
    }

    [Fact]
    public void DetachedNodeMutation_ShouldNotChangeFormerDocumentVersion()
    {
        var document = CreateDocumentWithField(out var field);
        var section = Assert.IsType<SectionNode>(document.Children[0]);
        var paragraph = Assert.IsType<ParagraphNode>(section.Children[0]);
        var versionBeforeRemoval = document.Version;

        Assert.True(paragraph.Remove(field));
        Assert.Equal(versionBeforeRemoval + 1, document.Version);

        var versionAfterRemoval = document.Version;
        field.SetValue("头痛");

        Assert.Equal("头痛", field.Value);
        Assert.Equal(versionAfterRemoval, document.Version);
        Assert.Null(field.Parent);
        Assert.Same(field, field.Root);
    }

    [Fact]
    public void Container_ShouldRejectChildOfWrongType()
    {
        var document = new EmrDocument("INPATIENT_RECORD", "入院记录");
        var text = new TextRunNode("不允许直接挂在文档根节点");

        Assert.Throws<InvalidOperationException>(() => document.Append(text));
        Assert.Empty(document.Children);
    }

    [Fact]
    public void Container_ShouldRejectAddingNodeThatAlreadyHasParent()
    {
        var document = CreateDocumentWithField(out _);
        var section = Assert.IsType<SectionNode>(document.Children[0]);

        Assert.Throws<InvalidOperationException>(() => document.Append(section));
        Assert.Single(document.Children);
    }

    [Fact]
    public void RemovingNode_ShouldClearParentAndPreserveSubtree()
    {
        var document = new EmrDocument("INPATIENT_RECORD", "入院记录");
        var section = new SectionNode("HPI", "现病史");
        var paragraph = new ParagraphNode();
        var text = new TextRunNode("文本");
        paragraph.Append(text);
        section.Append(paragraph);
        document.Append(section);

        Assert.True(document.Remove(section));

        Assert.Null(section.Parent);
        Assert.Same(section, section.Root);
        Assert.Same(section, paragraph.Root);
        Assert.Same(paragraph, text.Parent);
    }

    private static EmrDocument CreateDocumentWithField(out MedicalFieldNode field)
    {
        var document = new EmrDocument("INPATIENT_RECORD", "入院记录");
        var section = new SectionNode("HPI", "现病史");
        var paragraph = new ParagraphNode();
        field = new MedicalFieldNode("CHIEF_SYMPTOM", "主要症状", "胸痛", isRequired: true);
        paragraph.Append(field);
        section.Append(paragraph);
        document.Append(section);
        return document;
    }
}
