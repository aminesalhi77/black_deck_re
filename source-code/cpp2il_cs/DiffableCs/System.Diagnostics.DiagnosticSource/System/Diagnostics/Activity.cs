namespace System.Diagnostics;

[Nullable(0)]
[NullableContext(1)]
public class Activity : IDisposable
{
	[Flags]
	private enum State
	{
		None = 0,
		FormatUnknown = 0,
		FormatHierarchical = 1,
		FormatW3C = 2,
		FormatFlags = 3,
		IsFinished = 128,
	}

	private sealed class TagsLinkedList : IEnumerable<KeyValuePair`2<String, Object>>, IEnumerable
	{
		private DiagNode<KeyValuePair`2<String, Object>> _first; //Field offset: 0x10
		private DiagNode<KeyValuePair`2<String, Object>> _last; //Field offset: 0x18
		private StringBuilder _stringBuilder; //Field offset: 0x20

		public TagsLinkedList(KeyValuePair<String, Object> firstValue, bool set = false) { }

		public TagsLinkedList(IEnumerator<KeyValuePair`2<String, Object>> e) { }

		public TagsLinkedList(IEnumerable<KeyValuePair`2<String, Object>> list) { }

		public void Add(IEnumerable<KeyValuePair`2<String, Object>> list) { }

		public void Add(KeyValuePair<String, Object> value) { }

		public Enumerator<KeyValuePair`2<String, Object>> GetEnumerator() { }

		private override IEnumerator<KeyValuePair`2<String, Object>> System.Collections.Generic.IEnumerable<System.Collections.Generic.KeyValuePair<System.String,System.Object>>.GetEnumerator() { }

		private override IEnumerator System.Collections.IEnumerable.GetEnumerator() { }

		public virtual string ToString() { }

	}

	private static readonly IEnumerable<KeyValuePair`2<String, String>> s_emptyBaggageTags; //Field offset: 0x0
	private static readonly IEnumerable<KeyValuePair`2<String, Object>> s_emptyTagObjects; //Field offset: 0x8
	private static readonly IEnumerable<ActivityLink> s_emptyLinks; //Field offset: 0x10
	private static readonly IEnumerable<ActivityEvent> s_emptyEvents; //Field offset: 0x18
	private static readonly ActivitySource s_defaultSource; //Field offset: 0x20
	private static readonly string s_uniqSuffix; //Field offset: 0x28
	private static long s_currentRootId; //Field offset: 0x30
	private static ActivityIdFormat s_defaultIdFormat; //Field offset: 0x38
	[CompilerGenerated]
	private static bool <ForceDefaultIdFormat>k__BackingField; //Field offset: 0x3C
	[CompilerGenerated]
	private static Func<ActivityTraceId> <TraceIdGenerator>k__BackingField; //Field offset: 0x40
	private static readonly AsyncLocal<Activity> s_current; //Field offset: 0x48
	private string _traceState; //Field offset: 0x10
	private State _state; //Field offset: 0x18
	private int _currentChildId; //Field offset: 0x1C
	private string _id; //Field offset: 0x20
	private string _parentId; //Field offset: 0x28
	private string _parentSpanId; //Field offset: 0x30
	private string _traceId; //Field offset: 0x38
	private string _spanId; //Field offset: 0x40
	private byte _w3CIdFlags; //Field offset: 0x48
	private byte _parentTraceFlags; //Field offset: 0x49
	private TagsLinkedList _tags; //Field offset: 0x50
	private DiagLinkedList<ActivityLink> _links; //Field offset: 0x58
	private Activity _previousActiveActivity; //Field offset: 0x60
	[CompilerGenerated]
	private ActivityKind <Kind>k__BackingField; //Field offset: 0x68
	[CompilerGenerated]
	private readonly string <OperationName>k__BackingField; //Field offset: 0x70
	[CompilerGenerated]
	private ActivitySource <Source>k__BackingField; //Field offset: 0x78
	[CompilerGenerated]
	private Activity <Parent>k__BackingField; //Field offset: 0x80
	[CompilerGenerated]
	private TimeSpan <Duration>k__BackingField; //Field offset: 0x88
	[CompilerGenerated]
	private DateTime <StartTimeUtc>k__BackingField; //Field offset: 0x90
	[CompilerGenerated]
	private bool <IsAllDataRequested>k__BackingField; //Field offset: 0x98

	public ActivityTraceFlags ActivityTraceFlags
	{
		 get { } //Length: 36
		 set { } //Length: 12
	}

	public ActivityContext Context
	{
		 get { } //Length: 124
	}

	[Nullable(2)]
	public static Activity Current
	{
		[NullableContext(2)]
		 get { } //Length: 120
	}

	public static ActivityIdFormat DefaultIdFormat
	{
		 get { } //Length: 144
	}

	public private TimeSpan Duration
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 8
	}

	public static bool ForceDefaultIdFormat
	{
		[CompilerGenerated]
		 get { } //Length: 88
	}

	[Nullable(2)]
	public string Id
	{
		[NullableContext(2)]
		 get { } //Length: 544
	}

	public private ActivityIdFormat IdFormat
	{
		 get { } //Length: 12
		private set { } //Length: 16
	}

	public bool IsAllDataRequested
	{
		[CompilerGenerated]
		 set { } //Length: 12
	}

	private bool IsFinished
	{
		private get { } //Length: 12
		private set { } //Length: 28
	}

	private ActivityKind Kind
	{
		[CompilerGenerated]
		private set { } //Length: 8
	}

	[Nullable(2)]
	public private Activity Parent
	{
		[CompilerGenerated]
		[NullableContext(2)]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 8
	}

	[Nullable(2)]
	public string ParentId
	{
		[NullableContext(2)]
		 get { } //Length: 552
	}

	public private ActivitySource Source
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 8
	}

	public ActivitySpanId SpanId
	{
		 get { } //Length: 248
	}

	public private DateTime StartTimeUtc
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 8
	}

	public ActivityTraceId TraceId
	{
		 get { } //Length: 56
	}

	[Nullable(2)]
	public static Func<ActivityTraceId> TraceIdGenerator
	{
		[CompilerGenerated]
		[NullableContext(2)]
		 get { } //Length: 88
	}

	[Nullable(2)]
	public string TraceStateString
	{
		[NullableContext(2)]
		 get { } //Length: 32
	}

	private bool W3CIdFlagsSet
	{
		private get { } //Length: 12
	}

	private static Activity() { }

	public Activity(string operationName) { }

	public Activity AddTag(string key, string value) { }

	public Activity AddTag(string key, object value) { }

	private string AppendSuffix(string parentId, string suffix, char delimiter) { }

	internal static Activity Create(ActivitySource source, string name, ActivityKind kind, string parentId, ActivityContext parentContext, IEnumerable<KeyValuePair`2<String, Object>> tags, IEnumerable<ActivityLink> links, DateTimeOffset startTime, ActivityTagsCollection samplerTags, ActivitySamplingResult request, bool startIt, ActivityIdFormat idFormat) { }

	protected override void Dispose(bool disposing) { }

	public override void Dispose() { }

	private string GenerateHierarchicalId() { }

	private static string GenerateRootId() { }

	private void GenerateW3CId() { }

	public ActivityTraceFlags get_ActivityTraceFlags() { }

	public ActivityContext get_Context() { }

	[NullableContext(2)]
	public static Activity get_Current() { }

	public static ActivityIdFormat get_DefaultIdFormat() { }

	[CompilerGenerated]
	public TimeSpan get_Duration() { }

	[CompilerGenerated]
	public static bool get_ForceDefaultIdFormat() { }

	[NullableContext(2)]
	public string get_Id() { }

	public ActivityIdFormat get_IdFormat() { }

	private bool get_IsFinished() { }

	[CompilerGenerated]
	[NullableContext(2)]
	public Activity get_Parent() { }

	[NullableContext(2)]
	public string get_ParentId() { }

	[CompilerGenerated]
	public ActivitySource get_Source() { }

	public ActivitySpanId get_SpanId() { }

	[CompilerGenerated]
	public DateTime get_StartTimeUtc() { }

	public ActivityTraceId get_TraceId() { }

	[CompilerGenerated]
	[NullableContext(2)]
	public static Func<ActivityTraceId> get_TraceIdGenerator() { }

	[NullableContext(2)]
	public string get_TraceStateString() { }

	private bool get_W3CIdFlagsSet() { }

	private static long GetRandomNumber() { }

	internal static DateTime GetUtcNow() { }

	private static bool IsW3CId(string id) { }

	private static void NotifyError(Exception exception) { }

	public void set_ActivityTraceFlags(ActivityTraceFlags value) { }

	[CompilerGenerated]
	private void set_Duration(TimeSpan value) { }

	private void set_IdFormat(ActivityIdFormat value) { }

	[CompilerGenerated]
	public void set_IsAllDataRequested(bool value) { }

	private void set_IsFinished(bool value) { }

	[CompilerGenerated]
	private void set_Kind(ActivityKind value) { }

	[CompilerGenerated]
	private void set_Parent(Activity value) { }

	[CompilerGenerated]
	private void set_Source(ActivitySource value) { }

	[CompilerGenerated]
	private void set_StartTimeUtc(DateTime value) { }

	private static void SetCurrent(Activity activity) { }

	public Activity SetEndTime(DateTime endTimeUtc) { }

	public Activity Start() { }

	public void Stop() { }

	internal static bool TryConvertIdToContext(string traceParent, string traceState, out ActivityContext context) { }

	private void TrySetTraceFlagsFromParent() { }

	private bool TrySetTraceIdFromParent() { }

}

