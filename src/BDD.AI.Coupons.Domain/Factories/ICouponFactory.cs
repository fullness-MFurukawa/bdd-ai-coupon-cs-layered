using BDD.AI.Coupons.Domain.Exceptions;
using BDD.AI.Coupons.Domain.Models;

namespace BDD.AI.Coupons.Domain.Factories;

/// <summary>
/// クーポンのファクトリ
/// クーポンを構築する。
/// </summary>
public interface ICouponFactory
{
    /// <summary>
    /// クーポンを構築する。
    /// </summary>
    /// <param name="couponCode">券種コードの値</param>
    /// <param name="minimumPurchaseAmount">最低購入金額の値（円単位）</param>
    /// <param name="maximumDiscountAmount">割引上限額の値（円単位）</param>
    /// <param name="expirationDate">有効期限の日付</param>
    /// <returns>クーポン</returns>
    /// <exception cref="DomainException">最低購入金額または割引上限額が負の場合</exception>
    Coupon Create(
        string couponCode,
        long minimumPurchaseAmount,
        long maximumDiscountAmount,
        DateOnly expirationDate);
}
