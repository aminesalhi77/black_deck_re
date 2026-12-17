namespace Sentry;

[EditorBrowsable(EditorBrowsableState::Never (1))]
[Extension]
[Nullable(0)]
[NullableContext(1)]
public static class EventLikeExtensions
{

	[Extension]
	public static void AddBreadcrumb(IEventLike eventLike, string message, string category = null, string type = null, IReadOnlyDictionary<String, String> data = null, BreadcrumbLevel level = 0) { }

	[EditorBrowsable(EditorBrowsableState::Never (1))]
	[Extension]
	public static void AddBreadcrumb(IEventLike eventLike, Nullable<DateTimeOffset> timestamp, string message, string category = null, string type = null, IReadOnlyDictionary<String, String> data = null, BreadcrumbLevel level = 0) { }

	[Extension]
	public static bool HasUser(IEventLike eventLike) { }

}

