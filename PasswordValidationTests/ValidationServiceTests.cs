using Microsoft.VisualStudio.TestTools.UnitTesting;

[TestClass]
public class ValidationServiceTests
{
    private IValidationService _service;

    [TestInitialize]
    public void Setup()
    {
        _service = new ValidationService();
    }

    [TestMethod]
    public void IsPasswordStrong_HappyPath_ReturnsTrue()
    {
        var password = "Strong123";
        var result = _service.IsPasswordStrong(password);
        Assert.IsTrue(result);
    }

    [TestMethod]
    public void IsPasswordStrong_TooShort_ReturnsFalse()
    {
        var password = "Ab1";
        var result = _service.IsPasswordStrong(password);
        Assert.IsFalse(result);
    }

    [TestMethod]
    public void IsPasswordStrong_NoNumber_ReturnsFalse()
    {
        var password = "Password";
        var result = _service.IsPasswordStrong(password);
        Assert.IsFalse(result);
    }

    [TestMethod]
    public void IsPasswordStrong_NullOrEmpty_ReturnsFalse()
    {
        Assert.IsFalse(_service.IsPasswordStrong(null));
        Assert.IsFalse(_service.IsPasswordStrong(""));
    }
}
