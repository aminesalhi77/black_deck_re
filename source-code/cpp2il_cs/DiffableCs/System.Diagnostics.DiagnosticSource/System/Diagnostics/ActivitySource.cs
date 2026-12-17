namespace System.Diagnostics;

[Nullable(0)]
[NullableContext(1)]
public sealed class ActivitySource : IDisposable
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static Action<ActivityListener, Object> <>9__3_0; //Field offset: 0x8
		public static Function<ActivityListener, String> <>9__18_0; //Field offset: 0x10
		public static Function<ActivityListener, ActivityContext> <>9__18_1; //Field offset: 0x18
		public static Action<ActivitySource, Object> <>9__23_0; //Field offset: 0x20
		public static Action<ActivityListener, Object> <>9__24_0; //Field offset: 0x28
		public static Action<ActivityListener, Object> <>9__25_0; //Field offset: 0x30

		private static <>c() { }

		public <>c() { }

		internal void <.ctor>b__3_0(ActivityListener listener, object source) { }

		internal void <CreateActivity>b__18_0(ActivityListener listener, ref ActivityCreationOptions<String>& data, ref ActivitySamplingResult result, ref ActivityCreationOptions<ActivityContext>& dataWithContext) { }

		internal void <CreateActivity>b__18_1(ActivityListener listener, ref ActivityCreationOptions<ActivityContext>& data, ref ActivitySamplingResult result, ref ActivityCreationOptions<ActivityContext>& unused) { }

		internal void <DetachListener>b__23_0(ActivitySource source, object obj) { }

		internal void <NotifyActivityStart>b__24_0(ActivityListener listener, object obj) { }

		internal void <NotifyActivityStop>b__25_0(ActivityListener listener, object obj) { }

	}

	public sealed class Function : MulticastDelegate
	{

		public Function`2(object object, IntPtr method) { }

		public override void Invoke(T item, ref ActivityCreationOptions<TParent>& data, ref ActivitySamplingResult samplingResult, ref ActivityCreationOptions<ActivityContext>& dataWithContext) { }

	}

	private static readonly SynchronizedList<ActivitySource> s_activeSources; //Field offset: 0x0
	private static readonly SynchronizedList<ActivityListener> s_allListeners; //Field offset: 0x8
	private SynchronizedList<ActivityListener> _listeners; //Field offset: 0x10
	[CompilerGenerated]
	private readonly string <Name>k__BackingField; //Field offset: 0x18
	[CompilerGenerated]
	private readonly string <Version>k__BackingField; //Field offset: 0x20

	private static ActivitySource() { }

	public ActivitySource(string name, string version = "") { }

	internal void AddListener(ActivityListener listener) { }

	public Activity CreateActivity(string name, ActivityKind kind) { }

	private Activity CreateActivity(string name, ActivityKind kind, ActivityContext context, string parentId, IEnumerable<KeyValuePair`2<String, Object>> tags, IEnumerable<ActivityLink> links, DateTimeOffset startTime, bool startIt = true, ActivityIdFormat idFormat = 0) { }

	internal static void DetachListener(ActivityListener listener) { }

	public override void Dispose() { }

	public bool HasListeners() { }

	internal void NotifyActivityStart(Activity activity) { }

	internal void NotifyActivityStop(Activity activity) { }

}

