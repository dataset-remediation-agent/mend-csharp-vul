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
    public class LdapController05Tests
    {
        private LdapController05 _controller;
        private Mock<ILdapWrapper5> _mockLdapWrapper;
        private Mock<ILdapSearchResults> _mockLdapResults;

        [SetUp]
        public void Setup()
        {
            _mockLdapWrapper = new Mock<ILdapWrapper5>();
            _mockLdapResults = new Mock<ILdapSearchResults>();

            _mockLdapWrapper
                .Setup(l => l.Search(It.IsAny<string>(), It.IsAny<int>(), It.IsAny<string>(), null, false))
                .Returns(_mockLdapResults.Object);

            var ldapSetup = new LdapSetup5(_mockLdapWrapper.Object);
            _controller = new LdapController05(ldapSetup);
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
        public void TestLdap05_ValidRequest_ReturnsOk()
        {
            var result = _controller.Search1();

            Assert.NotNull(result);
            var actualResult = result.Result as OkObjectResult;
            Assert.NotNull(actualResult);
            Assert.That(actualResult.Value, Is.EqualTo(_mockLdapResults.Object));
        }

        [Test]
public void TestLdap05_MissingUsername_ReturnsBadRequest()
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
        public void TestLdap05_LdapException_ReturnsOkWithNull()
        {
            _mockLdapWrapper
                .Setup(l => l.Search(It.IsAny<string>(), It.IsAny<int>(), It.IsAny<string>(), null, false))
                .Throws(new LdapException());

            var result = _controller.Search1();

            Assert.NotNull(result);
            var actualResult = result.Result as OkObjectResult;
            Assert.NotNull(actualResult);
            Assert.That(actualResult.Value, Is.Null);
        }
    }
}
