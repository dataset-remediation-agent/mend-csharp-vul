using mend_csharp_vul.cwe643;
using Microsoft.AspNetCore.Mvc;

namespace mend_csharp_vul.Tests.cwe643
{
    [TestFixture]
    public class XPathController08Tests
    {
        [Test]
        public void TestEvaluate_ValidPassword()
        {
            var controller = new XPathController08();
            string validPassword = "pass1"; 

            var result = controller.Evaluate(validPassword) as OkObjectResult;

            Assert.That(result, Is.Not.Null, "The result should not be null.");
            Assert.That(result.StatusCode, Is.EqualTo(200), "The status code should be 200 (OK).");
            Assert.That(result.Value.ToString(), Does.Contain("data = True"), "The result should indicate the user exists.");
        }
    }
}
