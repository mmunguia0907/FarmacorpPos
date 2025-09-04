namespace Application.Policies;

public interface IBusinessPolicy
{
    decimal PriceMargin();                // ej. 0.50m o 0.80m
    decimal DiscountSingleCategory();     // ej. 0.30m o 0.10m
    int? MinStockAfterSale();             // null o 10
}
