using System.Collections.Generic;
using Xunit;
using AWE.BLL;

/// <summary>
/// Unit tests for DeliveryBLL class.
/// Tests validation methods for delivery creation.
/// </summary>
public class DeliveryBLLTests
{
    private readonly DeliveryBLL _bll;

    public DeliveryBLLTests()
    {
        _bll = new DeliveryBLL();
    }

    #region ValidateDeliveryNumber Tests

    /// <summary>
    /// Valid delivery number - normal case
    /// </summary>
    [Fact]
    public void ValidateDeliveryNumber_ValidNumber_ReturnsTrue()
    {
        Assert.True(_bll.ValidateDeliveryNumber("DEL-2024-001"));
    }

    /// <summary>
    /// EP: Invalid partition - Empty delivery number
    /// </summary>
    [Theory]
    [InlineData("")]
    [InlineData("   ")]
    public void ValidateDeliveryNumber_EmptyOrWhitespace_ReturnsFalse(string number)
    {
        Assert.False(_bll.ValidateDeliveryNumber(number));
    }

    /// <summary>
    /// EP: Invalid partition - Null delivery number
    /// </summary>
    [Fact]
    public void ValidateDeliveryNumber_Null_ReturnsFalse()
    {
        Assert.False(_bll.ValidateDeliveryNumber(null!));
    }

    /// <summary>
    /// BVA: Boundary test - Maximum length (50 characters)
    /// </summary>
    [Fact]
    public void ValidateDeliveryNumber_MaxLength_ReturnsTrue()
    {
        string maxLength = new string('A', 50);
        Assert.True(_bll.ValidateDeliveryNumber(maxLength));
    }

    /// <summary>
    /// BVA: Above maximum length (invalid)
    /// </summary>
    [Fact]
    public void ValidateDeliveryNumber_AboveMaxLength_ReturnsFalse()
    {
        string tooLong = new string('A', 51);
        Assert.False(_bll.ValidateDeliveryNumber(tooLong));
    }

    #endregion

    #region ValidateCustomerInfo Tests

    /// <summary>
    /// Valid customer info - both fields non-empty
    /// </summary>
    [Fact]
    public void ValidateCustomerInfo_ValidData_ReturnsTrue()
    {
        Assert.True(_bll.ValidateCustomerInfo("John Doe", "123 Main St"));
    }

    /// <summary>
    /// EP: Invalid partition - Empty customer name
    /// </summary>
    [Theory]
    [InlineData("", "123 Main St")]
    [InlineData("   ", "123 Main St")]
    public void ValidateCustomerInfo_EmptyName_ReturnsFalse(string name, string address)
    {
        Assert.False(_bll.ValidateCustomerInfo(name, address));
    }

    /// <summary>
    /// EP: Invalid partition - Null customer name
    /// </summary>
    [Fact]
    public void ValidateCustomerInfo_NullName_ReturnsFalse()
    {
        Assert.False(_bll.ValidateCustomerInfo(null!, "123 Main St"));
    }

    /// <summary>
    /// EP: Invalid partition - Empty address
    /// </summary>
    [Theory]
    [InlineData("John Doe", "")]
    [InlineData("John Doe", "   ")]
    public void ValidateCustomerInfo_EmptyAddress_ReturnsFalse(string name, string address)
    {
        Assert.False(_bll.ValidateCustomerInfo(name, address));
    }

    /// <summary>
    /// EP: Invalid partition - Null address
    /// </summary>
    [Fact]
    public void ValidateCustomerInfo_NullAddress_ReturnsFalse()
    {
        Assert.False(_bll.ValidateCustomerInfo("John Doe", null!));
    }

    /// <summary>
    /// EP: Invalid partition - Both fields invalid
    /// </summary>
    [Fact]
    public void ValidateCustomerInfo_BothInvalid_ReturnsFalse()
    {
        Assert.False(_bll.ValidateCustomerInfo("", ""));
    }

    #endregion

    #region CreateDeliveryWithItems Tests

    /// <summary>
    /// EP: Invalid partition - Null items list
    /// </summary>
    [Fact]
    public void CreateDeliveryWithItems_NullItems_ReturnsFalse()
    {
        bool result = _bll.CreateDeliveryWithItems("DEL-001", "Customer", "Address", null!);
        Assert.False(result);
    }

    /// <summary>
    /// EP: Invalid partition - Empty items list
    /// </summary>
    [Fact]
    public void CreateDeliveryWithItems_EmptyItems_ReturnsFalse()
    {
        var emptyList = new List<DeliveryItem>();
        bool result = _bll.CreateDeliveryWithItems("DEL-001", "Customer", "Address", emptyList);
        Assert.False(result);
    }

    #endregion
}
