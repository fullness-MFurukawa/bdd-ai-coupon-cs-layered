namespace BDD.AI.Coupons.Shared;

/// <summary>
/// アダプタ
/// ドメインオブジェクトと他層の DTO を相互に変換する。
/// </summary>
/// <typeparam name="TDomain">ドメインオブジェクト</typeparam>
/// <typeparam name="TDto">DTO</typeparam>
public interface IAdapter<TDomain, TDto>
    where TDomain : class
    where TDto : class
{
    /// <summary>
    /// ドメインオブジェクトを DTO に変換する。
    /// </summary>
    /// <param name="domain">ドメインオブジェクト</param>
    /// <returns>DTO</returns>
    TDto ToDto(TDomain domain);

    /// <summary>
    /// DTO をドメインオブジェクトに変換する。
    /// 実装クラスは、ファクトリを呼び出して集約を構築する。
    /// </summary>
    /// <param name="dto">DTO</param>
    /// <returns>ドメインオブジェクト</returns>
    TDomain ToDomain(TDto dto);
}
