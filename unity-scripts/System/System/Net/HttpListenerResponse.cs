using System.IO;
using System.Text;

namespace System.Net;

public sealed class HttpListenerResponse : IDisposable
{
	private bool disposed;

	private Encoding content_encoding;

	private long content_length;

	private bool cl_set;

	private string content_type;

	private CookieCollection cookies;

	private WebHeaderCollection headers;

	private bool keep_alive;

	private ResponseStream output_stream;

	private Version version;

	private string location;

	private int status_code;

	private string status_description;

	private bool chunked;

	private HttpListenerContext context;

	internal bool HeadersSent;

	internal object headers_lock;

	private bool force_close_chunked;

	private static string tspecials;

	internal bool ForceCloseChunked => false;

	public Encoding ContentEncoding
	{
		get
		{
			return null;
		}
		set
		{
		}
	}

	public long ContentLength64
	{
		get
		{
			return 0L;
		}
		set
		{
		}
	}

	public string ContentType
	{
		get
		{
			return null;
		}
		set
		{
		}
	}

	public CookieCollection Cookies
	{
		get
		{
			return null;
		}
		set
		{
		}
	}

	public WebHeaderCollection Headers
	{
		get
		{
			return null;
		}
		set
		{
		}
	}

	public bool KeepAlive
	{
		get
		{
			return false;
		}
		set
		{
		}
	}

	public Stream OutputStream => null;

	public Version ProtocolVersion
	{
		get
		{
			return null;
		}
		set
		{
		}
	}

	public string RedirectLocation
	{
		get
		{
			return null;
		}
		set
		{
		}
	}

	public bool SendChunked
	{
		get
		{
			return false;
		}
		set
		{
		}
	}

	public int StatusCode
	{
		get
		{
			return 0;
		}
		set
		{
		}
	}

	public string StatusDescription
	{
		get
		{
			return null;
		}
		set
		{
		}
	}

	internal HttpListenerResponse(HttpListenerContext context)
	{
	}

	void IDisposable.Dispose()
	{
	}

	public void Abort()
	{
	}

	public void AddHeader(string name, string value)
	{
	}

	public void AppendCookie(Cookie cookie)
	{
	}

	public void AppendHeader(string name, string value)
	{
	}

	private void Close(bool force)
	{
	}

	public void Close()
	{
	}

	public void Close(byte[] responseEntity, bool willBlock)
	{
	}

	public void CopyFrom(HttpListenerResponse templateResponse)
	{
	}

	public void Redirect(string url)
	{
	}

	private bool FindCookie(Cookie cookie)
	{
		return false;
	}

	internal void SendHeaders(bool closing, MemoryStream ms)
	{
	}

	private static string FormatHeaders(WebHeaderCollection headers)
	{
		return null;
	}

	private static string CookieToClientString(Cookie cookie)
	{
		return null;
	}

	private static string QuotedString(Cookie cookie, string value)
	{
		return null;
	}

	private static bool IsToken(string value)
	{
		return false;
	}

	public void SetCookie(Cookie cookie)
	{
	}

	internal HttpListenerResponse()
	{
	}
}
