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
    public class LdapController06Tests
    {
        private LdapController06 _controller;
        private Mock<ILdapWrapper6> _mockLdapWrapper;
        private Mock<ILdapSearchResults> _mockLdapResults;

        [SetUp]
        public void Setup()
        {
            _mockLdapWrapper = new Mock<ILdapWrapper6>();
            _mockLdapResults = new Mock<ILdapSearchResults>();

            _mockLdapWrapper
                .Setup(l => l.Search(It.IsAny<string>(), It.IsAny<int>(), It.IsAny<string>(), null, false))
                .Returns(_mockLdapResults.Object);

            var ldapSetup = new LdapSetup6(_mockLdapWrapper.Object);
            _controller = new LdapController06(ldapSetup);
            _controller.ControllerContext = new ControllerContext { HttpContext = CreateMockHttpContext() };
        }

        private DefaultHttpContext CreateMockHttpContext()
        {
            var context = new DefaultHttpContext();
            var queryDict = new Dictionary<string, StringValues>
            {
                { "username", "user1" },
                { "cd", "cd1" }
            };
            context.Request.Query = new QueryCollection(queryDict);
            return context;
        }

        [Test]
        public void TestLdap06_ValidRequest_ReturnsOk()
        {
            var result = _controller.Search1();

            Assert.NotNull(result);
            var actualResult = result.Result as OkObjectResult;
            Assert.NotNull(actualResult);
            Assert.That(actualResult.Value, Is.EqualTo(_mockLdapResults.Object));
        }

        [Test]
        public void TestLdap06_MissingUsername_ReturnsBadRequest()
        {
            var context = new DefaultHttpContext();
            var queryDict = new Dictionary<string, StringValues>
            {
                { "cd", "cd1" }
            };
            context.Request.Query = new QueryCollection(queryDict);
            _controller.ControllerContext = new ControllerContext { HttpContext = context };

            var result = _controller.Search1();

            Assert.NotNull(result);
            Assert.IsInstanceOf<BadRequestObjectResult>(result.Result);
        }

        [Test]
public void TestLdap06_LdapInjection_ReturnsResultsOrFails()
{
    var context = new DefaultHttpContext();
    var queryDict = new Dictionary<string, StringValues>
    {
        { "username", ")(|(objectClass=))" },  
        { "cd", "cd1" }
    };
    context.Request.Query = new QueryCollection(queryDict);
    _controller.ControllerContext = new ControllerContext { HttpContext = context };

    var result = _controller.Search1();

    Assert.NotNull(result);

    var actualResult = result.Result as OkObjectResult;
    Assert.NotNull(actualResult);
}

        [Test]
        public void TestLdap06_MissingCd_ReturnsBadRequest()
        {
            var context = new DefaultHttpContext();
            var queryDict = new Dictionary<string, StringValues>
            {
                { "username", "user1" }
            };
            context.Request.Query = new QueryCollection(queryDict);
            _controller.ControllerContext = new ControllerContext { HttpContext = context };

            var result = _controller.Search1();

            Assert.NotNull(result);
            Assert.IsInstanceOf<BadRequestObjectResult>(result.Result);
        }
    }
}
