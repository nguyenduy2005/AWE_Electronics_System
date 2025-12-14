using System;
using Xunit;
using AWE.BLL;

/// <summary>
/// Unit tests for ProductBLL class applying Equivalence Partitioning and Boundary Value Analysis.
/// Test Plan: Validates product creation, validation methods, and discount calculation logic.
/// </summary>
public class ProductBLLTests
{
    private readonly ProductBLL _bll;

    public ProductBLLTests()
    {
        _bll = new ProductBLL();
    }

    #region AddNewProduct Tests - Equivalence Partitioning

    /// <summary>
    /// EP: Valid partition - All valid inputs
    /// </summary>
    [Fact]
    public void AddNewProduct_ValidData_ReturnsSuccess()
    {
        string res = _bll.AddNewProduct("TestProduct", 100.5m, 10);
        Assert.StartsWith("Success", res);
    }

    /// <summary>
    /// EP: Invalid partition - Empty name
    /// </summary>
    [Theory]
    [InlineData("", 1.0, 1)]
    [InlineData("   ", 1.0, 1)]
    public void AddNewProduct_EmptyName_ReturnsError(string name, decimal price, int stock)
    {
        string res = _bll.AddNewProduct(name, price, stock);
        Assert.StartsWith("Error", res);
    }

    /// <summary>
    /// EP: Invalid partition - Null name
    /// </summary>
    [Fact]
    public void AddNewProduct_NullName_ReturnsError()
    {
        string res = _bll.AddNewProduct(null!, 1.0m, 1);
        Assert.StartsWith("Error", res);
    }

    /// <summary>
    /// EP: Invalid partition - Zero or negative price
    /// </summary>
    [Theory]
    [InlineData("Name", 0.0, 1)]
    [InlineData("Name", -1.0, 1)]
    [InlineData("Name", -100.5, 1)]
    public void AddNewProduct_InvalidPrice_ReturnsError(string name, decimal price, int stock)
    {
        string res = _bll.AddNewProduct(name, price, stock);
        Assert.StartsWith("Error", res);
    }

    /// <summary>
    /// EP: Invalid partition - Negative stock
    /// </summary>
    [Fact]
    public void AddNewProduct_NegativeStock_ReturnsError()
    {
        string res = _bll.AddNewProduct("Product", 10.0m, -1);
        Assert.StartsWith("Error", res);
    }

    #endregion

    #region ValidateProductName Tests

    [Fact]
    public void ValidateProductName_ValidName_ReturnsTrue()
    {
        Assert.True(_bll.ValidateProductName("Valid Product"));
    }

    [Theory]
    [InlineData("")]
    [InlineData("   ")]
    public void ValidateProductName_EmptyName_ReturnsFalse(string name)
    {
        Assert.False(_bll.ValidateProductName(name));
    }

    [Fact]
    public void ValidateProductName_NullName_ReturnsFalse()
    {
        Assert.False(_bll.ValidateProductName(null!));
    }

    #endregion

    #region ValidatePrice Tests - Boundary Value Analysis

    /// <summary>
    /// BVA: Lower boundary - Just above minimum (0.01)
    /// </summary>
    [Fact]
    public void ValidatePrice_MinimumValid_ReturnsTrue()
    {
        Assert.True(_bll.ValidatePrice(0.01m));
    }

    /// <summary>
    /// BVA: Lower boundary - At zero (invalid)
    /// </summary>
    [Fact]
    public void ValidatePrice_Zero_ReturnsFalse()
    {
        Assert.False(_bll.ValidatePrice(0m));
    }

    /// <summary>
    /// BVA: Lower boundary - Negative (invalid)
    /// </summary>
    [Fact]
    public void ValidatePrice_Negative_ReturnsFalse()
    {
        Assert.False(_bll.ValidatePrice(-1m));
    }

    /// <summary>
    /// BVA: Upper boundary - At maximum (999999.99)
    /// </summary>
    [Fact]
    public void ValidatePrice_Maximum_ReturnsTrue()
    {
        Assert.True(_bll.ValidatePrice(999999.99m));
    }

    /// <summary>
    /// BVA: Upper boundary - Above maximum (invalid)
    /// </summary>
    [Fact]
    public void ValidatePrice_AboveMaximum_ReturnsFalse()
    {
        Assert.False(_bll.ValidatePrice(1000000m));
    }

    /// <summary>
    /// BVA: Normal value within range
    /// </summary>
    [Fact]
    public void ValidatePrice_NormalValue_ReturnsTrue()
    {
        Assert.True(_bll.ValidatePrice(150.50m));
    }

    #endregion

    #region ValidateQuantity Tests - Boundary Value Analysis

    /// <summary>
    /// BVA: Lower boundary - At minimum (0)
    /// </summary>
    [Fact]
    public void ValidateQuantity_Zero_ReturnsTrue()
    {
        Assert.True(_bll.ValidateQuantity(0));
    }

    /// <summary>
    /// BVA: Lower boundary - Below minimum (invalid)
    /// </summary>
    [Fact]
    public void ValidateQuantity_Negative_ReturnsFalse()
    {
        Assert.False(_bll.ValidateQuantity(-1));
    }

    /// <summary>
    /// BVA: Upper boundary - At maximum (100000)
    /// </summary>
    [Fact]
    public void ValidateQuantity_Maximum_ReturnsTrue()
    {
        Assert.True(_bll.ValidateQuantity(100000));
    }

    /// <summary>
    /// BVA: Upper boundary - Above maximum (invalid)
    /// </summary>
    [Fact]
    public void ValidateQuantity_AboveMaximum_ReturnsFalse()
    {
        Assert.False(_bll.ValidateQuantity(100001));
    }

    /// <summary>
    /// BVA: Normal value within range
    /// </summary>
    [Fact]
    public void ValidateQuantity_NormalValue_ReturnsTrue()
    {
        Assert.True(_bll.ValidateQuantity(50));
    }

    #endregion

    #region CalculateTotalWithDiscount Tests - Equivalence Partitioning

    /// <summary>
    /// EP: No discount partition (quantity < 50)
    /// </summary>
    [Fact]
    public void CalculateTotalWithDiscount_NoDiscount_ReturnsFullPrice()
    {
        decimal result = _bll.CalculateTotalWithDiscount(10, 100m);
        Assert.Equal(1000m, result);
    }

    /// <summary>
    /// EP: 5% discount partition (50 <= quantity < 100)
    /// BVA: Lower boundary of 5% discount
    /// </summary>
    [Fact]
    public void CalculateTotalWithDiscount_5Percent_AtBoundary()
    {
        decimal result = _bll.CalculateTotalWithDiscount(50, 100m);
        Assert.Equal(4750m, result); // 5000 * 0.95
    }

    /// <summary>
    /// EP: 10% discount partition (quantity >= 100)
    /// BVA: Lower boundary of 10% discount
    /// </summary>
    [Fact]
    public void CalculateTotalWithDiscount_10Percent_AtBoundary()
    {
        decimal result = _bll.CalculateTotalWithDiscount(100, 100m);
        Assert.Equal(9000m, result); // 10000 * 0.9
    }

    /// <summary>
    /// EP: 10% discount partition - Large quantity
    /// </summary>
    [Fact]
    public void CalculateTotalWithDiscount_10Percent_LargeQuantity()
    {
        decimal result = _bll.CalculateTotalWithDiscount(200, 50m);
        Assert.Equal(9000m, result); // 10000 * 0.9
    }

    /// <summary>
    /// BVA: Edge case - Just below 5% discount threshold
    /// </summary>
    [Fact]
    public void CalculateTotalWithDiscount_JustBelowDiscount()
    {
        decimal result = _bll.CalculateTotalWithDiscount(49, 100m);
        Assert.Equal(4900m, result); // No discount
    }

    /// <summary>
    /// BVA: Edge case - Just below 10% discount threshold
    /// </summary>
    [Fact]
    public void CalculateTotalWithDiscount_JustBelow10Percent()
    {
        decimal result = _bll.CalculateTotalWithDiscount(99, 100m);
        Assert.Equal(9405m, result); // 9900 * 0.95
    }

    #endregion
}
