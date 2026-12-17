namespace System.Text.Json;

internal struct JsonDocumentOptions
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
	}

	public JsonCommentHandling CommentHandling
	{
		[IsReadOnly]
		 get { } //Length: 8
	}

	public int MaxDepth
	{
		[IsReadOnly]
		 get { } //Length: 8
	}

	[CompilerGenerated]
	[IsReadOnly]
	public bool get_AllowTrailingCommas() { }

	[IsReadOnly]
	public JsonCommentHandling get_CommentHandling() { }

	[IsReadOnly]
	public int get_MaxDepth() { }

	internal JsonReaderOptions GetReaderOptions() { }

}

