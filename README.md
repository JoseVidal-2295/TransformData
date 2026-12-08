# Text Extractor

[![CI](https://github.com/JoseVidal-2295/TransformData/actions/workflows/ci.yml/badge.svg)](https://github.com/JoseVidal-2295/TransformData/actions/workflows/ci.yml)

Small Windows utility that extracts values from large blocks of text using regular
expressions. It is handy for pulling field names, attribute values and tags out of XML
layouts and configuration files, one value per line, ready to paste into a spreadsheet or a
SQL script.

## Features

- Built-in presets for common XML extractions (`name="..."`, `ElementName="..."`, tags)
- Custom patterns: the first capture group is returned, or the whole match if there is none
- Optional duplicate removal and case-insensitive matching
- Pattern timeout to protect against catastrophic backtracking
- One-click copy of the output

## Project structure

```
src/
├── TransformData.Core       Extraction logic, options and presets (no UI dependencies)
└── TransformData.WinForms   Windows Forms front end
tests/
└── TransformData.Core.Tests xUnit tests
```

## Example

Input:

```xml
<Field name="CustomerId" ElementName="Id" />
<Field name="CustomerName" ElementName="Name" />
```

Pattern `name="(.*?)"` produces:

```text
CustomerId
CustomerName
```

## Getting started

Requirements: Windows and the [.NET 8 SDK](https://dotnet.microsoft.com/download/dotnet/8.0).

```powershell
dotnet run --project src/TransformData.WinForms
dotnet test
```
