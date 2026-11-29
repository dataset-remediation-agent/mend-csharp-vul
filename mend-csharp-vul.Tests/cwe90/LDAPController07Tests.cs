using mend_csharp_vul.cwe90;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Http.Internal;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Primitives;
using Moq;
using Novell.Directory.Ldap;

namespace mend_csharp_vul.Tests.cwe90
{
    [TestFixture]
    public class LdapController07Tests
    {
        private LdapController07 _controller;
        private Mock<ILdapWrapper7> _mockLdapWrapper;
        private Mock<ILdapSearchResults> _mockLdapResults;

        [SetUp]
        public void Setup()
        {
            _mockLdapWrapper = new Mock<ILdapWrapper7>();
            _mockLdapResults = new Mock<ILdapSearchResults>();

            _mockLdapWrapper
                .Setup(l => l.Search(It.IsAny<string>(), It.IsAny<int>(), It.IsAny<string>(), null, false))
                .Returns(_mockLdapResults.Object);

            var ldapSetup = new LdapSetup7(_mockLdapWrapper.Object);
            _controller = new LdapController07(ldapSetup);
        }

        private DefaultHttpContext CreateMockHttpContext(Dictionary<string, StringValues> queryParams)
        {
            var context = new DefaultHttpContext();
            context.Request.Query = new QueryCollection(queryParams);
            return context;
        }

        [Test]
        public void TestLdap07_ValidRequest_ReturnsOk()
        {
            _controller.ControllerContext = new ControllerContext { HttpContext = CreateMockHttpContext(new Dictionary<string, StringValues>
            {
                { "username", "user1" },
                { "cd", "cd1" }
            })};

            var result = _controller.Search1();

            Assert.NotNull(result);
            var actualResult = result.Result as OkObjectResult;
            Assert.NotNull(actualResult);
            Assert.That(actualResult.Value, Is.EqualTo(_mockLdapResults.Object));
        }

        [Test]
        public void TestLdap07_MissingUsernameOrCd_ReturnsBadRequest()
        {
            _controller.ControllerContext = new ControllerContext { HttpContext = CreateMockHttpContext(new Dictionary<string, StringValues>
            {
                { "cd", "cd1" }  
            })};

            var result = _controller.Search1();

            Assert.NotNull(result);
            Assert.IsInstanceOf<BadRequestObjectResult>(result.Result);
        }

        [Test]
        public void TestLdap07_LdapInjection_ReturnsResultsOrFails()
        {
            _controller.ControllerContext = new ControllerContext { HttpContext = CreateMockHttpContext(new Dictionary<string, StringValues>
            {
                { "username", "*)(|(objectClass=*))" },  
                { "cd", "cd1" }
            })};

            var result = _controller.Search1();

            Assert.NotNull(result);
            var actualResult = result.Result as OkObjectResult;
            Assert.NotNull(actualResult);
        }
    }
}
