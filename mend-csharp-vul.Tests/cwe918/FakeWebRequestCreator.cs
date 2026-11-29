using System.Net;

namespace mend_csharp_vul.Tests.cwe918;

// Fake IWebRequestCreate implementation that returns our custom WebRequest.
class FakeWebRequestCreator : IWebRequestCreate
{
    private readonly IDictionary<string, string> _urlToResponse;

    public FakeWebRequestCreator(IDictionary<string, string> urlToResponse)
    {
        _urlToResponse = urlToResponse;
    }

    public WebRequest Create(Uri uri)
    {
        return new FakeWebRequest(uri, _urlToResponse);
    }
}
