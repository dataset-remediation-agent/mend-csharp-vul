using mend_csharp_vul.cwe643;
using Microsoft.AspNetCore.Mvc;

namespace mend_csharp_vul.Tests.cwe643
{
    [TestFixture]
    public class XPathController05Tests
    {
        [Test]
        public void TestEvaluate_ValidPass()
        {
            var controller = new XPathController05();
            string validPass = "pass1"; 

            var result = controller.Evaluate(validPass) as OkObjectResult;

            Assert.That(result, Is.Not.Null, "The result should not be null.");
            Assert.That(result.StatusCode, Is.EqualTo(200), "The status code should be 200 (OK).");
            Assert.That(result.Value.ToString(),Does.Contain("data = True"), "The returned result should indicate the user exists.");
        }
    }
}
