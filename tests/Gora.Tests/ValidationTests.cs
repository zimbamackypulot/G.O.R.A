using Gora.Core.Models;
using Xunit;

namespace Gora.Tests;

public class ValidationTests
{
    [Theory]
    [InlineData("juan.delacruz@gmail.com", true)]
    [InlineData("Juan+party@GMAIL.com", true)]
    [InlineData("", true)]
    [InlineData("juan@yahoo.com", false)]
    [InlineData("juan@gmail.con", false)]
    [InlineData("juan..cruz@gmail.com", false)]
    [InlineData("@gmail.com", false)]
    [InlineData("juan@gmail.com.example.com", false)]
    public void Gmail(string value, bool valid) => Assert.Equal(valid, new GmailAttribute().IsValid(value));

    [Theory]
    [InlineData("Ma. Peña-Santos", true)]
    [InlineData("D'Angelo Cruz", true)]
    [InlineData("http://spam.example", false)]
    [InlineData("<script>", false)]
    [InlineData("12345", false)]
    public void PersonName(string value, bool valid) => Assert.Equal(valid, new PersonNameAttribute().IsValid(value));
}
