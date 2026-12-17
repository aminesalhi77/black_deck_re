using System.Collections.Generic;

namespace System.Diagnostics;

public readonly struct ActivityEvent
{
	private static readonly ActivityTagsCollection s_emptyTags;

	private readonly string Name;

	private readonly DateTimeOffset Timestamp;

	private readonly IEnumerable<KeyValuePair<string, object>> Tags;
}
