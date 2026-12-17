using System;
using System.Drawing;
using System.Drawing.Printing;
using System.Windows.Forms;

namespace WarehouseApp
{
    // Печать отчёта: таблица с повтором шапки на каждой странице и номером страницы
    public class ReportPrinter
    {
        private readonly ReportData report;
        private int nextRow;
        private int pageNumber;

        private static readonly Font TitleFont = new Font("Arial", 13f, FontStyle.Bold);
        private static readonly Font TextFont = new Font("Arial", 9.5f);
        private static readonly Font HeadFont = new Font("Arial", 9.5f, FontStyle.Bold);

        public ReportPrinter(ReportData report)
        {
            this.report = report;
        }

        // Предварительный просмотр с возможностью печати на принтер
        public void ShowPreview(IWin32Window owner)
        {
            using (PrintDocument doc = CreateDocument())
            using (PrintPreviewDialog preview = new PrintPreviewDialog())
            {
                preview.Document = doc;
                preview.Width = 900;
                preview.Height = 700;
                preview.ShowDialog(owner);
            }
        }

        public PrintDocument CreateDocument()
        {
            PrintDocument doc = new PrintDocument();
            doc.DocumentName = report.Title;
            doc.DefaultPageSettings.Margins = new Margins(60, 50, 50, 50);
            doc.BeginPrint += (s, e) => { nextRow = 0; pageNumber = 0; };
            doc.PrintPage += (s, e) => { e.HasMorePages = DrawPage(e.Graphics, e.MarginBounds); };
            return doc;
        }

        // Рисует очередную страницу; возвращает true, если строки ещё остались
        public bool DrawPage(Graphics g, Rectangle area)
        {
            pageNumber++;
            float y = area.Top;
            float lineH = TextFont.GetHeight(g) + 6;

            if (pageNumber == 1)
            {
                g.DrawString(report.Title, TitleFont, Brushes.Black, area.Left, y);
                y += TitleFont.GetHeight(g) + 8;
                foreach (string line in report.HeaderLines)
                {
                    g.DrawString(line, TextFont, Brushes.Black, area.Left, y);
                    y += lineH;
                }
                y += 6;
            }

            float total = 0;
            foreach (ReportColumn c in report.Columns) total += c.Width;
            float[] widths = new float[report.Columns.Count];
            for (int i = 0; i < widths.Length; i++)
                widths[i] = area.Width * report.Columns[i].Width / total;

            // шапка таблицы
            float rowH = lineH + 4;
            DrawRow(g, area.Left, y, rowH, widths, null, true);
            y += rowH;

            float bottom = area.Bottom - lineH * 2;
            while (nextRow < report.Rows.Count && y + rowH <= bottom)
            {
                DrawRow(g, area.Left, y, rowH, widths, report.Rows[nextRow], false);
                y += rowH;
                nextRow++;
            }

            bool more = nextRow < report.Rows.Count;
            if (!more && report.Footer != null)
                g.DrawString(report.Footer, HeadFont, Brushes.Black, area.Left, y + 6);
            g.DrawString("Страница " + pageNumber, TextFont, Brushes.Gray, area.Right - 90, area.Bottom - lineH);
            return more;
        }

        private void DrawRow(Graphics g, float x, float y, float h, float[] widths, string[] cells, bool head)
        {
            using (StringFormat fmt = new StringFormat { LineAlignment = StringAlignment.Center, Trimming = StringTrimming.EllipsisCharacter })
            {
                fmt.FormatFlags = StringFormatFlags.NoWrap;
                for (int i = 0; i < widths.Length; i++)
                {
                    RectangleF cell = new RectangleF(x, y, widths[i], h);
                    if (head) g.FillRectangle(Brushes.Gainsboro, cell);
                    g.DrawRectangle(Pens.Black, cell.X, cell.Y, cell.Width, cell.Height);
                    fmt.Alignment = !head && report.Columns[i].Right ? StringAlignment.Far : StringAlignment.Near;
                    RectangleF text = new RectangleF(cell.X + 3, cell.Y, cell.Width - 6, cell.Height);
                    g.DrawString(head ? report.Columns[i].Header : cells[i], head ? HeadFont : TextFont, Brushes.Black, text, fmt);
                    x += widths[i];
                }
            }
        }

        // Страница отчёта в виде рисунка (для проверки печатной формы без принтера)
        public Bitmap RenderFirstPage(int width, int height)
        {
            nextRow = 0; pageNumber = 0;
            Bitmap bmp = new Bitmap(width, height);
            using (Graphics g = Graphics.FromImage(bmp))
            {
                g.Clear(Color.White);
                g.TextRenderingHint = System.Drawing.Text.TextRenderingHint.AntiAlias;
                DrawPage(g, new Rectangle(50, 45, width - 100, height - 90));
            }
            return bmp;
        }
    }
}
