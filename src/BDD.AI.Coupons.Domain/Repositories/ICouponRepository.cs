using BDD.AI.Coupons.Domain.Models;

namespace BDD.AI.Coupons.Domain.Repositories;

/// <summary>
/// クーポンのリポジトリ
/// クーポンを保存および取得する。
/// </summary>
public interface ICouponRepository
{
    /// <summary>
    /// クーポンを保存する。
    /// クーポンの現在の状態を保存する操作であり、同じ券種コードのクーポンが保存済みの場合は、
    /// 渡されたクーポンで置き換える。これは業務上の判断ではなく、クーポンの同一性が券種コードで
    /// 決まることに基づく、リポジトリの設計上の取り決めである。
    /// </summary>
    /// <param name="coupon">クーポン</param>
    /// <returns>保存の完了を表すタスク</returns>
    Task SaveAsync(Coupon coupon);

    /// <summary>
    /// 券種コードでクーポンを取得する。
    /// </summary>
    /// <param name="couponCode">券種コード</param>
    /// <returns>券種コードが一致するクーポン。該当するクーポンが無い場合は null</returns>
    Task<Coupon?> FindByCouponCodeAsync(CouponCode couponCode);
}
