using BDD.AI.Coupons.Domain.Models;

namespace BDD.AI.Coupons.Domain.Factories;

/// <summary>
/// クーポンのファクトリの実装
/// </summary>
public class CouponFactory : ICouponFactory
{
    /// <inheritdoc />
    public Coupon Create(
        string couponCode,
        long minimumPurchaseAmount,
        long maximumDiscountAmount,
        DateOnly expirationDate)
    {
        return new Coupon(
            new CouponCode(couponCode),
            new Money(minimumPurchaseAmount),
            new Money(maximumDiscountAmount),
            new ExpirationDate(expirationDate));
    }
}
