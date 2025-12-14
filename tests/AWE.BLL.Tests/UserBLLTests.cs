using Xunit;
using AWE.BLL;

/// <summary>
/// Unit tests for UserBLL class.
/// Tests login validation and user creation logic.
/// </summary>
public class UserBLLTests
{
    private readonly UserBLL _bll;

    public UserBLLTests()
    {
        _bll = new UserBLL();
    }

    #region ValidateLogin Tests

    /// <summary>
    /// EP: Invalid partition - Empty username
    /// </summary>
    [Theory]
    [InlineData("", "password")]
    public void ValidateLogin_EmptyUsername_ReturnsFalse(string username, string password)
    {
        Assert.False(_bll.ValidateLogin(username, password));
    }

    /// <summary>
    /// EP: Invalid partition - Null username
    /// </summary>
    [Fact]
    public void ValidateLogin_NullUsername_ReturnsFalse()
    {
        Assert.False(_bll.ValidateLogin(null!, "password"));
    }

    /// <summary>
    /// EP: Invalid partition - Empty password
    /// </summary>
    [Theory]
    [InlineData("username", "")]
    public void ValidateLogin_EmptyPassword_ReturnsFalse(string username, string password)
    {
        Assert.False(_bll.ValidateLogin(username, password));
    }

    /// <summary>
    /// EP: Invalid partition - Null password
    /// </summary>
    [Fact]
    public void ValidateLogin_NullPassword_ReturnsFalse()
    {
        Assert.False(_bll.ValidateLogin("username", null!));
    }

    /// <summary>
    /// EP: Invalid partition - Both empty
    /// </summary>
    [Fact]
    public void ValidateLogin_BothEmpty_ReturnsFalse()
    {
        Assert.False(_bll.ValidateLogin("", ""));
    }

    #endregion

    #region CreateUser Tests

    /// <summary>
    /// EP: Invalid partition - Empty username
    /// </summary>
    [Theory]
    [InlineData("", "password")]
    [InlineData("   ", "password")]
    public void CreateUser_EmptyUsername_ReturnsFalse(string username, string password)
    {
        Assert.False(_bll.CreateUser(username, password));
    }

    /// <summary>
    /// EP: Invalid partition - Null username
    /// </summary>
    [Fact]
    public void CreateUser_NullUsername_ReturnsFalse()
    {
        Assert.False(_bll.CreateUser(null!, "password"));
    }

    /// <summary>
    /// EP: Invalid partition - Empty password
    /// </summary>
    [Theory]
    [InlineData("username", "")]
    public void CreateUser_EmptyPassword_ReturnsFalse(string username, string password)
    {
        Assert.False(_bll.CreateUser(username, password));
    }

    /// <summary>
    /// EP: Invalid partition - Null password
    /// </summary>
    [Fact]
    public void CreateUser_NullPassword_ReturnsFalse()
    {
        Assert.False(_bll.CreateUser("username", null!));
    }

    #endregion

    #region UpdateUserPassword Tests

    /// <summary>
    /// EP: Invalid partition - Empty username
    /// </summary>
    [Theory]
    [InlineData("", "newpassword")]
    [InlineData("   ", "newpassword")]
    public void UpdateUserPassword_EmptyUsername_ReturnsFalse(string username, string password)
    {
        Assert.False(_bll.UpdateUserPassword(username, password));
    }

    /// <summary>
    /// EP: Invalid partition - Null username
    /// </summary>
    [Fact]
    public void UpdateUserPassword_NullUsername_ReturnsFalse()
    {
        Assert.False(_bll.UpdateUserPassword(null!, "newpassword"));
    }

    /// <summary>
    /// EP: Invalid partition - Empty new password
    /// </summary>
    [Theory]
    [InlineData("username", "")]
    public void UpdateUserPassword_EmptyPassword_ReturnsFalse(string username, string password)
    {
        Assert.False(_bll.UpdateUserPassword(username, password));
    }

    /// <summary>
    /// EP: Invalid partition - Null new password
    /// </summary>
    [Fact]
    public void UpdateUserPassword_NullPassword_ReturnsFalse()
    {
        Assert.False(_bll.UpdateUserPassword("username", null!));
    }

    #endregion
}
