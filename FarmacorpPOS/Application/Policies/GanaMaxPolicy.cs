namespace Application.Policies;

public class GanaMaxPolicy : IBusinessPolicy
{
    public decimal PriceMargin() => 0.80m;
    public decimal DiscountSingleCategory() => 0.10m;
    public int? MinStockAfterSale() => 10;
}
