using System.IO;
using System.Runtime.Serialization;

namespace System.Net;

[Serializable]
public class HttpWebResponse : WebResponse, ISerializable, IDisposable
{
	private Uri uri;

	private WebHeaderCollection webHeaders;

	private CookieCollection cookieCollection;

	private string method;

	private Version version;

	private HttpStatusCode statusCode;

	private string statusDescription;

	private long contentLength;

	private string contentType;

	private CookieContainer cookie_container;

	private bool disposed;

	private Stream stream;

	public string CharacterSet => null;

	public string ContentEncoding => null;

	public override long ContentLength => 0L;

	public override string ContentType => null;

	public virtual CookieCollection Cookies
	{
		get
		{
			return null;
		}
		set
		{
		}
	}

	public override WebHeaderCollection Headers => null;

	[System.MonoTODO]
	public override bool IsMutuallyAuthenticated => false;

	public DateTime LastModified => default;

	public virtual string Method => null;

	public Version ProtocolVersion => null;

	public override Uri ResponseUri => null;

	public string Server => null;

	public virtual HttpStatusCode StatusCode => (HttpStatusCode)0;

	public virtual string StatusDescription => null;

	public override bool SupportsHeaders => false;

	public HttpWebResponse()
	{
	}

	internal HttpWebResponse(Uri uri, string method, HttpStatusCode status, WebHeaderCollection headers)
	{
	}

	internal HttpWebResponse(Uri uri, string method, WebResponseStream stream, CookieContainer container)
	{
	}

	[Obsolete("Serialization is obsoleted for this type", false)]
	protected HttpWebResponse(SerializationInfo serializationInfo, StreamingContext streamingContext)
	{
	}

	private static Exception GetMustImplement()
	{
		return null;
	}

	public string GetResponseHeader(string headerName)
	{
		return null;
	}

	public override Stream GetResponseStream()
	{
		return null;
	}

	void ISerializable.GetObjectData(SerializationInfo serializationInfo, StreamingContext streamingContext)
	{
	}

	protected override void GetObjectData(SerializationInfo serializationInfo, StreamingContext streamingContext)
	{
	}

	public override void Close()
	{
	}

	void IDisposable.Dispose()
	{
	}

	protected override void Dispose(bool disposing)
	{
	}

	private void CheckDisposed()
	{
	}

	private void FillCookies()
	{
	}
}
