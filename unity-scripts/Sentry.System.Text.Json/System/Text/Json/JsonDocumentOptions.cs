namespace System.Text.Json;

internal struct JsonDocumentOptions
{
	private int _maxDepth;

	private JsonCommentHandling _commentHandling;

	public readonly JsonCommentHandling CommentHandling => JsonCommentHandling.Disallow;

	public readonly int MaxDepth => 0;

	public bool AllowTrailingCommas { get; }

	internal JsonReaderOptions GetReaderOptions()
	{
		return default;
	}
}
