namespace System.IO;

public abstract class TextWriter : MarshalByRefObject, IDisposable, IAsyncDisposable
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static Action<Object> <>9__59_0; //Field offset: 0x8
		public static Action<Object> <>9__60_0; //Field offset: 0x10
		public static Action<Object> <>9__64_0; //Field offset: 0x18
		public static Action<Object> <>9__65_0; //Field offset: 0x20
		public static Action<Object> <>9__67_0; //Field offset: 0x28

		private static <>c() { }

		public <>c() { }

		internal void <FlushAsync>b__67_0(object state) { }

		internal void <WriteAsync>b__59_0(object state) { }

		internal void <WriteAsync>b__60_0(object state) { }

		internal void <WriteLineAsync>b__64_0(object state) { }

		internal void <WriteLineAsync>b__65_0(object state) { }

	}

	private sealed class NullTextWriter : TextWriter
	{

		public virtual Encoding Encoding
		{
			 get { } //Length: 8
		}

		internal NullTextWriter() { }

		public virtual Encoding get_Encoding() { }

		public virtual void Write(Char[] buffer, int index, int count) { }

		public virtual void Write(string value) { }

		public virtual void Write(char value) { }

		public virtual void WriteLine() { }

		public virtual void WriteLine(string value) { }

		public virtual void WriteLine(object value) { }

	}

	public sealed class SyncTextWriter : TextWriter, IDisposable
	{
		private readonly TextWriter _out; //Field offset: 0x30

		public virtual Encoding Encoding
		{
			 get { } //Length: 36
		}

		public virtual IFormatProvider FormatProvider
		{
			 get { } //Length: 32
		}

		public virtual string NewLine
		{
			 get { } //Length: 36
		}

		internal SyncTextWriter(TextWriter t) { }

		public virtual void Close() { }

		protected virtual void Dispose(bool disposing) { }

		public virtual void Flush() { }

		public virtual Task FlushAsync() { }

		public virtual Encoding get_Encoding() { }

		public virtual IFormatProvider get_FormatProvider() { }

		public virtual string get_NewLine() { }

		public virtual void Write(char value) { }

		public virtual void Write(Char[] buffer) { }

		public virtual void Write(string value) { }

		public virtual void Write(string format, object arg0, object arg1, object arg2) { }

		public virtual void Write(Char[] buffer, int index, int count) { }

		public virtual Task WriteAsync(Char[] buffer, int index, int count) { }

		public virtual void WriteLine() { }

		public virtual void WriteLine(Char[] buffer, int index, int count) { }

		public virtual void WriteLine(string value) { }

		public virtual void WriteLine(object value) { }

		public virtual Task WriteLineAsync(Char[] buffer, int index, int count) { }

	}

	public static readonly TextWriter Null; //Field offset: 0x0
	private static readonly Char[] s_coreNewLine; //Field offset: 0x8
	protected Char[] CoreNewLine; //Field offset: 0x18
	private string CoreNewLineStr; //Field offset: 0x20
	private IFormatProvider _internalFormatProvider; //Field offset: 0x28

	public abstract Encoding Encoding
	{
		 get { } //Length: 0
	}

	public override IFormatProvider FormatProvider
	{
		 get { } //Length: 104
	}

	public override string NewLine
	{
		 get { } //Length: 8
	}

	private static TextWriter() { }

	protected TextWriter() { }

	protected TextWriter(IFormatProvider formatProvider) { }

	public override void Close() { }

	protected override void Dispose(bool disposing) { }

	public override void Dispose() { }

	public override ValueTask DisposeAsync() { }

	public override void Flush() { }

	public override Task FlushAsync() { }

	public abstract Encoding get_Encoding() { }

	public override IFormatProvider get_FormatProvider() { }

	public override string get_NewLine() { }

	public static TextWriter Synchronized(TextWriter writer) { }

	public override void Write(string format, object arg0, object arg1, object arg2) { }

	public override void Write(string value) { }

	public override void Write(Char[] buffer) { }

	public override void Write(char value) { }

	public override void Write(Char[] buffer, int index, int count) { }

	public override void Write(ReadOnlySpan<Char> buffer) { }

	public override Task WriteAsync(Char[] buffer, int index, int count) { }

	public override Task WriteAsync(ReadOnlyMemory<Char> buffer, CancellationToken cancellationToken = null) { }

	public override void WriteLine() { }

	public override void WriteLine(Char[] buffer, int index, int count) { }

	public override void WriteLine(ReadOnlySpan<Char> buffer) { }

	public override void WriteLine(string value) { }

	public override void WriteLine(object value) { }

	public override Task WriteLineAsync(Char[] buffer, int index, int count) { }

	public override Task WriteLineAsync(ReadOnlyMemory<Char> buffer, CancellationToken cancellationToken = null) { }

}

