namespace UnityEngine.Localization.SmartFormat.Core.Parsing;

[Nullable(0)]
[NullableContext(1)]
public class ParsingErrorEventArgs : EventArgs
{
	[CompilerGenerated]
	private ParsingErrors <Errors>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private bool <ThrowsException>k__BackingField; //Field offset: 0x18

	public internal ParsingErrors Errors
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		internal set { } //Length: 8
	}

	public internal bool ThrowsException
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		internal set { } //Length: 12
	}

	internal ParsingErrorEventArgs(ParsingErrors errors, bool throwsException) { }

	[CompilerGenerated]
	public ParsingErrors get_Errors() { }

	[CompilerGenerated]
	public bool get_ThrowsException() { }

	[CompilerGenerated]
	internal void set_Errors(ParsingErrors value) { }

	[CompilerGenerated]
	internal void set_ThrowsException(bool value) { }

}

