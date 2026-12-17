namespace System.Net;

internal sealed class Base64Stream : DelegatedStream, IEncodableStream
{
	private sealed class ReadAsyncResult : LazyAsyncResult
	{
		private static readonly AsyncCallback s_onRead; //Field offset: 0x0
		private readonly Base64Stream _parent; //Field offset: 0x48
		private readonly Byte[] _buffer; //Field offset: 0x50
		private readonly int _offset; //Field offset: 0x58
		private readonly int _count; //Field offset: 0x5C
		private int _read; //Field offset: 0x60

		private static ReadAsyncResult() { }

		internal ReadAsyncResult(Base64Stream parent, Byte[] buffer, int offset, int count, AsyncCallback callback, object state) { }

		private bool CompleteRead(IAsyncResult result) { }

		internal static int End(IAsyncResult result) { }

		private static void OnRead(IAsyncResult result) { }

		internal void Read() { }

	}

	private sealed class ReadStateInfo
	{
		[CompilerGenerated]
		private byte <Val>k__BackingField; //Field offset: 0x10
		[CompilerGenerated]
		private byte <Pos>k__BackingField; //Field offset: 0x11

		internal byte Pos
		{
			[CompilerGenerated]
			internal get { } //Length: 8
			[CompilerGenerated]
			internal set { } //Length: 8
		}

		internal byte Val
		{
			[CompilerGenerated]
			internal get { } //Length: 8
			[CompilerGenerated]
			internal set { } //Length: 8
		}

		public ReadStateInfo() { }

		[CompilerGenerated]
		internal byte get_Pos() { }

		[CompilerGenerated]
		internal byte get_Val() { }

		[CompilerGenerated]
		internal void set_Pos(byte value) { }

		[CompilerGenerated]
		internal void set_Val(byte value) { }

	}

	private sealed class WriteAsyncResult : LazyAsyncResult
	{
		private static readonly AsyncCallback s_onWrite; //Field offset: 0x0
		private readonly Base64Stream _parent; //Field offset: 0x48
		private readonly Byte[] _buffer; //Field offset: 0x50
		private readonly int _offset; //Field offset: 0x58
		private readonly int _count; //Field offset: 0x5C
		private int _written; //Field offset: 0x60

		private static WriteAsyncResult() { }

		internal WriteAsyncResult(Base64Stream parent, Byte[] buffer, int offset, int count, AsyncCallback callback, object state) { }

		private void CompleteWrite(IAsyncResult result) { }

		internal static void End(IAsyncResult result) { }

		private static void OnWrite(IAsyncResult result) { }

		internal void Write() { }

	}

	private static readonly Byte[] s_base64DecodeMap; //Field offset: 0x0
	private const int SizeOfBase64EncodedChar = 4; //Field offset: 0x0
	private const byte InvalidBase64Value = 255; //Field offset: 0x0
	private static readonly Byte[] s_base64EncodeMap; //Field offset: 0x8
	private readonly int _lineLength; //Field offset: 0x38
	private readonly Base64WriteStateInfo _writeState; //Field offset: 0x40
	private ReadStateInfo _readState; //Field offset: 0x48

	private ReadStateInfo ReadState
	{
		private get { } //Length: 112
	}

	internal Base64WriteStateInfo WriteState
	{
		internal get { } //Length: 8
	}

	private static Base64Stream() { }

	internal Base64Stream(Stream stream, Base64WriteStateInfo writeStateInfo) { }

	internal Base64Stream(Base64WriteStateInfo writeStateInfo) { }

	public virtual IAsyncResult BeginRead(Byte[] buffer, int offset, int count, AsyncCallback callback, object state) { }

	public virtual IAsyncResult BeginWrite(Byte[] buffer, int offset, int count, AsyncCallback callback, object state) { }

	public virtual void Close() { }

	public override int DecodeBytes(Byte[] buffer, int offset, int count) { }

	internal int EncodeBytes(Byte[] buffer, int offset, int count, bool dontDeferFinalBytes, bool shouldAppendSpaceToCRLF) { }

	public override int EncodeBytes(Byte[] buffer, int offset, int count) { }

	public virtual int EndRead(IAsyncResult asyncResult) { }

	public virtual void EndWrite(IAsyncResult asyncResult) { }

	public virtual void Flush() { }

	private void FlushInternal() { }

	private ReadStateInfo get_ReadState() { }

	internal Base64WriteStateInfo get_WriteState() { }

	public override string GetEncodedString() { }

	public override Stream GetStream() { }

	public virtual int Read(Byte[] buffer, int offset, int count) { }

	public virtual void Write(Byte[] buffer, int offset, int count) { }

}

