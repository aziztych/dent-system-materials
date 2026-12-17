namespace WarehouseApp
{
    // Позиция документа для проверки и расчёта (не зависит от формы и базы данных)
    public class DocumentLine
    {
        public int ProductId;          // 0 — товар не выбран
        public string ProductName;
        public string UnitName;
        public decimal Stock;          // количество на складе до проведения документа
        public decimal Quantity;       // количество в документе
    }
}
