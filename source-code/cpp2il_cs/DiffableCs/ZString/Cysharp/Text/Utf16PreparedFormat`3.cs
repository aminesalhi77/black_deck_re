namespace Cysharp.Text;

[Nullable(0)]
[NullableContext(1)]
public sealed class Utf16PreparedFormat
{
	[CompilerGenerated]
	private readonly string <FormatString>k__BackingField; //Field offset: 0x0
	[CompilerGenerated]
	private readonly int <MinSize>k__BackingField; //Field offset: 0x0
	private readonly Utf16FormatSegment[] segments; //Field offset: 0x0

	public string FormatString
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public Utf16PreparedFormat`3(string format) { }

	public string Format(T1 arg1, T2 arg2, T3 arg3) { }

	public void FormatTo(ref TBufferWriter sb, T1 arg1, T2 arg2, T3 arg3) { }

	[CompilerGenerated]
	public string get_FormatString() { }

}

