using BDD.AI.Coupons.Domain.Factories;
using Reqnroll;
using Reqnroll.BoDi;

namespace BDD.AI.Coupons.Acceptance.Specs.Hooks;

/// <summary>
/// 依存関係の登録のフック
/// </summary>
[Binding]
public class DependencyRegistrationHooks
{
    private readonly IObjectContainer _objectContainer;

    /// <summary>
    /// 依存関係の登録のフックを生成する
    /// </summary>
    /// <param name="objectContainer">シナリオのコンテナ</param>
    public DependencyRegistrationHooks(IObjectContainer objectContainer)
    {
        _objectContainer = objectContainer;
    }

    /// <summary>
    /// インターフェースと実装クラスの対応を登録する
    /// </summary>
    [BeforeScenario]
    public void RegisterDependencies()
    {
        _objectContainer.RegisterTypeAs<CouponFactory, ICouponFactory>();
    }
}
