using System.Collections;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading;

namespace System.Diagnostics;

public class Activity : IDisposable
{
	private sealed class TagsLinkedList : IEnumerable<KeyValuePair<string, object>>, IEnumerable
	{
		private DiagNode<KeyValuePair<string, object>> _first;

		private DiagNode<KeyValuePair<string, object>> _last;

		private StringBuilder _stringBuilder;

		public TagsLinkedList(KeyValuePair<string, object> firstValue, bool set = false)
		{
		}

		public TagsLinkedList(IEnumerator<KeyValuePair<string, object>> e)
		{
		}

		public TagsLinkedList(IEnumerable<KeyValuePair<string, object>> list)
		{
		}

		public void Add(IEnumerable<KeyValuePair<string, object>> list)
		{
		}

		public void Add(KeyValuePair<string, object> value)
		{
		}

		public Enumerator<KeyValuePair<string, object>> GetEnumerator()
		{
			return default;
		}

		IEnumerator<KeyValuePair<string, object>> IEnumerable<KeyValuePair<string, object>>.GetEnumerator()
		{
			return null;
		}

		IEnumerator IEnumerable.GetEnumerator()
		{
			return null;
		}

		public override string ToString()
		{
			return null;
		}
	}

	[Flags]
	private enum State : byte
	{
		None = 0,
		FormatUnknown = 0,
		FormatHierarchical = 1,
		FormatW3C = 2,
		FormatFlags = FormatHierarchical | FormatW3C,
		IsFinished = 0x80
	}

	private static readonly IEnumerable<KeyValuePair<string, string>> s_emptyBaggageTags;

	private static readonly IEnumerable<KeyValuePair<string, object>> s_emptyTagObjects;

	private static readonly IEnumerable<ActivityLink> s_emptyLinks;

	private static readonly IEnumerable<ActivityEvent> s_emptyEvents;

	private static readonly ActivitySource s_defaultSource;

	private static readonly string s_uniqSuffix;

	private static long s_currentRootId;

	private static ActivityIdFormat s_defaultIdFormat;

	private string _traceState;

	private State _state;

	private int _currentChildId;

	private string _id;

	private string _parentId;

	private string _parentSpanId;

	private string _traceId;

	private string _spanId;

	private byte _w3CIdFlags;

	private byte _parentTraceFlags;

	private TagsLinkedList _tags;

	private DiagLinkedList<ActivityLink> _links;

	private Activity _previousActiveActivity;

	private readonly string OperationName;

	[CompilerGenerated]
	private Activity Parent__BackingField;

	[CompilerGenerated]
	private static Func<ActivityTraceId> TraceIdGenerator__BackingField;

	private static readonly AsyncLocal<Activity> s_current;

	public static bool ForceDefaultIdFormat { get; }

	private ActivityKind Kind { set; }

	public ActivitySource Source { get; private set; }

	public Activity? Parent
	{
		[CompilerGenerated]
		get
		{
			return Parent__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			Parent__BackingField = value;
		}
	}

	public TimeSpan Duration { get; private set; }

	public DateTime StartTimeUtc { get; private set; }

	public string? Id => null;

	public string? ParentId => null;

	public ActivityContext Context => default;

	public string? TraceStateString => null;

	public ActivitySpanId SpanId => default;

	public ActivityTraceId TraceId => default;

	public bool IsAllDataRequested { set; }

	public ActivityTraceFlags ActivityTraceFlags
	{
		get
		{
			return ActivityTraceFlags.None;
		}
		set
		{
		}
	}

	public static Func<ActivityTraceId>? TraceIdGenerator
	{
		[CompilerGenerated]
		get
		{
			return TraceIdGenerator__BackingField;
		}
	}

	public static ActivityIdFormat DefaultIdFormat => ActivityIdFormat.Unknown;

	private bool W3CIdFlagsSet => false;

	private bool IsFinished
	{
		get
		{
			return false;
		}
		set
		{
		}
	}

	public ActivityIdFormat IdFormat
	{
		get
		{
			return ActivityIdFormat.Unknown;
		}
		private set
		{
		}
	}

	public static Activity? Current => null;

	public Activity(string operationName)
	{
	}

	public Activity AddTag(string key, string? value)
	{
		return null;
	}

	public Activity AddTag(string key, object? value)
	{
		return null;
	}

	public Activity SetEndTime(DateTime endTimeUtc)
	{
		return null;
	}

	public Activity Start()
	{
		return null;
	}

	public void Stop()
	{
	}

	private static bool IsW3CId(string id)
	{
		return false;
	}

	internal static bool TryConvertIdToContext(string traceParent, string traceState, out ActivityContext context)
	{
		context = default;
		return false;
	}

	public void Dispose()
	{
	}

	protected virtual void Dispose(bool disposing)
	{
	}

	internal static Activity Create(ActivitySource source, string name, ActivityKind kind, string parentId, ActivityContext parentContext, IEnumerable<KeyValuePair<string, object>> tags, IEnumerable<ActivityLink> links, DateTimeOffset startTime, ActivityTagsCollection samplerTags, ActivitySamplingResult request, bool startIt, ActivityIdFormat idFormat)
	{
		return null;
	}

	private void GenerateW3CId()
	{
	}

	private static void NotifyError(Exception exception)
	{
	}

	private string GenerateHierarchicalId()
	{
		return null;
	}

	private string AppendSuffix(string parentId, string suffix, char delimiter)
	{
		return null;
	}

	private static long GetRandomNumber()
	{
		return 0L;
	}

	private bool TrySetTraceIdFromParent()
	{
		return false;
	}

	private void TrySetTraceFlagsFromParent()
	{
	}

	private static void SetCurrent(Activity activity)
	{
	}

	internal static DateTime GetUtcNow()
	{
		return default;
	}

	private static string GenerateRootId()
	{
		return null;
	}
}
