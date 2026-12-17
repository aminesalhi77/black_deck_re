namespace Grpc.Core;

[DebuggerDisplay("{DebuggerToString(),nq}")]
[Nullable(0)]
[NullableContext(1)]
public struct Status
{
	public static readonly Status DefaultSuccess; //Field offset: 0x0
	public static readonly Status DefaultCancelled; //Field offset: 0x18
	[CompilerGenerated]
	private readonly StatusCode <StatusCode>k__BackingField; //Field offset: 0x0
	[CompilerGenerated]
	private readonly string <Detail>k__BackingField; //Field offset: 0x8
	[CompilerGenerated]
	[Nullable(2)]
	private readonly Exception <DebugException>k__BackingField; //Field offset: 0x10

	[Nullable(2)]
	public Exception DebugException
	{
		[CompilerGenerated]
		[IsReadOnly]
		[NullableContext(2)]
		 get { } //Length: 8
	}

	public string Detail
	{
		[CompilerGenerated]
		[IsReadOnly]
		 get { } //Length: 8
	}

	public StatusCode StatusCode
	{
		[CompilerGenerated]
		[IsReadOnly]
		 get { } //Length: 8
	}

	private static Status() { }

	public Status(StatusCode statusCode, string detail) { }

	public Status(StatusCode statusCode, string detail, Exception debugException) { }

	[CompilerGenerated]
	[IsReadOnly]
	[NullableContext(2)]
	public Exception get_DebugException() { }

	[CompilerGenerated]
	[IsReadOnly]
	public string get_Detail() { }

	[CompilerGenerated]
	[IsReadOnly]
	public StatusCode get_StatusCode() { }

	public virtual string ToString() { }

}

