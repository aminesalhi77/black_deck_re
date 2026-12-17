namespace UnityEngine.Localization.SmartFormat;

[Nullable(0)]
[NullableContext(1)]
public class FormattingErrorEventArgs : EventArgs
{
	[CompilerGenerated]
	private string <Placeholder>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private int <ErrorIndex>k__BackingField; //Field offset: 0x18
	[CompilerGenerated]
	private bool <IgnoreError>k__BackingField; //Field offset: 0x1C

	public internal int ErrorIndex
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		internal set { } //Length: 8
	}

	public internal bool IgnoreError
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		internal set { } //Length: 12
	}

	public internal string Placeholder
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		internal set { } //Length: 8
	}

	internal FormattingErrorEventArgs(string rawText, int errorIndex, bool ignoreError) { }

	[CompilerGenerated]
	public int get_ErrorIndex() { }

	[CompilerGenerated]
	public bool get_IgnoreError() { }

	[CompilerGenerated]
	public string get_Placeholder() { }

	[CompilerGenerated]
	internal void set_ErrorIndex(int value) { }

	[CompilerGenerated]
	internal void set_IgnoreError(bool value) { }

	[CompilerGenerated]
	internal void set_Placeholder(string value) { }

}

