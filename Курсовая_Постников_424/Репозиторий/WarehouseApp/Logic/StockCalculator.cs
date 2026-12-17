using System;
using System.Collections.Generic;

namespace WarehouseApp
{
    // Проверка позиций прихода и расхода и пересчёт количества товара на складе
    public static class StockCalculator
    {
        // Единица, в которой допускается дробное количество (до 3 знаков после запятой)
        public const string WeightUnit = "кг";

        // Новое количество товара после проведения позиции:
        // приход: O' = O + q; расход: O' = O − q, где q ≤ O
        public static decimal NewStock(decimal stock, decimal quantity, bool shipment)
        {
            if (quantity <= 0)
                throw new ArgumentException("Количество должно быть больше нуля.");
            decimal result = shipment ? stock - quantity : stock + quantity;
            if (result < 0)
                throw new InvalidOperationException("Количество товара на складе не может стать отрицательным.");
            return result;
        }

        // Сколько нужно довезти до минимального остатка: max(0, Min − O)
        public static decimal Shortage(decimal stock, decimal minQuantity)
        {
            return minQuantity > stock ? minQuantity - stock : 0;
        }

        // Проверка позиций документа. Возвращает список ошибок (пустой — документ можно провести)
        public static List<string> CheckLines(IList<DocumentLine> lines, bool shipment)
        {
            List<string> errors = new List<string>();
            if (lines.Count == 0)
            {
                errors.Add("Добавьте в документ хотя бы одну позицию.");
                return errors;
            }

            HashSet<int> used = new HashSet<int>();
            for (int i = 0; i < lines.Count; i++)
            {
                DocumentLine line = lines[i];
                string where = "Строка " + (i + 1);
                if (line.ProductId <= 0)
                {
                    errors.Add(where + ": не выбран товар.");
                    continue;
                }
                where += " («" + line.ProductName + "»)";

                if (!used.Add(line.ProductId))
                    errors.Add(where + ": товар уже указан в документе, объедините строки.");

                if (line.Quantity <= 0)
                {
                    errors.Add(where + ": количество должно быть больше нуля.");
                    continue;
                }
                if (line.UnitName == WeightUnit)
                {
                    if (decimal.Round(line.Quantity, 3) != line.Quantity)
                        errors.Add(where + ": для килограммов допускается не более 3 знаков после запятой.");
                }
                else if (decimal.Truncate(line.Quantity) != line.Quantity)
                {
                    errors.Add(where + ": количество в единицах «" + line.UnitName + "» должно быть целым.");
                }

                if (shipment && line.Quantity > line.Stock)
                    errors.Add(where + ": недостаточно товара — требуется " + Ui.Qty(line.Quantity) +
                               ", на складе " + Ui.Qty(line.Stock) + " (ед. изм.: " + line.UnitName + ").");
            }
            return errors;
        }
    }
}
