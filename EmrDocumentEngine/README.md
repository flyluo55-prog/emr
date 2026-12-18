# EMR Document Engine

自研 C# 电子病历文档引擎。当前为 Document DOM 第一阶段基线，重点是文档树结构、节点约束、字段模型和版本变更追踪。

## 项目结构

- `src/Emr.DocumentEngine`：文档 DOM 核心类库
- `samples/Emr.DocumentEngine.Demo`：控制台演示
- `tests/Emr.DocumentEngine.Tests`：自动化单元测试

## 环境要求

- Visual Studio 2022
- .NET 8 SDK

## 构建和测试

在 Visual Studio 中打开 `EmrDocumentEngine.sln`。

也可以在当前目录执行：

```bash
dotnet restore EmrDocumentEngine.sln
dotnet build EmrDocumentEngine.sln --no-restore
dotnet test EmrDocumentEngine.sln --no-build
dotnet run --project samples/Emr.DocumentEngine.Demo
```

## 当前 DOM 能力

- 文档、章节、段落、文本、结构化病历字段、图片引用和表格节点
- 限制每种容器允许的子节点类型
- 维护唯一父节点关系，防止重复挂载
- 结构或内容发生变化时递增文档版本
- 结构化病历字段支持赋值、改名和样式更新

## 设计边界

当前 DOM 不依赖 Blazor、数据库或具体编辑器 UI。序列化、编辑命令、选区、撤销重做、分页布局、临床规则校验和持久化将在后续阶段分别实现。

> 当前代码是工程开发基线，不是经过临床验证的医疗产品。上线前必须完成完整测试、权限审计、病历留痕和医疗合规验证。
