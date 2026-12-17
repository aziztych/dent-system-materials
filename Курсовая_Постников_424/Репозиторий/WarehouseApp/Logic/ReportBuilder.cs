using System;

namespace WarehouseApp
{
    // Формирование шести отчётов по данным типизированного набора
    public static class ReportBuilder
    {
        public static readonly string[] Names =
        {
            "Список всех товаров",
            "Инвентаризационная опись товаров в наличии",
            "Товары, которые необходимо пополнить",
            "Товары, поставляемые поставщиком",
            "Позиции прихода",
            "Позиции расходной накладной"
        };

        private static string Today()
        {
            return "Дата формирования: " + DateTime.Now.ToString("dd.MM.yyyy HH:mm");
        }

        public static ReportData AllProducts(WarehouseDataSet.ProductsDataTable products)
        {
            ReportData r = new ReportData { Title = "Список товаров склада" };
            r.HeaderLines.Add(Today());
            r.Columns.Add(new ReportColumn("№", 6, true));
            r.Columns.Add(new ReportColumn("Наименование", 44));
            r.Columns.Add(new ReportColumn("Ед. изм.", 12));
            r.Columns.Add(new ReportColumn("Полка", 10));
            r.Columns.Add(new ReportColumn("Количество", 14, true));
            r.Columns.Add(new ReportColumn("Мин. остаток", 14, true));
            int n = 0;
            foreach (WarehouseDataSet.ProductsRow p in products)
                r.Rows.Add(new[] { (++n).ToString(), p.ProductName, p.UnitName, p.Shelf, Ui.Qty(p.Quantity), Ui.Qty(p.MinQuantity) });
            r.Footer = "Всего наименований: " + n;
            return r;
        }

        // Опись строится по товарам с количеством больше нуля, в порядке полок
        public static ReportData Inventory(WarehouseDataSet.ProductsDataTable inStock)
        {
            ReportData r = new ReportData { Title = "Инвентаризационная опись товаров в наличии" };
            r.HeaderLines.Add("По состоянию на " + DateTime.Now.ToString("dd.MM.yyyy HH:mm"));
            r.Columns.Add(new ReportColumn("№", 6, true));
            r.Columns.Add(new ReportColumn("Полка", 10));
            r.Columns.Add(new ReportColumn("Наименование", 52));
            r.Columns.Add(new ReportColumn("Ед. изм.", 14));
            r.Columns.Add(new ReportColumn("Количество", 18, true));
            int n = 0;
            foreach (WarehouseDataSet.ProductsRow p in inStock)
                r.Rows.Add(new[] { (++n).ToString(), p.Shelf, p.ProductName, p.UnitName, Ui.Qty(p.Quantity) });
            r.Footer = "Наименований в наличии: " + n;
            return r;
        }

        public static ReportData Replenish(WarehouseDataSet.ProductsDataTable low)
        {
            ReportData r = new ReportData { Title = "Товары, количество которых необходимо пополнить" };
            r.HeaderLines.Add(Today());
            r.HeaderLines.Add("В список входят товары, остаток которых меньше минимального");
            r.Columns.Add(new ReportColumn("№", 6, true));
            r.Columns.Add(new ReportColumn("Наименование", 38));
            r.Columns.Add(new ReportColumn("Ед. изм.", 11));
            r.Columns.Add(new ReportColumn("Полка", 9));
            r.Columns.Add(new ReportColumn("Остаток", 12, true));
            r.Columns.Add(new ReportColumn("Минимум", 12, true));
            r.Columns.Add(new ReportColumn("Пополнить на", 12, true));
            int n = 0;
            foreach (WarehouseDataSet.ProductsRow p in low)
                r.Rows.Add(new[] { (++n).ToString(), p.ProductName, p.UnitName, p.Shelf, Ui.Qty(p.Quantity),
                                   Ui.Qty(p.MinQuantity), Ui.Qty(StockCalculator.Shortage(p.Quantity, p.MinQuantity)) });
            r.Footer = n == 0 ? "Все товары в достаточном количестве" : "Наименований к пополнению: " + n;
            return r;
        }

        public static ReportData SupplierProducts(WarehouseDataSet.SuppliersRow supplier,
                                                  WarehouseDataSet.SupplierProductsDataTable items)
        {
            ReportData r = new ReportData { Title = "Товары, поставляемые поставщиком" };
            r.HeaderLines.Add("Поставщик: " + supplier.CompanyName);
            r.HeaderLines.Add("Адрес: " + supplier.Address + ", телефон: " + supplier.Phone);
            r.Columns.Add(new ReportColumn("№", 6, true));
            r.Columns.Add(new ReportColumn("Наименование", 42));
            r.Columns.Add(new ReportColumn("Ед. изм.", 12));
            r.Columns.Add(new ReportColumn("Получено всего", 16, true));
            r.Columns.Add(new ReportColumn("Приходов", 10, true));
            r.Columns.Add(new ReportColumn("Последний приход", 14));
            int n = 0;
            foreach (WarehouseDataSet.SupplierProductsRow p in items)
                r.Rows.Add(new[] { (++n).ToString(), p.ProductName, p.UnitName, Ui.Qty(p.TotalQuantity),
                                   p.ReceiptCount.ToString(), p.LastDate.ToString("dd.MM.yyyy") });
            r.Footer = n == 0 ? "От поставщика ещё не было приходов" : "Наименований: " + n;
            return r;
        }

        public static ReportData ReceiptDocument(WarehouseDataSet.ReceiptListRow doc, WarehouseDataSet.ReceiptLinesDataTable lines)
        {
            ReportData r = new ReportData { Title = "Приход товара № " + doc.ReceiptId + " от " + doc.ReceiptDate.ToString("dd.MM.yyyy") };
            r.HeaderLines.Add("Поставщик: " + doc.CompanyName);
            r.HeaderLines.Add("Принял: " + doc.UserName);
            int n = 0;
            AddLineColumns(r);
            foreach (WarehouseDataSet.ReceiptLinesRow l in lines)
                r.Rows.Add(new[] { (++n).ToString(), l.ProductName, l.UnitName, l.Shelf, Ui.Qty(l.Quantity) });
            r.Footer = "Всего позиций: " + n;
            return r;
        }

        public static ReportData ShipmentDocument(WarehouseDataSet.ShipmentListRow doc, WarehouseDataSet.ShipmentLinesDataTable lines)
        {
            ReportData r = new ReportData { Title = "Расходная накладная № " + doc.ShipmentId + " от " + doc.ShipmentDate.ToString("dd.MM.yyyy") };
            r.HeaderLines.Add("Покупатель: " + doc.CompanyName);
            r.HeaderLines.Add("Отпустил: " + doc.UserName);
            int n = 0;
            AddLineColumns(r);
            foreach (WarehouseDataSet.ShipmentLinesRow l in lines)
                r.Rows.Add(new[] { (++n).ToString(), l.ProductName, l.UnitName, l.Shelf, Ui.Qty(l.Quantity) });
            r.Footer = "Всего позиций: " + n;
            return r;
        }

        private static void AddLineColumns(ReportData r)
        {
            r.Columns.Add(new ReportColumn("№", 6, true));
            r.Columns.Add(new ReportColumn("Наименование", 52));
            r.Columns.Add(new ReportColumn("Ед. изм.", 14));
            r.Columns.Add(new ReportColumn("Полка", 10));
            r.Columns.Add(new ReportColumn("Количество", 18, true));
        }
    }
}
