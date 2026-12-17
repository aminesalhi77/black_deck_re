namespace System.Net;

public class FileWebResponse : WebResponse, ISerializable, ICloseEx
{
	private const int DefaultFileStreamBufferSize = 8192; //Field offset: 0x0
	private const string DefaultFileContentType = "application/octet-stream"; //Field offset: 0x0
	private bool m_closed; //Field offset: 0x1A
	private long m_contentLength; //Field offset: 0x20
	private FileAccess m_fileAccess; //Field offset: 0x28
	private WebHeaderCollection m_headers; //Field offset: 0x30
	private Stream m_stream; //Field offset: 0x38
	private Uri m_uri; //Field offset: 0x40

	public virtual long ContentLength
	{
		 get { } //Length: 24
	}

	public virtual string ContentType
	{
		 get { } //Length: 76
	}

	public virtual WebHeaderCollection Headers
	{
		 get { } //Length: 24
	}

	public virtual Uri ResponseUri
	{
		 get { } //Length: 24
	}

	public virtual bool SupportsHeaders
	{
		 get { } //Length: 8
	}

	internal FileWebResponse(FileWebRequest request, Uri uri, FileAccess access, bool asyncHint) { }

	[Obsolete("Serialization is obsoleted for this type. http://go.microsoft.com/fwlink/?linkid=14202")]
	protected FileWebResponse(SerializationInfo serializationInfo, StreamingContext streamingContext) { }

	private void CheckDisposed() { }

	public virtual void Close() { }

	public virtual long get_ContentLength() { }

	public virtual string get_ContentType() { }

	public virtual WebHeaderCollection get_Headers() { }

	public virtual Uri get_ResponseUri() { }

	public virtual bool get_SupportsHeaders() { }

	protected virtual void GetObjectData(SerializationInfo serializationInfo, StreamingContext streamingContext) { }

	public virtual Stream GetResponseStream() { }

	private override void System.Net.ICloseEx.CloseEx(CloseExState closeState) { }

	private override void System.Runtime.Serialization.ISerializable.GetObjectData(SerializationInfo serializationInfo, StreamingContext streamingContext) { }

}

