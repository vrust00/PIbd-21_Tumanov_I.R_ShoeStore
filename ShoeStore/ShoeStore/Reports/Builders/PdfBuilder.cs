using MigraDoc.DocumentObjectModel;
using MigraDoc.DocumentObjectModel.Shapes.Charts;
using MigraDoc.Rendering;
using PdfSharp.Fonts;

namespace ShoeStore.Reports.Builders
{
    internal sealed class PdfBuilder
    {
        private readonly string _filePath;
        private readonly Document _document;
        private readonly Section _section;

        static PdfBuilder()
        {
            if (GlobalFontSettings.FontResolver == null && !GlobalFontSettings.UseWindowsFontsUnderWindows)
            {
                GlobalFontSettings.UseWindowsFontsUnderWindows = true;
            }
        }

        public PdfBuilder(string filePath)
        {
            if (string.IsNullOrWhiteSpace(filePath))
            {
                throw new ArgumentException("Не указан путь к файлу.", nameof(filePath));
            }

            _filePath = filePath;
            _document = new Document();
            DefineStyles();
            _section = _document.AddSection();
        }

        public PdfBuilder AddHeader(string header)
        {
            var paragraph = _section.AddParagraph(header);
            paragraph.Style = "NormalBold";
            return this;
        }

        public PdfBuilder AddParagraph(string text)
        {
            var paragraph = _section.AddParagraph(text);
            paragraph.Style = StyleNames.Normal;
            return this;
        }

        public PdfBuilder AddPieChart(string title, List<(string Caption, double Value)> data)
        {
            ArgumentNullException.ThrowIfNull(data);

            var titleParagraph = _section.AddParagraph(title);
            titleParagraph.Style = "NormalBold";

            var validData = data.Where(x => x.Value > 0).ToList();
            if (validData.Count == 0)
            {
                AddParagraph("За выбранную дату операции отсутствуют.");
                return this;
            }

            var chart = new Chart(ChartType.Pie2D)
            {
                Left = 0,
                Width = Unit.FromCentimeter(16),
                Height = Unit.FromCentimeter(12)
            };

            var series = chart.SeriesCollection.AddSeries();
            series.HasDataLabel = true;
            series.DataLabel.Type = DataLabelType.Percent;
            series.DataLabel.Position = DataLabelPosition.OutsideEnd;

            var xSeries = chart.XValues.AddXSeries();
            foreach (var item in validData)
            {
                xSeries.Add(item.Caption);
                series.Add(item.Value);
            }

            chart.RightArea.AddLegend();
            _section.Add(chart);
            return this;
        }

        public void Build()
        {
            var renderer = new PdfDocumentRenderer
            {
                Document = _document
            };
            renderer.RenderDocument();
            renderer.PdfDocument.Save(_filePath);
        }

        private void DefineStyles()
        {
            var normalStyle = _document.Styles[StyleNames.Normal]!;
            normalStyle.Font.Name = "Arial";
            normalStyle.Font.Size = 11;

            var boldStyle = _document.Styles.AddStyle("NormalBold", StyleNames.Normal);
            boldStyle.Font.Name = "Arial";
            boldStyle.Font.Size = 14;
            boldStyle.Font.Bold = true;
            boldStyle.ParagraphFormat.Alignment = ParagraphAlignment.Center;
            boldStyle.ParagraphFormat.SpaceBefore = Unit.FromCentimeter(0.2);
            boldStyle.ParagraphFormat.SpaceAfter = Unit.FromCentimeter(0.3);
        }
    }
}
