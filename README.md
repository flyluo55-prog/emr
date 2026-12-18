# EMR Document Engine

自研 C# 电子病历文档引擎。当前仓库包含第一阶段 Document DOM 基础实现。

## 项目目录

- [EmrDocumentEngine](./EmrDocumentEngine/)：Visual Studio 解决方案
  - `src/Emr.DocumentEngine`：文档 DOM 核心类库
  - `samples/Emr.DocumentEngine.Demo`：控制台示例

## 环境要求

- Visual Studio 2022
- .NET 8 SDK

## 本地运行

在 Visual Studio 中打开 `EmrDocumentEngine/EmrDocumentEngine.sln`，将 `Emr.DocumentEngine.Demo` 设为启动项目。

也可以在仓库根目录执行：

```bash
dotnet build EmrDocumentEngine/EmrDocumentEngine.sln
dotnet run --project EmrDocumentEngine/samples/Emr.DocumentEngine.Demo
```

> 当前为工程起步版本，尚未完成本地 .NET 编译验证，也不是经过临床验证的医疗产品。后续将继续实现序列化、编辑命令、选区、撤销重做和分页。
