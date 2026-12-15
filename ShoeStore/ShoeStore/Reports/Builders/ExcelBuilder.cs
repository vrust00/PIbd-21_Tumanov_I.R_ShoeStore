using System.Globalization;
using DocumentFormat.OpenXml;
using DocumentFormat.OpenXml.Packaging;
using DocumentFormat.OpenXml.Spreadsheet;
using SpreadsheetBorder = DocumentFormat.OpenXml.Spreadsheet.Border;
using SpreadsheetColor = DocumentFormat.OpenXml.Spreadsheet.Color;
using SpreadsheetFont = DocumentFormat.OpenXml.Spreadsheet.Font;

namespace ShoeStore.Reports.Builders
{
    internal sealed class ExcelBuilder : IDisposable
    {
        private readonly SpreadsheetDocument _document;
        private readonly Workbook _workbook;
        private readonly Worksheet _worksheet;
        private readonly SheetData _sheetData;
        private uint _rowIndex = 1;
        private bool _disposed;

        public ExcelBuilder(string filePath)
        {
            if (string.IsNullOrWhiteSpace(filePath))
            {
                throw new ArgumentException("Не указан путь к файлу.", nameof(filePath));
            }

            _document = SpreadsheetDocument.Create(filePath, SpreadsheetDocumentType.Workbook);
            var workbookPart = _document.AddWorkbookPart();
            _workbook = new Workbook();
            workbookPart.Workbook = _workbook;

            GenerateStyle(workbookPart);

            var worksheetPart = workbookPart.AddNewPart<WorksheetPart>();
            _sheetData = new SheetData();
            _worksheet = new Worksheet(_sheetData);
            worksheetPart.Worksheet = _worksheet;

            var sheets = _workbook.AppendChild(new Sheets());
            sheets.AppendChild(new Sheet
            {
                Id = workbookPart.GetIdOfPart(worksheetPart),
                SheetId = 1,
                Name = "Отчет"
            });
        }

        public ExcelBuilder AddHeader(string header, int startIndex, int count)
        {
            var row = new Row { RowIndex = _rowIndex };
            row.AppendChild(CreateCell(
                GetColumnName(startIndex) + _rowIndex,
                header,
                ExcelStyleIndex.BoldCenteredHeader,
                parseNumber: false));
            _sheetData.AppendChild(row);

            if (count > 1)
            {
                var mergeCells = _worksheet.Elements<MergeCells>().FirstOrDefault();
                if (mergeCells == null)
                {
                    mergeCells = new MergeCells();
                    _worksheet.InsertAfter(mergeCells, _sheetData);
                }

                string reference = $"{GetColumnName(startIndex)}{_rowIndex}:{GetColumnName(startIndex + count - 1)}{_rowIndex}";
                mergeCells.AppendChild(new MergeCell { Reference = reference });
            }

            _rowIndex++;
            return this;
        }

        public ExcelBuilder AddParagraph(string text, int columnIndex = 0)
        {
            var row = new Row { RowIndex = _rowIndex };
            row.AppendChild(CreateCell(
                GetColumnName(columnIndex) + _rowIndex,
                text,
                ExcelStyleIndex.BoldTextWithoutBorder,
                parseNumber: false));
            _sheetData.AppendChild(row);

            _rowIndex++;
            return this;
        }

        public ExcelBuilder AddTable(int[] columnsWidths, List<string[]> data)
        {
            ArgumentNullException.ThrowIfNull(columnsWidths);
            ArgumentNullException.ThrowIfNull(data);

            var columns = new Columns();
            for (int i = 0; i < columnsWidths.Length; i++)
            {
                uint colNum = (uint)(i + 1);
                columns.AppendChild(new Column
                {
                    Min = colNum,
                    Max = colNum,
                    Width = columnsWidths[i],
                    CustomWidth = true
                });
            }

            var existingColumns = _worksheet.Elements<Columns>().FirstOrDefault();
            if (existingColumns != null)
            {
                existingColumns.Remove();
            }
            _worksheet.InsertBefore(columns, _sheetData);

            for (int i = 0; i < data.Count; i++)
            {
                bool isBoldRow = i == 0 || (data.Count > 1 && i == data.Count - 1);
                var style = isBoldRow ? ExcelStyleIndex.BoldTextWithBorder : ExcelStyleIndex.SimpleTextWithBorder;
                var row = new Row { RowIndex = _rowIndex };
                var rowData = data[i];

                for (int j = 0; j < columnsWidths.Length; j++)
                {
                    string value = j < rowData.Length ? rowData[j] ?? string.Empty : string.Empty;
                    row.AppendChild(CreateCell(
                        GetColumnName(j) + _rowIndex,
                        value,
                        style,
                        parseNumber: i > 0 && j > 0));
                }

                _sheetData.AppendChild(row);
                _rowIndex++;
            }

            return this;
        }

        public void Build()
        {
            if (_disposed) return;

            _worksheet.Save();
            _workbook.Save();
            Dispose();
        }

        public void Dispose()
        {
            if (_disposed) return;

            _document.Dispose();
            _disposed = true;
        }

        private static Cell CreateCell(string cellReference, string value, ExcelStyleIndex styleIndex, bool parseNumber)
        {
            var cell = new Cell
            {
                CellReference = cellReference,
                StyleIndex = (uint)styleIndex
            };

            if (parseNumber && double.TryParse(value, NumberStyles.Number, CultureInfo.InvariantCulture, out double number))
            {
                cell.DataType = CellValues.Number;
                cell.CellValue = new CellValue(number.ToString(CultureInfo.InvariantCulture));
            }
            else
            {
                cell.DataType = CellValues.String;
                cell.CellValue = new CellValue(value);
            }

            return cell;
        }

        private static string GetColumnName(int columnIndex)
        {
            string name = string.Empty;
            int index = columnIndex;

            while (index >= 0)
            {
                name = (char)('A' + (index % 26)) + name;
                index = (index / 26) - 1;
            }

            return name;
        }

        private static void GenerateStyle(WorkbookPart workbookPart)
        {
            var stylesPart = workbookPart.AddNewPart<WorkbookStylesPart>();

            var fonts = new Fonts(
                new SpreadsheetFont(
                    new FontSize { Val = 11 },
                    new FontName { Val = "Calibri" }),
                new SpreadsheetFont(
                    new Bold(),
                    new FontSize { Val = 11 },
                    new FontName { Val = "Calibri" }),
                new SpreadsheetFont(
                    new Bold(),
                    new FontSize { Val = 13 },
                    new FontName { Val = "Calibri" }));

            var fills = new Fills(
                new Fill(new PatternFill { PatternType = PatternValues.None }),
                new Fill(new PatternFill { PatternType = PatternValues.Gray125 }));

            var borders = new Borders(
                new SpreadsheetBorder(
                    new LeftBorder(),
                    new RightBorder(),
                    new TopBorder(),
                    new BottomBorder(),
                    new DiagonalBorder()),
                new SpreadsheetBorder(
                    new LeftBorder(new SpreadsheetColor { Auto = true }) { Style = BorderStyleValues.Thin },
                    new RightBorder(new SpreadsheetColor { Auto = true }) { Style = BorderStyleValues.Thin },
                    new TopBorder(new SpreadsheetColor { Auto = true }) { Style = BorderStyleValues.Thin },
                    new BottomBorder(new SpreadsheetColor { Auto = true }) { Style = BorderStyleValues.Thin },
                    new DiagonalBorder()));

            var cellFormats = new CellFormats(
                new CellFormat
                {
                    FontId = 0,
                    FillId = 0,
                    BorderId = 0,
                    ApplyFont = true
                },
                new CellFormat
                {
                    FontId = 1,
                    FillId = 0,
                    BorderId = 0,
                    ApplyFont = true
                },
                new CellFormat(
                    new Alignment { Horizontal = HorizontalAlignmentValues.Center, Vertical = VerticalAlignmentValues.Center })
                {
                    FontId = 2,
                    FillId = 0,
                    BorderId = 0,
                    ApplyFont = true,
                    ApplyAlignment = true
                },
                new CellFormat(
                    new Alignment { Vertical = VerticalAlignmentValues.Center, WrapText = true })
                {
                    FontId = 0,
                    FillId = 0,
                    BorderId = 1,
                    ApplyFont = true,
                    ApplyBorder = true,
                    ApplyAlignment = true
                },
                new CellFormat(
                    new Alignment { Vertical = VerticalAlignmentValues.Center, WrapText = true })
                {
                    FontId = 1,
                    FillId = 0,
                    BorderId = 1,
                    ApplyFont = true,
                    ApplyBorder = true,
                    ApplyAlignment = true
                });

            stylesPart.Stylesheet = new Stylesheet(fonts, fills, borders, cellFormats);
            stylesPart.Stylesheet.Save();
        }
    }
}
