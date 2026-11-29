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
    public class LdapController10Tests
    {
        private LdapController10 _controller;
        private Mock<ILdapWrapper10> _mockLdapWrapper;
        private Mock<ILdapSearchResults> _mockLdapResults;

        [SetUp]
        public void Setup()
        {
            _mockLdapWrapper = new Mock<ILdapWrapper10>();
            _mockLdapResults = new Mock<ILdapSearchResults>();

            _mockLdapWrapper
                .Setup(l => l.Search(It.IsAny<string>(), It.IsAny<int>(), It.IsAny<string>(), null, false))
                .Returns(_mockLdapResults.Object);

            var ldapSetup = new LdapSetup10(_mockLdapWrapper.Object);
            _controller = new LdapController10(ldapSetup);
            _controller.ControllerContext = new ControllerContext { HttpContext = CreateMockHttpContext() };
        }

        private DefaultHttpContext CreateMockHttpContext(Dictionary<string, string> queryParams = null)
        {
            var context = new DefaultHttpContext();
            queryParams ??= new Dictionary<string, string>
            {
                { "username", "user1" },
                { "cd", "cd1" }
            };
            var queryDict = queryParams.ToDictionary(kvp => kvp.Key, kvp => new StringValues(kvp.Value));
            context.Request.Query = new QueryCollection(queryDict);
            return context;
        }

        [Test]
        public void TestLdap10_ValidRequest_ReturnsOk()
        {
            var context = CreateMockHttpContext();
            _controller.ControllerContext = new ControllerContext { HttpContext = context };

            var result = _controller.Search1(context.Request); 

            Assert.NotNull(result);

            var actualResult = result.Result as OkObjectResult;
            Assert.NotNull(actualResult);

            Assert.That(actualResult.Value, Is.EqualTo(_mockLdapResults.Object));
        }

        [Test]
        public void TestLdap10_MissingUsername_ReturnsBadRequest()
        {
            var context = CreateMockHttpContext(new Dictionary<string, string> { { "cd", "cd1" } });
            _controller.ControllerContext = new ControllerContext { HttpContext = context };

            var result = _controller.Search1(context.Request); 

            Assert.NotNull(result);
            Assert.IsInstanceOf<BadRequestObjectResult>(result.Result);
        }

        [Test]
        public void TestLdap10_MissingCd_ReturnsBadRequest()
        {
            var context = CreateMockHttpContext(new Dictionary<string, string> { { "username", "user1" } });
            _controller.ControllerContext = new ControllerContext { HttpContext = context };

            var result = _controller.Search1(context.Request);

            Assert.NotNull(result);
            Assert.IsInstanceOf<BadRequestObjectResult>(result.Result);
        }

        [Test]
        public void TestLdap10_LdapException_ReturnsInternalServerError()
        {
            _mockLdapWrapper
                .Setup(l => l.Search(It.IsAny<string>(), It.IsAny<int>(), It.IsAny<string>(), null, false))
                .Throws(new LdapException("LDAP Error"));

            var context = CreateMockHttpContext();
            _controller.ControllerContext = new ControllerContext { HttpContext = context };

            var result = _controller.Search1(context.Request); 

            Assert.NotNull(result);

            var actualResult = result.Result as ObjectResult;
            Assert.NotNull(actualResult);
            Assert.AreEqual(StatusCodes.Status500InternalServerError, actualResult.StatusCode); 
        }

        [Test]
        public void TestLdap10_UnknownException_ReturnsInternalServerError()
        {
            _mockLdapWrapper
                .Setup(l => l.Search(It.IsAny<string>(), It.IsAny<int>(), It.IsAny<string>(), null, false))
                .Throws(new System.Exception("Unknown Error"));

            var context = CreateMockHttpContext();
            _controller.ControllerContext = new ControllerContext { HttpContext = context };

            var result = _controller.Search1(context.Request);

            Assert.NotNull(result);

            var actualResult = result.Result as ObjectResult;
            Assert.NotNull(actualResult);
            Assert.AreEqual(StatusCodes.Status500InternalServerError, actualResult.StatusCode);
            Assert.AreEqual("Error: Unknown Error", actualResult.Value);
        }
    }
}
