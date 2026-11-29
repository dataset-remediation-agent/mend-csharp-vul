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
    public class LdapController03Tests
    {
        private LdapController03 _controller;
        private Mock<ILdapWrapper3> _mockLdapWrapper;
        private Mock<ILdapSearchResults> _mockLdapResults;

        [SetUp]
        public void Setup()
        {
            _mockLdapWrapper = new Mock<ILdapWrapper3>();
            _mockLdapResults = new Mock<ILdapSearchResults>();

            _mockLdapWrapper
                .Setup(l => l.Search(It.IsAny<string>(), It.IsAny<int>(), It.IsAny<string>(), null, false))
                .Returns(_mockLdapResults.Object);

            var ldapSetup = new LdapSetup3(_mockLdapWrapper.Object);
            _controller = new LdapController03(ldapSetup);
            _controller.ControllerContext = new ControllerContext { HttpContext = CreateMockHttpContext() };
        }

        private DefaultHttpContext CreateMockHttpContext(Dictionary<string, string>? queryParams = null)
        {
            var context = new DefaultHttpContext();
            var queryDict = new Dictionary<string, StringValues>();

            if (queryParams != null)
            {
                foreach (var param in queryParams)
                {
                    queryDict[param.Key] = param.Value;
                }
            }
            else
            {
                queryDict["username"] = "user1";
                queryDict["cd"] = "cd1";
            }

            context.Request.Query = new QueryCollection(queryDict);
            return context;
        }

        [Test]
        public void TestLdap03_ValidRequest_ReturnsOk()
        {
            var result = _controller.Search1();

            Assert.NotNull(result);

            var actualResult = result.Result as OkObjectResult;
            Assert.NotNull(actualResult);

            Assert.That(actualResult.Value, Is.EqualTo(_mockLdapResults.Object));

            _mockLdapWrapper.Verify(
                l => l.Search("OU=People,O=cd1", LdapConnection.ScopeSub, "(username=user1)", null, false),
                Times.Once);
        }

        [Test]
        public void TestLdap03_MissingUsername_ReturnsBadRequest()
        {
            _controller.ControllerContext = new ControllerContext { HttpContext = CreateMockHttpContext(new Dictionary<string, string> { { "cd", "cd1" } }) };

            var result = _controller.Search1();

            Assert.NotNull(result);
            Assert.IsInstanceOf<BadRequestObjectResult>(result.Result);
        }

        [Test]
        public void TestLdap03_LdapException_ReturnsServerError()
        {
            _mockLdapWrapper
                .Setup(l => l.Search(It.IsAny<string>(), It.IsAny<int>(), It.IsAny<string>(), null, false))
                .Throws(new LdapException());

            var result = _controller.Search1();

            Assert.NotNull(result);
            Assert.IsInstanceOf<ObjectResult>(result.Result);

            var objectResult = result.Result as ObjectResult;
            Assert.That(objectResult.StatusCode, Is.EqualTo(500));
            Assert.That(objectResult.Value, Is.EqualTo("LDAP Search Failed"));
        }
    }
}
