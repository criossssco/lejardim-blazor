namespace lejardim_blazor.Models;

public class Coupon
{
    public int Id { get; set; }
    public string Code { get; set; } = null!;
    public string Description { get; set; } = null!;
    public decimal DiscountPercentage { get; set; }
    public decimal DiscountAmount { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.Now;
    public DateTime? ExpiresAt { get; set; }
    public bool IsActive { get; set; } = true;
    public int MaxUses { get; set; }
    public int CurrentUses { get; set; } = 0;
    public decimal MinimumPurchaseAmount { get; set; } = 0;

    // Foreign key
    public int? CreatedByUserId { get; set; }
    public User? CreatedByUser { get; set; }

    // Relationships
    public ICollection<CouponUsage> CouponUsages { get; set; } = new List<CouponUsage>();
}
