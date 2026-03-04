namespace lejardim_blazor.Models;

public class User
{
    public int Id { get; set; }
    public string Username { get; set; } = null!;
    public string Email { get; set; } = null!;
    public string PasswordHash { get; set; } = null!;
    public string? FullName { get; set; }
    public UserRole Role { get; set; } = UserRole.Employee;
    public DateTime CreatedAt { get; set; } = DateTime.Now;
    public DateTime? LastLoginAt { get; set; }
    public bool IsActive { get; set; } = true;

    // Relationships
    public ICollection<Coupon> CreatedCoupons { get; set; } = new List<Coupon>();
}

public enum UserRole
{
    Admin = 0,
    Manager = 1,
    Employee = 2
}
