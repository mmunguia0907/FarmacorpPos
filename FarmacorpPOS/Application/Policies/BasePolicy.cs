namespace Application.Policies;

public class BasePolicy : IBusinessPolicy
{
    public decimal PriceMargin() => 0.50m;
    public decimal DiscountSingleCategory() => 0.30m;
    public int? MinStockAfterSale() => null;
}
