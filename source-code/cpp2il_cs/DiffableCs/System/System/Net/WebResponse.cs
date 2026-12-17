namespace System.Net;

public abstract class WebResponse : MarshalByRefObject, ISerializable, IDisposable
{
	private bool m_IsCacheFresh; //Field offset: 0x18
	private bool m_IsFromCache; //Field offset: 0x19

	public override long ContentLength
	{
		 get { } //Length: 40
		 set { } //Length: 40
	}

	public override string ContentType
	{
		 get { } //Length: 40
		 set { } //Length: 40
	}

	public override WebHeaderCollection Headers
	{
		 get { } //Length: 40
	}

	internal bool InternalSetFromCache
	{
		internal set { } //Length: 12
	}

	internal bool InternalSetIsCacheFresh
	{
		internal set { } //Length: 12
	}

	internal override bool IsCacheFresh
	{
		internal get { } //Length: 8
	}

	public override bool IsFromCache
	{
		 get { } //Length: 8
	}

	public override bool IsMutuallyAuthenticated
	{
		 get { } //Length: 8
	}

	public override Uri ResponseUri
	{
		 get { } //Length: 40
	}

	public override bool SupportsHeaders
	{
		 get { } //Length: 8
	}

	protected WebResponse() { }

	protected WebResponse(SerializationInfo serializationInfo, StreamingContext streamingContext) { }

	public override void Close() { }

	public override void Dispose() { }

	protected override void Dispose(bool disposing) { }

	public override long get_ContentLength() { }

	public override string get_ContentType() { }

	public override WebHeaderCollection get_Headers() { }

	internal override bool get_IsCacheFresh() { }

	public override bool get_IsFromCache() { }

	public override bool get_IsMutuallyAuthenticated() { }

	public override Uri get_ResponseUri() { }

	public override bool get_SupportsHeaders() { }

	protected override void GetObjectData(SerializationInfo serializationInfo, StreamingContext streamingContext) { }

	public override Stream GetResponseStream() { }

	public override void set_ContentLength(long value) { }

	public override void set_ContentType(string value) { }

	internal void set_InternalSetFromCache(bool value) { }

	internal void set_InternalSetIsCacheFresh(bool value) { }

	private override void System.Runtime.Serialization.ISerializable.GetObjectData(SerializationInfo serializationInfo, StreamingContext streamingContext) { }

}

