namespace lejardim_blazor.Models;

public class CouponUsage
{
    public int Id { get; set; }
    public int CouponId { get; set; }
    public Coupon Coupon { get; set; } = null!;
    public int CustomerId { get; set; }
    public Customer Customer { get; set; } = null!;
    public DateTime UsedAt { get; set; } = DateTime.Now;
    public decimal? DiscountApplied { get; set; }
    public decimal? TransactionAmount { get; set; }
    public string? TransactionReference { get; set; }
}
