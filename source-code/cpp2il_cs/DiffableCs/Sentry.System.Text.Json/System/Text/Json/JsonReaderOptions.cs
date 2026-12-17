namespace System.Text.Json;

internal struct JsonReaderOptions
{
	private int _maxDepth; //Field offset: 0x0
	private JsonCommentHandling _commentHandling; //Field offset: 0x4
	[CompilerGenerated]
	private bool <AllowTrailingCommas>k__BackingField; //Field offset: 0x5

	public bool AllowTrailingCommas
	{
		[CompilerGenerated]
		[IsReadOnly]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 12
	}

	public JsonCommentHandling CommentHandling
	{
		[IsReadOnly]
		 get { } //Length: 8
		 set { } //Length: 72
	}

	public int MaxDepth
	{
		[IsReadOnly]
		 get { } //Length: 8
		 set { } //Length: 64
	}

	[CompilerGenerated]
	[IsReadOnly]
	public bool get_AllowTrailingCommas() { }

	[IsReadOnly]
	public JsonCommentHandling get_CommentHandling() { }

	[IsReadOnly]
	public int get_MaxDepth() { }

	[CompilerGenerated]
	public void set_AllowTrailingCommas(bool value) { }

	public void set_CommentHandling(JsonCommentHandling value) { }

	public void set_MaxDepth(int value) { }

}

