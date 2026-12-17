using System;
using System.Collections.Generic;
using System.ComponentModel;

namespace Sentry;

[EditorBrowsable(EditorBrowsableState.Never)]
public static class EventLikeExtensions
{
	public static void AddBreadcrumb(this IEventLike eventLike, string message, string? category = null, string? type = null, IReadOnlyDictionary<string, string>? data = null, BreadcrumbLevel level = BreadcrumbLevel.Info)
	{
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	public static void AddBreadcrumb(this IEventLike eventLike, DateTimeOffset? timestamp, string message, string? category = null, string? type = null, IReadOnlyDictionary<string, string>? data = null, BreadcrumbLevel level = BreadcrumbLevel.Info)
	{
	}

	public static bool HasUser(this IEventLike eventLike)
	{
		return false;
	}
}
