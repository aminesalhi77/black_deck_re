namespace Sentry;

[IsReadOnly]
public struct HttpStatusCodeRange : IEquatable<HttpStatusCodeRange>
{
	[CompilerGenerated]
	private readonly int <Start>k__BackingField; //Field offset: 0x0
	[CompilerGenerated]
	private readonly int <End>k__BackingField; //Field offset: 0x4

	public int End
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 8
	}

	public int Start
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 8
	}

	public HttpStatusCodeRange(int start, int end) { }

	[CompilerGenerated]
	public virtual bool Equals(object obj) { }

	[CompilerGenerated]
	public override bool Equals(HttpStatusCodeRange other) { }

	[CompilerGenerated]
	public int get_End() { }

	[CompilerGenerated]
	public int get_Start() { }

	[CompilerGenerated]
	public virtual int GetHashCode() { }

	public static HttpStatusCodeRange op_Implicit(ValueTuple<Int32, Int32> range) { }

	[CompilerGenerated]
	private bool PrintMembers(StringBuilder builder) { }

	[CompilerGenerated]
	public void set_End(int value) { }

	[CompilerGenerated]
	public void set_Start(int value) { }

	[CompilerGenerated]
	public virtual string ToString() { }

}

