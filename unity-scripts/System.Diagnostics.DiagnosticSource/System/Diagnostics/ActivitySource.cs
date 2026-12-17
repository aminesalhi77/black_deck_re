using System.Collections.Generic;

namespace System.Diagnostics;

public sealed class ActivitySource : IDisposable
{
	internal delegate void Function<T, TParent>(T item, ref ActivityCreationOptions<TParent> data, ref ActivitySamplingResult samplingResult, ref ActivityCreationOptions<ActivityContext> dataWithContext) where T : notnull where TParent : notnull;

	private static readonly SynchronizedList<ActivitySource> s_activeSources;

	private static readonly SynchronizedList<ActivityListener> s_allListeners;

	private SynchronizedList<ActivityListener> _listeners;

	private readonly string Name;

	private readonly string Version;

	public ActivitySource(string name, string? version = "")
	{
	}

	public bool HasListeners()
	{
		return false;
	}

	public Activity CreateActivity(string name, ActivityKind kind)
	{
		return null;
	}

	private Activity CreateActivity(string name, ActivityKind kind, ActivityContext context, string parentId, IEnumerable<KeyValuePair<string, object>> tags, IEnumerable<ActivityLink> links, DateTimeOffset startTime, bool startIt = true, ActivityIdFormat idFormat = ActivityIdFormat.Unknown)
	{
		return null;
	}

	public void Dispose()
	{
	}

	internal void AddListener(ActivityListener listener)
	{
	}

	internal static void DetachListener(ActivityListener listener)
	{
	}

	internal void NotifyActivityStart(Activity activity)
	{
	}

	internal void NotifyActivityStop(Activity activity)
	{
	}
}
