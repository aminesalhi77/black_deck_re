namespace System.Net;

public class HttpWebResponse : WebResponse, ISerializable, IDisposable
{
	private Uri uri; //Field offset: 0x20
	private WebHeaderCollection webHeaders; //Field offset: 0x28
	private CookieCollection cookieCollection; //Field offset: 0x30
	private string method; //Field offset: 0x38
	private Version version; //Field offset: 0x40
	private HttpStatusCode statusCode; //Field offset: 0x48
	private string statusDescription; //Field offset: 0x50
	private long contentLength; //Field offset: 0x58
	private string contentType; //Field offset: 0x60
	private CookieContainer cookie_container; //Field offset: 0x68
	private bool disposed; //Field offset: 0x70
	private Stream stream; //Field offset: 0x78

	public string CharacterSet
	{
		 get { } //Length: 244
	}

	public string ContentEncoding
	{
		 get { } //Length: 128
	}

	public virtual long ContentLength
	{
		 get { } //Length: 8
	}

	public virtual string ContentType
	{
		 get { } //Length: 180
	}

	public override CookieCollection Cookies
	{
		 get { } //Length: 120
		 set { } //Length: 44
	}

	public virtual WebHeaderCollection Headers
	{
		 get { } //Length: 8
	}

	[MonoTODO]
	public virtual bool IsMutuallyAuthenticated
	{
		 get { } //Length: 36
	}

	public DateTime LastModified
	{
		 get { } //Length: 300
	}

	public override string Method
	{
		 get { } //Length: 24
	}

	public Version ProtocolVersion
	{
		 get { } //Length: 24
	}

	public virtual Uri ResponseUri
	{
		 get { } //Length: 24
	}

	public string Server
	{
		 get { } //Length: 128
	}

	public override HttpStatusCode StatusCode
	{
		 get { } //Length: 8
	}

	public override string StatusDescription
	{
		 get { } //Length: 24
	}

	public virtual bool SupportsHeaders
	{
		 get { } //Length: 8
	}

	public HttpWebResponse() { }

	internal HttpWebResponse(Uri uri, string method, HttpStatusCode status, WebHeaderCollection headers) { }

	internal HttpWebResponse(Uri uri, string method, WebResponseStream stream, CookieContainer container) { }

	[Obsolete("Serialization is obsoleted for this type", False)]
	protected HttpWebResponse(SerializationInfo serializationInfo, StreamingContext streamingContext) { }

	private void CheckDisposed() { }

	public virtual void Close() { }

	protected virtual void Dispose(bool disposing) { }

	private void FillCookies() { }

	public string get_CharacterSet() { }

	public string get_ContentEncoding() { }

	public virtual long get_ContentLength() { }

	public virtual string get_ContentType() { }

	public override CookieCollection get_Cookies() { }

	public virtual WebHeaderCollection get_Headers() { }

	public virtual bool get_IsMutuallyAuthenticated() { }

	public DateTime get_LastModified() { }

	public override string get_Method() { }

	public Version get_ProtocolVersion() { }

	public virtual Uri get_ResponseUri() { }

	public string get_Server() { }

	public override HttpStatusCode get_StatusCode() { }

	public override string get_StatusDescription() { }

	public virtual bool get_SupportsHeaders() { }

	private static Exception GetMustImplement() { }

	protected virtual void GetObjectData(SerializationInfo serializationInfo, StreamingContext streamingContext) { }

	public string GetResponseHeader(string headerName) { }

	public virtual Stream GetResponseStream() { }

	public override void set_Cookies(CookieCollection value) { }

	private override void System.IDisposable.Dispose() { }

	private override void System.Runtime.Serialization.ISerializable.GetObjectData(SerializationInfo serializationInfo, StreamingContext streamingContext) { }

}

