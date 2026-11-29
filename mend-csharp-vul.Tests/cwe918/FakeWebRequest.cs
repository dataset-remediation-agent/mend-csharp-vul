using System.Net;

namespace mend_csharp_vul.Tests.cwe918;

// Fake WebRequest that uses our mapping to return a FakeWebResponse.
class FakeWebRequest : WebRequest
{
    private readonly Uri _uri;
    private readonly IDictionary<string, string> _urlToResponse;

    public FakeWebRequest(Uri uri, IDictionary<string, string> urlToResponse)
    {
        _uri = uri;
        _urlToResponse = urlToResponse;
    }

    public override WebResponse GetResponse()
    {
        // Normalize the key by trimming any trailing slash.
        string lookupKey = _uri.ToString().TrimEnd('/');
        if (_urlToResponse.TryGetValue(lookupKey, out var responseContent))
        {
            return new FakeWebResponse(responseContent);
        }
        throw new WebException("URL not found in fake mapping");
    }
}
