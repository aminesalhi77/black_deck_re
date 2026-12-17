using System;
using System.Collections.Generic;
using System.ComponentModel;
using Sentry.Infrastructure;

namespace Sentry;

[EditorBrowsable(EditorBrowsableState.Never)]
public static class HubExtensions
{
	public static ITransactionTracer StartTransaction(this IHub hub, ITransactionContext context)
	{
		return null;
	}

	public static ITransactionTracer StartTransaction(this IHub hub, string name, string operation)
	{
		return null;
	}

	public static void AddBreadcrumb(this IHub hub, string message, string? category = null, string? type = null, IDictionary<string, string>? data = null, BreadcrumbLevel level = BreadcrumbLevel.Info)
	{
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	public static void AddBreadcrumb(this IHub hub, ISystemClock? clock, string message, string? category = null, string? type = null, IDictionary<string, string>? data = null, BreadcrumbLevel level = BreadcrumbLevel.Info)
	{
	}

	public static void AddBreadcrumb(this IHub hub, Breadcrumb breadcrumb, SentryHint? hint = null)
	{
	}

	internal static SentryId CaptureExceptionInternal(this IHub hub, Exception ex)
	{
		return default;
	}
}
