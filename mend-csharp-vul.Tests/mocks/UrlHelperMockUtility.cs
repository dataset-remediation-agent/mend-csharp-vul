using Microsoft.AspNetCore.Mvc;
using Moq;

namespace mend_csharp_vul.Tests.mocks;

public static class UrlHelperMockUtility
{
    public static IUrlHelper CreateUrlHelperMock()
    {
        var urlHelperMock = new Mock<IUrlHelper>();

        // Mock the IsLocalUrl method
        urlHelperMock.Setup(x => x.IsLocalUrl(It.IsAny<string>())).Returns<string>(url =>
            !string.IsNullOrEmpty(url) &&
            (url.StartsWith("/") && !url.StartsWith("//") && !url.StartsWith("/\\")) ||
            url.StartsWith("~/") ||
            url.StartsWith("http://localhost") ||
            url.StartsWith("https://localhost") ||
            url.StartsWith("//localhost"));

        return urlHelperMock.Object;
    }
}
