using lejardim_blazor.Models;
using Microsoft.EntityFrameworkCore;

namespace lejardim_blazor.Services;

public interface ICouponService
{
    Task<List<Coupon>> GetAllCouponsAsync();
    Task<Coupon?> GetCouponByIdAsync(int id);
    Task<Coupon?> GetCouponByCodeAsync(string code);
    Task<int> CreateCouponAsync(Coupon coupon);
    Task<bool> UpdateCouponAsync(Coupon coupon);
    Task<bool> DeleteCouponAsync(int id);
    Task<bool> ValidateCouponAsync(string code, string customerEmail, decimal purchaseAmount);
    Task<bool> UseCouponAsync(int couponId, int customerId, decimal? discountApplied = null, decimal? transactionAmount = null);
    Task<List<CouponUsage>> GetCouponUsageHistoryAsync(int couponId);
}

public class CouponService : ICouponService
{
    private readonly ApplicationDbContext _context;

    public CouponService(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<List<Coupon>> GetAllCouponsAsync()
    {
        return await _context.Coupons
            .Include(c => c.CreatedByUser)
            .Include(c => c.CouponUsages)
            .OrderByDescending(c => c.CreatedAt)
            .ToListAsync();
    }

    public async Task<Coupon?> GetCouponByIdAsync(int id)
    {
        return await _context.Coupons
            .Include(c => c.CreatedByUser)
            .Include(c => c.CouponUsages)
            .FirstOrDefaultAsync(c => c.Id == id);
    }

    public async Task<Coupon?> GetCouponByCodeAsync(string code)
    {
        return await _context.Coupons
            .Include(c => c.CouponUsages)
            .FirstOrDefaultAsync(c => c.Code == code.ToUpper());
    }

    public async Task<int> CreateCouponAsync(Coupon coupon)
    {
        coupon.Code = coupon.Code.ToUpper();
        coupon.CreatedAt = DateTime.Now;
        _context.Coupons.Add(coupon);
        await _context.SaveChangesAsync();
        return coupon.Id;
    }

    public async Task<bool> UpdateCouponAsync(Coupon coupon)
    {
        coupon.Code = coupon.Code.ToUpper();
        _context.Coupons.Update(coupon);
        await _context.SaveChangesAsync();
        return true;
    }

    public async Task<bool> DeleteCouponAsync(int id)
    {
        var coupon = await _context.Coupons.FindAsync(id);
        if (coupon == null) return false;

        _context.Coupons.Remove(coupon);
        await _context.SaveChangesAsync();
        return true;
    }

    public async Task<bool> ValidateCouponAsync(string code, string customerEmail, decimal purchaseAmount)
    {
        var coupon = await GetCouponByCodeAsync(code);

        if (coupon == null)
            return false;

        // Check if coupon is active
        if (!coupon.IsActive)
            return false;

        // Check if coupon has expired
        if (coupon.ExpiresAt.HasValue && coupon.ExpiresAt.Value < DateTime.Now)
            return false;

        // Check if coupon has reached max uses
        if (coupon.MaxUses > 0 && coupon.CurrentUses >= coupon.MaxUses)
            return false;

        // Check if purchase amount meets minimum requirement
        if (purchaseAmount < coupon.MinimumPurchaseAmount)
            return false;

        // Check if customer has already used this coupon
        var alreadyUsed = await _context.CouponUsages
            .Include(cu => cu.Customer)
            .AnyAsync(cu => cu.CouponId == coupon.Id && 
                          cu.Customer.Email == customerEmail);

        if (alreadyUsed)
            return false;

        return true;
    }

    public async Task<bool> UseCouponAsync(int couponId, int customerId, decimal? discountApplied = null, decimal? transactionAmount = null)
    {
        var coupon = await _context.Coupons.FindAsync(couponId);
        if (coupon == null) return false;

        var customer = await _context.Customers.FindAsync(customerId);
        if (customer == null) return false;

        var couponUsage = new CouponUsage
        {
            CouponId = couponId,
            CustomerId = customerId,
            UsedAt = DateTime.Now,
            DiscountApplied = discountApplied,
            TransactionAmount = transactionAmount
        };

        _context.CouponUsages.Add(couponUsage);

        // Increment usage counter
        coupon.CurrentUses++;

        _context.Coupons.Update(coupon);
        await _context.SaveChangesAsync();

        return true;
    }

    public async Task<List<CouponUsage>> GetCouponUsageHistoryAsync(int couponId)
    {
        return await _context.CouponUsages
            .Where(cu => cu.CouponId == couponId)
            .Include(cu => cu.Customer)
            .OrderByDescending(cu => cu.UsedAt)
            .ToListAsync();
    }
}
