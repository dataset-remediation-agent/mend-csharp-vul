using System.Net;
using System.Text;

namespace mend_csharp_vul.Tests.cwe918;

// Fake WebResponse that returns a stream from the response content.
class FakeWebResponse : WebResponse
{
    private readonly string _responseContent;

    public FakeWebResponse(string responseContent)
    {
        _responseContent = responseContent;
    }

    public override Stream GetResponseStream()
    {
        return new MemoryStream(Encoding.UTF8.GetBytes(_responseContent));
    }
}
