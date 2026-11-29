using mend_csharp_vul.cwe643;
using Microsoft.AspNetCore.Mvc;

namespace mend_csharp_vul.Tests.cwe643
{
    [TestFixture]
    public class XPathController07Tests
    {
        [Test]
        public void TestEvaluate_ValidPassword()
        {
            // Arrange
            var controller = new XPathController07();
            string validPassword = "pass1"; // Senha válida presente no XML

            // Act
            var result = controller.Evaluate(validPassword) as OkObjectResult;

            // Assert
            Assert.That(result, Is.Not.Null, "The result should not be null.");
            Assert.That(result.StatusCode, Is.EqualTo(200), "The status code should be 200 (OK).");
            Assert.That(result.Value.ToString(), Does.Contain("data = True"), "The result should indicate the user exists.");
        }
    }
}
