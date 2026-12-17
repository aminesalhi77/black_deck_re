namespace System.Net.Http;

public class HttpResponseMessage : IDisposable
{
	private HttpResponseHeaders headers; //Field offset: 0x10
	private HttpResponseHeaders trailingHeaders; //Field offset: 0x18
	private string reasonPhrase; //Field offset: 0x20
	private HttpStatusCode statusCode; //Field offset: 0x28
	private Version version; //Field offset: 0x30
	private bool disposed; //Field offset: 0x38
	[CompilerGenerated]
	private HttpContent <Content>k__BackingField; //Field offset: 0x40
	[CompilerGenerated]
	private HttpRequestMessage <RequestMessage>k__BackingField; //Field offset: 0x48

	public HttpContent Content
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 8
	}

	public HttpResponseHeaders Headers
	{
		 get { } //Length: 108
	}

	public bool IsSuccessStatusCode
	{
		 get { } //Length: 20
	}

	public string ReasonPhrase
	{
		 get { } //Length: 28
		 set { } //Length: 8
	}

	public HttpRequestMessage RequestMessage
	{
		[CompilerGenerated]
		 set { } //Length: 8
	}

	public HttpStatusCode StatusCode
	{
		 get { } //Length: 8
		 set { } //Length: 72
	}

	public HttpResponseHeaders TrailingHeaders
	{
		 get { } //Length: 108
	}

	public Version Version
	{
		 get { } //Length: 100
		 set { } //Length: 132
	}

	public HttpResponseMessage() { }

	public HttpResponseMessage(HttpStatusCode statusCode) { }

	protected override void Dispose(bool disposing) { }

	public override void Dispose() { }

	[CompilerGenerated]
	public HttpContent get_Content() { }

	public HttpResponseHeaders get_Headers() { }

	public bool get_IsSuccessStatusCode() { }

	public string get_ReasonPhrase() { }

	public HttpStatusCode get_StatusCode() { }

	public HttpResponseHeaders get_TrailingHeaders() { }

	public Version get_Version() { }

	[CompilerGenerated]
	public void set_Content(HttpContent value) { }

	public void set_ReasonPhrase(string value) { }

	[CompilerGenerated]
	public void set_RequestMessage(HttpRequestMessage value) { }

	public void set_StatusCode(HttpStatusCode value) { }

	public void set_Version(Version value) { }

	public virtual string ToString() { }

}

