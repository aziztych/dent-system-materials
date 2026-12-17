using System.Collections.Generic;

namespace WarehouseApp
{
    // Столбец печатного отчёта: заголовок, доля ширины страницы, выравнивание по правому краю
    public class ReportColumn
    {
        public string Header;
        public float Width;
        public bool Right;

        public ReportColumn(string header, float width, bool right = false)
        {
            Header = header;
            Width = width;
            Right = right;
        }
    }

    // Готовый к просмотру и печати отчёт
    public class ReportData
    {
        public string Title;
        public List<string> HeaderLines = new List<string>();
        public List<ReportColumn> Columns = new List<ReportColumn>();
        public List<string[]> Rows = new List<string[]>();
        public string Footer;
    }
}
