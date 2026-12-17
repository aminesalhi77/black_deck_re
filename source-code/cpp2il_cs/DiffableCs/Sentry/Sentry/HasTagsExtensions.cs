namespace Sentry;

[EditorBrowsable(EditorBrowsableState::Never (1))]
[Extension]
public static class HasTagsExtensions
{

	[Extension]
	[NullableContext(1)]
	public static void SetTags(IHasTags hasTags, IEnumerable<KeyValuePair`2<String, String>> tags) { }

}

