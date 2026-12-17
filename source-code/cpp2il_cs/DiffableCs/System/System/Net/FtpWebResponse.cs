namespace System.Net;

public class FtpWebResponse : WebResponse, IDisposable
{
	public sealed class EmptyStream : MemoryStream
	{

		internal EmptyStream() { }

	}

	internal Stream _responseStream; //Field offset: 0x20
	private long _contentLength; //Field offset: 0x28
	private Uri _responseUri; //Field offset: 0x30
	private FtpStatusCode _statusCode; //Field offset: 0x38
	private string _statusLine; //Field offset: 0x40
	private WebHeaderCollection _ftpRequestHeaders; //Field offset: 0x48
	private DateTime _lastModified; //Field offset: 0x50
	private string _bannerMessage; //Field offset: 0x58
	private string _welcomeMessage; //Field offset: 0x60
	private string _exitMessage; //Field offset: 0x68

	public string BannerMessage
	{
		 get { } //Length: 8
	}

	public virtual long ContentLength
	{
		 get { } //Length: 8
	}

	public string ExitMessage
	{
		 get { } //Length: 8
	}

	public virtual WebHeaderCollection Headers
	{
		 get { } //Length: 280
	}

	public DateTime LastModified
	{
		 get { } //Length: 8
	}

	public virtual Uri ResponseUri
	{
		 get { } //Length: 8
	}

	public FtpStatusCode StatusCode
	{
		 get { } //Length: 8
	}

	public string StatusDescription
	{
		 get { } //Length: 8
	}

	public virtual bool SupportsHeaders
	{
		 get { } //Length: 8
	}

	public string WelcomeMessage
	{
		 get { } //Length: 8
	}

	internal FtpWebResponse(Stream responseStream, long contentLength, Uri responseUri, FtpStatusCode statusCode, string statusLine, DateTime lastModified, string bannerMessage, string welcomeMessage, string exitMessage) { }

	internal FtpWebResponse() { }

	public virtual void Close() { }

	public string get_BannerMessage() { }

	public virtual long get_ContentLength() { }

	public string get_ExitMessage() { }

	public virtual WebHeaderCollection get_Headers() { }

	public DateTime get_LastModified() { }

	public virtual Uri get_ResponseUri() { }

	public FtpStatusCode get_StatusCode() { }

	public string get_StatusDescription() { }

	public virtual bool get_SupportsHeaders() { }

	public string get_WelcomeMessage() { }

	public virtual Stream GetResponseStream() { }

	internal void SetResponseStream(Stream stream) { }

	internal void UpdateStatus(FtpStatusCode statusCode, string statusLine, string exitMessage) { }

}

