using System.Globalization;
using BDD.AI.Coupons.Domain.Exceptions;
using BDD.AI.Coupons.Domain.Factories;
using BDD.AI.Coupons.Domain.Models;
using BDD.AI.Coupons.Domain.Services;
using Reqnroll;

namespace BDD.AI.Coupons.Domain.Specs.Steps;

/// <summary>
/// ドメイン層の単体テストのステップ定義
/// </summary>
[Binding]
public sealed class DomainSteps : IDisposable
{
    private const string DateFormat = "yyyy-MM-dd";

    private const string DateTimeFormat = "yyyy-MM-dd HH:mm:ss";

    private readonly DiscountCalculationService _discountCalculationService;

    private readonly ICouponFactory _couponFactory;

    private string _couponCode = null!;

    private long _minimumPurchaseAmount;

    private long _maximumDiscountAmount;

    private DateOnly _expirationDate;

    private DateTime _now;

    private MembershipRank _membershipRank = null!;

    private Money _totalAmount = null!;

    private CouponApplicationResult _result = null!;

    private PointRate _pointRate = null!;

    private Coupon? _coupon;

    private Coupon? _comparedCoupon;

    private Cart? _cart;

    private Money? _money;

    private DiscountRate? _discountRate;

    private Points? _points;

    private bool? _canApply;

    private CultureInfo? _originalCulture;

    private DomainException? _domainException;

    /// <summary>
    /// ドメイン層の単体テストのステップ定義を生成する
    /// </summary>
    /// <param name="discountCalculationService">割引計算サービス</param>
    /// <param name="couponFactory">クーポンのファクトリ</param>
    public DomainSteps(DiscountCalculationService discountCalculationService, ICouponFactory couponFactory)
    {
        _discountCalculationService = discountCalculationService;
        _couponFactory = couponFactory;
    }

    /// <summary>
    /// 前提 クーポン {string} が存在する
    /// </summary>
    /// <param name="couponCode">券種コード</param>
    [Given("クーポン {string} が存在する")]
    public void CouponExists(string couponCode)
    {
        _couponCode = couponCode;
    }

    /// <summary>
    /// 前提 クーポン {string} の最低購入金額は {int} 円である
    /// </summary>
    /// <param name="couponCode">券種コード</param>
    /// <param name="minimumPurchaseAmount">最低購入金額（円）</param>
    [Given("クーポン {string} の最低購入金額は {int} 円である")]
    public void CouponHasMinimumPurchaseAmount(string couponCode, int minimumPurchaseAmount)
    {
        _minimumPurchaseAmount = minimumPurchaseAmount;
    }

    /// <summary>
    /// 前提 クーポン {string} の割引上限額は {int} 円である
    /// </summary>
    /// <param name="couponCode">券種コード</param>
    /// <param name="maximumDiscountAmount">割引上限額（円）</param>
    [Given("クーポン {string} の割引上限額は {int} 円である")]
    public void CouponHasMaximumDiscountAmount(string couponCode, int maximumDiscountAmount)
    {
        _maximumDiscountAmount = maximumDiscountAmount;
    }

    /// <summary>
    /// 前提 クーポン {string} の有効期限は {string} である
    /// </summary>
    /// <param name="couponCode">券種コード</param>
    /// <param name="expirationDate">有効期限</param>
    [Given("クーポン {string} の有効期限は {string} である")]
    public void CouponExpiresOn(string couponCode, string expirationDate)
    {
        _expirationDate = ParseDate(expirationDate);
    }

    /// <summary>
    /// 前提 ポイントは {int} ポイントを {int} 円として計算する
    /// </summary>
    /// <param name="points">ポイント数</param>
    /// <param name="yen">円</param>
    [Given("ポイントは {int} ポイントを {int} 円として計算する")]
    public void PointRateIs(int points, int yen)
    {
        _pointRate = new PointRate(points, yen);
    }

    /// <summary>
    /// 前提 現在日時は {string} である
    /// </summary>
    /// <param name="now">現在日時</param>
    [Given("現在日時は {string} である")]
    public void CurrentDateTimeIs(string now)
    {
        _now = DateTime.ParseExact(now, DateTimeFormat, CultureInfo.InvariantCulture);
    }

    /// <summary>
    /// 前提 会員ランクは {string} である
    /// </summary>
    /// <param name="membershipRank">会員ランクの名称</param>
    [Given("会員ランクは {string} である")]
    public void MembershipRankIs(string membershipRank)
    {
        _membershipRank = MembershipRank.Of(membershipRank);
    }

    /// <summary>
    /// 前提 カートの購入金額は {int} 円である
    /// </summary>
    /// <param name="totalAmount">購入金額（円）</param>
    [Given("カートの購入金額は {int} 円である")]
    public void CartTotalAmountIs(int totalAmount)
    {
        _totalAmount = new Money(totalAmount);
    }

    /// <summary>
    /// 前提 クーポン {string} を適用済みである
    /// </summary>
    /// <param name="couponCode">券種コード</param>
    [Given("クーポン {string} を適用済みである")]
    public void CouponIsAlreadyApplied(string couponCode)
    {
        _result = _discountCalculationService.Apply(GetCoupon(), GetCart(), _now);
    }

    /// <summary>
    /// 前提 券種コード {string}、最低購入金額 {int} 円、割引上限額 {int} 円、有効期限 {string} のクーポンがある
    /// </summary>
    /// <param name="couponCode">券種コード</param>
    /// <param name="minimumPurchaseAmount">最低購入金額（円）</param>
    /// <param name="maximumDiscountAmount">割引上限額（円）</param>
    /// <param name="expirationDate">有効期限</param>
    [Given("券種コード {string}、最低購入金額 {int} 円、割引上限額 {int} 円、有効期限 {string} のクーポンがある")]
    public void CouponWithAttributesExists(
        string couponCode,
        int minimumPurchaseAmount,
        int maximumDiscountAmount,
        string expirationDate)
    {
        _coupon = _couponFactory.Create(
            couponCode,
            minimumPurchaseAmount,
            maximumDiscountAmount,
            ParseDate(expirationDate));
    }

    /// <summary>
    /// もし クーポン {string} を適用する
    /// </summary>
    /// <param name="couponCode">券種コード</param>
    [When("クーポン {string} を適用する")]
    public void ApplyCoupon(string couponCode)
    {
        _result = _discountCalculationService.Apply(GetCoupon(), GetCart(), _now);
    }

    /// <summary>
    /// もし クーポン {string} を解除する
    /// </summary>
    /// <param name="couponCode">券種コード</param>
    [When("クーポン {string} を解除する")]
    public void CancelCoupon(string couponCode)
    {
        CaptureDomainException(() => GetCart().CancelCoupon(new CouponCode(couponCode)));
    }

    /// <summary>
    /// 前提・もし ポイントを {int} ポイント利用する
    /// </summary>
    /// <param name="points">利用ポイント</param>
    [Given("ポイントを {int} ポイント利用する")]
    [When("ポイントを {int} ポイント利用する")]
    public void UsePoints(int points)
    {
        CaptureDomainException(() => GetCart().UsePoints(new Points(points), _pointRate));
    }

    /// <summary>
    /// もし 支払金額を求める
    /// </summary>
    [When("支払金額を求める")]
    public void CalculatePaymentAmount()
    {
        CaptureDomainException(() => _money = GetCart().PaymentAmount);
    }

    /// <summary>
    /// もし 券種コード {string}、最低購入金額 {int} 円、割引上限額 {int} 円、有効期限 {string} のクーポンを構築する
    /// </summary>
    /// <param name="couponCode">券種コード</param>
    /// <param name="minimumPurchaseAmount">最低購入金額（円）</param>
    /// <param name="maximumDiscountAmount">割引上限額（円）</param>
    /// <param name="expirationDate">有効期限</param>
    [When("券種コード {string}、最低購入金額 {int} 円、割引上限額 {int} 円、有効期限 {string} のクーポンを構築する")]
    public void CreateCoupon(
        string couponCode,
        int minimumPurchaseAmount,
        int maximumDiscountAmount,
        string expirationDate)
    {
        CaptureDomainException(() => _coupon = _couponFactory.Create(
            couponCode,
            minimumPurchaseAmount,
            maximumDiscountAmount,
            ParseDate(expirationDate)));
    }

    /// <summary>
    /// もし 券種コード {string}、最低購入金額 {int} 円、割引上限額 {int} 円、有効期限 {string} のクーポンと比較する
    /// </summary>
    /// <param name="couponCode">券種コード</param>
    /// <param name="minimumPurchaseAmount">最低購入金額（円）</param>
    /// <param name="maximumDiscountAmount">割引上限額（円）</param>
    /// <param name="expirationDate">有効期限</param>
    [When("券種コード {string}、最低購入金額 {int} 円、割引上限額 {int} 円、有効期限 {string} のクーポンと比較する")]
    public void CompareWithCoupon(
        string couponCode,
        int minimumPurchaseAmount,
        int maximumDiscountAmount,
        string expirationDate)
    {
        _comparedCoupon = _couponFactory.Create(
            couponCode,
            minimumPurchaseAmount,
            maximumDiscountAmount,
            ParseDate(expirationDate));
    }

    /// <summary>
    /// もし {int} 円の金額を生成する
    /// </summary>
    /// <param name="amount">金額（円）</param>
    [When("{int} 円の金額を生成する")]
    public void CreateMoney(int amount)
    {
        CaptureDomainException(() => _money = new Money(amount));
    }

    /// <summary>
    /// もし {int} 円から {int} 円を減算する
    /// </summary>
    /// <param name="amount">金額（円）</param>
    /// <param name="other">差し引く金額（円）</param>
    [When("{int} 円から {int} 円を減算する")]
    public void SubtractMoney(int amount, int other)
    {
        CaptureDomainException(() => _money = new Money(amount).Subtract(new Money(other)));
    }

    /// <summary>
    /// もし {int} パーセントの割引率を生成する
    /// </summary>
    /// <param name="percent">割引率（パーセント）</param>
    [When("{int} パーセントの割引率を生成する")]
    public void CreateDiscountRate(int percent)
    {
        CaptureDomainException(() => _discountRate = new DiscountRate(percent));
    }

    /// <summary>
    /// もし 名称 {string} から会員ランクを得る
    /// </summary>
    /// <param name="displayName">会員ランクの名称</param>
    [When("名称 {string} から会員ランクを得る")]
    public void GetMembershipRank(string displayName)
    {
        CaptureDomainException(() => _membershipRank = MembershipRank.Of(displayName));
    }

    /// <summary>
    /// もし {int} ポイントのポイント数を生成する
    /// </summary>
    /// <param name="points">ポイント数</param>
    [When("{int} ポイントのポイント数を生成する")]
    public void CreatePoints(int points)
    {
        CaptureDomainException(() => _points = new Points(points));
    }

    /// <summary>
    /// もし {int} ポイントを {int} 円とする換算を生成する
    /// </summary>
    /// <param name="points">ポイント数</param>
    /// <param name="yen">円</param>
    [When("{int} ポイントを {int} 円とする換算を生成する")]
    public void CreatePointRate(int points, int yen)
    {
        CaptureDomainException(() => _pointRate = new PointRate(points, yen));
    }

    /// <summary>
    /// もし {int} ポイントを金額に換算する
    /// </summary>
    /// <param name="points">ポイント数</param>
    [When("{int} ポイントを金額に換算する")]
    public void ConvertPointsToMoney(int points)
    {
        _money = _pointRate.ToMoney(new Points(points));
    }

    /// <summary>
    /// ならば 業務ルール違反となる
    /// </summary>
    [Then("業務ルール違反となる")]
    public void DomainExceptionIsThrown()
    {
        Assert.IsNotNull(_domainException);
    }

    /// <summary>
    /// ならば クーポンの適用は成功する
    /// </summary>
    [Then("クーポンの適用は成功する")]
    public void CouponApplicationSucceeds()
    {
        Assert.IsTrue(_result.Successful);
    }

    /// <summary>
    /// ならば クーポンの適用は失敗する
    /// </summary>
    [Then("クーポンの適用は失敗する")]
    public void CouponApplicationFails()
    {
        Assert.IsFalse(_result.Successful);
    }

    /// <summary>
    /// ならば エラーメッセージ {string} が表示される
    /// </summary>
    /// <param name="errorMessage">エラーメッセージ</param>
    [Then("エラーメッセージ {string} が表示される")]
    public void ErrorMessageIsShown(string errorMessage)
    {
        Assert.AreEqual(errorMessage, _result.ErrorMessage);
    }

    /// <summary>
    /// ならば 割引額は {int} 円である
    /// </summary>
    /// <param name="discountAmount">割引額（円）</param>
    [Then("割引額は {int} 円である")]
    public void DiscountAmountIs(int discountAmount)
    {
        Assert.AreEqual(new Money(discountAmount), GetCart().DiscountAmount);
    }

    /// <summary>
    /// 前提・ならば 支払金額は {int} 円である
    /// </summary>
    /// <param name="paymentAmount">支払金額（円）</param>
    [Given("支払金額は {int} 円である")]
    [Then("支払金額は {int} 円である")]
    public void PaymentAmountIs(int paymentAmount)
    {
        Assert.AreEqual(new Money(paymentAmount), GetCart().PaymentAmount);
    }

    /// <summary>
    /// ならば 適用結果の支払金額は {int} 円である
    /// </summary>
    /// <param name="paymentAmount">支払金額（円）</param>
    [Then("適用結果の支払金額は {int} 円である")]
    public void ResultPaymentAmountIs(int paymentAmount)
    {
        Assert.AreEqual(new Money(paymentAmount), _result.PaymentAmount);
    }

    /// <summary>
    /// ならば 割引上限が適用される
    /// </summary>
    [Then("割引上限が適用される")]
    public void MaximumDiscountIsApplied()
    {
        Assert.IsTrue(_result.MaximumDiscountApplied);
    }

    /// <summary>
    /// ならば 割引上限は適用されない
    /// </summary>
    [Then("割引上限は適用されない")]
    public void MaximumDiscountIsNotApplied()
    {
        Assert.IsFalse(_result.MaximumDiscountApplied);
    }

    /// <summary>
    /// ならば 利用ポイントは {int} ポイントである
    /// </summary>
    /// <param name="usedPoints">利用ポイント</param>
    [Then("利用ポイントは {int} ポイントである")]
    public void UsedPointsIs(int usedPoints)
    {
        Assert.AreEqual(new Points(usedPoints), GetCart().UsedPoints);
    }

    /// <summary>
    /// ならば 券種コードは {string} である
    /// </summary>
    /// <param name="couponCode">券種コード</param>
    [Then("券種コードは {string} である")]
    public void CouponCodeIs(string couponCode)
    {
        Assert.AreEqual(new CouponCode(couponCode), _coupon?.CouponCode);
    }

    /// <summary>
    /// ならば 最低購入金額は {int} 円である
    /// </summary>
    /// <param name="minimumPurchaseAmount">最低購入金額（円）</param>
    [Then("最低購入金額は {int} 円である")]
    public void MinimumPurchaseAmountIs(int minimumPurchaseAmount)
    {
        Assert.AreEqual(new Money(minimumPurchaseAmount), _coupon?.MinimumPurchaseAmount);
    }

    /// <summary>
    /// ならば 割引上限額は {int} 円である
    /// </summary>
    /// <param name="maximumDiscountAmount">割引上限額（円）</param>
    [Then("割引上限額は {int} 円である")]
    public void MaximumDiscountAmountIs(int maximumDiscountAmount)
    {
        Assert.AreEqual(new Money(maximumDiscountAmount), _coupon?.MaximumDiscountAmount);
    }

    /// <summary>
    /// ならば 有効期限は {string} である
    /// </summary>
    /// <param name="expirationDate">有効期限</param>
    [Then("有効期限は {string} である")]
    public void ExpirationDateIs(string expirationDate)
    {
        Assert.AreEqual(new ExpirationDate(ParseDate(expirationDate)), _coupon?.ExpirationDate);
    }

    /// <summary>
    /// ならば 同一のクーポンである
    /// </summary>
    [Then("同一のクーポンである")]
    public void CouponsAreSame()
    {
        Assert.AreEqual(_coupon, _comparedCoupon);
        Assert.AreEqual(_coupon?.GetHashCode(), _comparedCoupon?.GetHashCode());
    }

    /// <summary>
    /// ならば 異なるクーポンである
    /// </summary>
    [Then("異なるクーポンである")]
    public void CouponsAreDifferent()
    {
        Assert.AreNotEqual(_coupon, _comparedCoupon);
    }

    /// <summary>
    /// ならば 金額は {int} 円である
    /// </summary>
    /// <param name="amount">金額（円）</param>
    [Then("金額は {int} 円である")]
    public void AmountIs(int amount)
    {
        Assert.AreEqual(new Money(amount), _money);
    }

    /// <summary>
    /// ならば 割引率は {int} パーセントである
    /// </summary>
    /// <param name="percent">割引率（パーセント）</param>
    [Then("割引率は {int} パーセントである")]
    public void DiscountRateIs(int percent)
    {
        Assert.AreEqual(new DiscountRate(percent), _discountRate);
    }

    /// <summary>
    /// ならば ポイント数は {int} ポイントである
    /// </summary>
    /// <param name="points">ポイント数</param>
    [Then("ポイント数は {int} ポイントである")]
    public void PointsIs(int points)
    {
        Assert.AreEqual(new Points(points), _points);
    }

    /// <summary>
    /// ならば 換算は {int} ポイントを {int} 円とする
    /// </summary>
    /// <param name="points">ポイント数</param>
    /// <param name="yen">円</param>
    [Then("換算は {int} ポイントを {int} 円とする")]
    public void CreatedPointRateIs(int points, int yen)
    {
        Assert.AreEqual(new PointRate(points, yen), _pointRate);
    }

    /// <summary>
    /// ならば 換算した金額は {int} 円である
    /// </summary>
    /// <param name="amount">金額（円）</param>
    [Then("換算した金額は {int} 円である")]
    public void ConvertedAmountIs(int amount)
    {
        Assert.AreEqual(new Money(amount), _money);
    }

    /// <summary>
    /// 前提 既定のカルチャは {string} である
    /// </summary>
    /// <param name="cultureName">カルチャの名前</param>
    [Given("既定のカルチャは {string} である")]
    public void DefaultCultureIs(string cultureName)
    {
        _originalCulture ??= CultureInfo.CurrentCulture;
        CultureInfo.CurrentCulture = CultureInfo.GetCultureInfo(cultureName);
    }

    /// <summary>
    /// もし クーポン {string} が使えるかを判定する
    /// </summary>
    /// <param name="couponCode">券種コード</param>
    [When("クーポン {string} が使えるかを判定する")]
    public void CheckCouponCanBeApplied(string couponCode)
    {
        _canApply = _discountCalculationService.CanApply(GetCoupon(), GetCart(), _now);
    }

    /// <summary>
    /// ならば クーポンは使える
    /// </summary>
    [Then("クーポンは使える")]
    public void CouponCanBeApplied()
    {
        Assert.IsTrue(_canApply);
    }

    /// <summary>
    /// ならば クーポンは使えない
    /// </summary>
    [Then("クーポンは使えない")]
    public void CouponCannotBeApplied()
    {
        Assert.IsFalse(_canApply);
    }

    /// <summary>
    /// シナリオの終了時に、変更した既定のカルチャを元に戻す
    /// </summary>
    public void Dispose()
    {
        if (_originalCulture is not null)
        {
            CultureInfo.CurrentCulture = _originalCulture;
        }
    }

    private static DateOnly ParseDate(string date)
    {
        return DateOnly.ParseExact(date, DateFormat, CultureInfo.InvariantCulture);
    }

    // 前提の中でクーポンの適用やポイントの利用を行うシナリオがあるため、最初に必要になった時点で生成する。
    private Coupon GetCoupon()
    {
        return _coupon ??= _couponFactory.Create(
            _couponCode,
            _minimumPurchaseAmount,
            _maximumDiscountAmount,
            _expirationDate);
    }

    private Cart GetCart()
    {
        return _cart ??= new Cart(_totalAmount, _membershipRank);
    }

    // 前提で起きた業務ルール違反を、確認の対象の操作によるものと取り違えないよう、先に起きていないことを確かめる。
    private void CaptureDomainException(Action operation)
    {
        Assert.IsNull(_domainException);
        try
        {
            operation();
        }
        catch (DomainException exception)
        {
            _domainException = exception;
        }
    }
}
