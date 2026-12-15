using DocumentFormat.OpenXml;
using DocumentFormat.OpenXml.Packaging;
using DocumentFormat.OpenXml.Wordprocessing;

namespace ShoeStore.Reports.Builders
{
    internal sealed class WordBuilder : IDisposable
    {
        private readonly WordprocessingDocument _document;
        private readonly Document _mainDocument;
        private readonly Body _body;
        private bool _disposed;

        public WordBuilder(string filePath)
        {
            if (string.IsNullOrWhiteSpace(filePath))
            {
                throw new ArgumentException("Не указан путь к файлу.", nameof(filePath));
            }

            _document = WordprocessingDocument.Create(filePath, WordprocessingDocumentType.Document);
            var mainPart = _document.AddMainDocumentPart();
            _mainDocument = new Document();
            mainPart.Document = _mainDocument;
            _body = _mainDocument.AppendChild(new Body());
        }

        public WordBuilder AddHeader(string header)
        {
            var paragraph = new Paragraph(
                new ParagraphProperties(
                    new SpacingBetweenLines { After = "200" },
                    new Justification { Val = JustificationValues.Center }),
                new Run(
                    new RunProperties(
                        new Bold(),
                        new FontSize { Val = "32" }),
                    new Text(header)));

            _body.AppendChild(paragraph);
            return this;
        }

        public WordBuilder AddParagraph(string text, bool isBold = false)
        {
            var runProperties = new RunProperties();
            if (isBold)
            {
                runProperties.AppendChild(new Bold());
            }
            runProperties.AppendChild(new FontSize { Val = "24" });

            var paragraph = new Paragraph(
                new ParagraphProperties(
                    new SpacingBetweenLines { Before = "160", After = "80" }),
                new Run(runProperties, new Text(text)));

            _body.AppendChild(paragraph);
            return this;
        }

        public WordBuilder AddTable(int[] columnsWidths, List<string[]> data)
        {
            ArgumentNullException.ThrowIfNull(columnsWidths);
            ArgumentNullException.ThrowIfNull(data);

            var table = new Table();
            var borders = new TableBorders(
                new TopBorder { Val = BorderValues.Single, Size = 12 },
                new LeftBorder { Val = BorderValues.Single, Size = 12 },
                new BottomBorder { Val = BorderValues.Single, Size = 12 },
                new RightBorder { Val = BorderValues.Single, Size = 12 },
                new InsideHorizontalBorder { Val = BorderValues.Single, Size = 12 },
                new InsideVerticalBorder { Val = BorderValues.Single, Size = 12 });

            table.AppendChild(new TableProperties(
                new TableWidth { Width = columnsWidths.Sum().ToString(), Type = TableWidthUnitValues.Dxa },
                borders));

            var grid = new TableGrid();
            foreach (int width in columnsWidths)
            {
                grid.AppendChild(new GridColumn { Width = width.ToString() });
            }
            table.AppendChild(grid);

            for (int rowIndex = 0; rowIndex < data.Count; rowIndex++)
            {
                var row = new TableRow();
                var rowData = data[rowIndex];
                bool isHeaderRow = rowIndex == 0;

                for (int colIndex = 0; colIndex < columnsWidths.Length; colIndex++)
                {
                    string cellText = colIndex < rowData.Length ? rowData[colIndex] ?? string.Empty : string.Empty;
                    var runProperties = new RunProperties();
                    if (isHeaderRow)
                    {
                        runProperties.AppendChild(new Bold());
                    }
                    runProperties.AppendChild(new FontSize { Val = "22" });

                    var cell = new TableCell(
                        new TableCellProperties(
                            new TableCellWidth { Width = columnsWidths[colIndex].ToString(), Type = TableWidthUnitValues.Dxa }),
                        new Paragraph(
                            new ParagraphProperties(new SpacingBetweenLines { Before = "40", After = "40" }),
                            new Run(runProperties, new Text(cellText))));

                    row.AppendChild(cell);
                }

                table.AppendChild(row);
            }

            _body.AppendChild(table);
            return this;
        }

        public void Build()
        {
            if (_disposed) return;

            _mainDocument.Save();
            Dispose();
        }

        public void Dispose()
        {
            if (_disposed) return;

            _document.Dispose();
            _disposed = true;
        }
    }
}
