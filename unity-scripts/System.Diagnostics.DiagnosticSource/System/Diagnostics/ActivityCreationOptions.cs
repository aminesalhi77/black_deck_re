using System.Collections.Generic;

namespace System.Diagnostics;

public readonly struct ActivityCreationOptions<T> where T : notnull
{
	private readonly ActivityTagsCollection _samplerTags = null;

	private readonly ActivityContext _context = default;

	private readonly ActivitySource Source;

	private readonly string Name;

	private readonly ActivityKind Kind;

	private readonly T Parent;

	private readonly IEnumerable<KeyValuePair<string, object>> Tags;

	private readonly IEnumerable<ActivityLink> Links;

	internal ActivityIdFormat IdFormat { get; } = ActivityIdFormat.Unknown;

	internal ActivityCreationOptions(ActivitySource source, string name, T parent, ActivityKind kind, IEnumerable<KeyValuePair<string, object>> tags, IEnumerable<ActivityLink> links, ActivityIdFormat idFormat)
	{
		this.Source__BackingField = null;
		this.Name__BackingField = null;
		this.Kind__BackingField = ActivityKind.Internal;
		this.Parent__BackingField = default;
		this.Tags__BackingField = null;
		this.Links__BackingField = null;
	}

	internal ActivityTagsCollection GetSamplingTags()
	{
		return null;
	}

	internal ActivityContext GetContext()
	{
		return default;
	}
}
