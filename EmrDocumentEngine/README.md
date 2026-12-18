# EMR Document Engine - Phase 1: Document DOM

A clean-room C# document model for a future enterprise EMR editor. This is an initial educational/engineering baseline, not a clinically validated product.

## Requirements
- Visual Studio 2022 (17.8+ recommended)
- .NET 8 SDK

## Run
Open `EmrDocumentEngine.sln` in Visual Studio and run `Emr.DocumentEngine.Demo`.

Or from a terminal:

```bash
dotnet build EmrDocumentEngine.sln
dotnet run --project samples/Emr.DocumentEngine.Demo
```

## Current model

- `EmrDocument`: aggregate root, document metadata and version.
- `SectionNode`: named document section.
- `ParagraphNode`: paragraph layout hints and inline children.
- `TextRunNode`: plain text plus immutable text style value object.
- `MedicalFieldNode`: structured EMR field with stable field code.
- `InlineImageNode`: image resource reference (no binary storage yet).
- `TableNode`, `TableRowNode`, `TableCellNode`: table structure.

## Invariants

1. A node can have only one parent.
2. Container child types are constrained.
3. Cycles are rejected.
4. Mutations under a document increment the aggregate version.
5. The document model has no dependency on Blazor, database, browser APIs or a rendering library.

## Deliberate omissions in phase 1

No serialization format, editing commands, selection model, undo/redo, pagination, rendering, medical signature workflow or persistence. These will be introduced in later phases behind explicit abstractions.
