using mend_csharp_vul.cwe90;
using Microsoft.AspNetCore.Mvc;
using Moq;
using Novell.Directory.Ldap;

namespace mend_csharp_vul.Tests.cwe90
{
    public class LdapControllerTests
    {
        private LdapController01 _controller;
        private Mock<ILdapWrapper> _mockLdapWrapper;
        private Mock<ILdapSearchResults> _mockLdapResults;

        [SetUp]
        public void Setup()
        {
            _mockLdapWrapper = new Mock<ILdapWrapper>();
            _mockLdapResults = new Mock<ILdapSearchResults>();

            _mockLdapWrapper
                .Setup(l => l.Search(It.IsAny<string>(), It.IsAny<int>(), It.IsAny<string>(), null, false))
                .Returns(_mockLdapResults.Object);

            var ldapSetup = new LdapSetup(_mockLdapWrapper.Object);
            _controller = new LdapController01(ldapSetup);
        }

        [Test]
        public void TestLdap01()
        {
            var result = _controller.Search1("cd1", "user1");

            Assert.IsInstanceOf<OkObjectResult>(result);
            var okResult = result as OkObjectResult;

            Assert.NotNull(okResult);
            Assert.That(okResult.Value, Is.EqualTo(_mockLdapResults.Object));
        }
        
    }
}
