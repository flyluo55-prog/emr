using Emr.DocumentEngine.Core;
using Emr.DocumentEngine.Nodes;
using Emr.DocumentEngine.Styles;

var document = new EmrDocument("INPATIENT_RECORD", "入院记录");
var section = new SectionNode("HPI", "现病史");
var paragraph = new ParagraphNode { FirstLineIndentPt = 24m, SpaceAfterPt = 6m };
paragraph.Append(new TextRunNode("患者因"));
paragraph.Append(new MedicalFieldNode("CHIEF_SYMPTOM", "主要症状", "胸痛", isRequired: true,
    style: new TextStyle { Bold = true }));
paragraph.Append(new TextRunNode("3天入院。"));
section.Append(paragraph);
document.Append(section);

Console.WriteLine($"文书：{document.Title}");
Console.WriteLine($"类型：{document.DocumentType}");
Console.WriteLine($"文档版本：{document.Version}");
Console.WriteLine($"章节数：{document.Sections.Count}");
Console.WriteLine($"现病史文本：{string.Concat(paragraph.Children.Select(node => node switch
{
    TextRunNode text => text.Text,
    MedicalFieldNode field => field.Value,
    _ => string.Empty
}))}");

var symptom = (MedicalFieldNode)paragraph.Children[1];
symptom.SetValue("胸闷");
Console.WriteLine($"修改字段后版本：{document.Version}");
Console.WriteLine($"修改后文本：{string.Concat(paragraph.Children.Select(node => node switch
{
    TextRunNode text => text.Text,
    MedicalFieldNode field => field.Value,
    _ => string.Empty
}))}");
