namespace Sentry;

[DebuggerDisplay("{GetType().Name,nq}: {EventId,nq}")]
[Nullable(0)]
[NullableContext(2)]
public sealed class SentryEvent : IEventLike, IHasTags, IHasExtra, ISentryJsonSerializable
{
	[CompilerGenerated]
	private sealed class <>c
	{
		[Nullable(0)]
		public static readonly <>c <>9; //Field offset: 0x0
		[Nullable(0)]
		public static Func<SentryException, Boolean> <>9__96_0; //Field offset: 0x8
		[Nullable(0)]
		public static Func<List`1<SentryException>, SentryValues`1<SentryException>> <>9__111_0; //Field offset: 0x10
		[Nullable(0)]
		public static Func<List`1<SentryThread>, SentryValues`1<SentryThread>> <>9__111_1; //Field offset: 0x18
		[Nullable(0)]
		public static Func<JsonElement, String> <>9__111_2; //Field offset: 0x20

		private static <>c() { }

		public <>c() { }

		[NullableContext(0)]
		internal SentryValues<SentryException> <FromJson>b__111_0(List<SentryException> v) { }

		[NullableContext(0)]
		internal SentryValues<SentryThread> <FromJson>b__111_1(List<SentryThread> v) { }

		[NullableContext(0)]
		internal string <FromJson>b__111_2(JsonElement j) { }

		[NullableContext(0)]
		internal bool <HasTerminalException>b__96_0(SentryException e) { }

	}

	[CompilerGenerated]
	private static class <>O
	{
		[Nullable(0)]
		public static Func<JsonElement, SentryId> <0>__FromJson; //Field offset: 0x0
		[Nullable(0)]
		public static Func<JsonElement, SentryMessage> <1>__FromJson; //Field offset: 0x8
		[Nullable(0)]
		public static Func<JsonElement, SentryException> <2>__FromJson; //Field offset: 0x10
		[Nullable(0)]
		public static Func<JsonElement, SentryThread> <3>__FromJson; //Field offset: 0x18
		[Nullable(0)]
		public static Func<JsonElement, SentryRequest> <4>__FromJson; //Field offset: 0x20
		[Nullable(0)]
		public static Func<JsonElement, SentryContexts> <5>__FromJson; //Field offset: 0x28
		[Nullable(0)]
		public static Func<JsonElement, SentryUser> <6>__FromJson; //Field offset: 0x30
		[Nullable(0)]
		public static Func<JsonElement, SdkVersion> <7>__FromJson; //Field offset: 0x38
		[Nullable(0)]
		public static Func<JsonElement, Breadcrumb> <8>__FromJson; //Field offset: 0x40
		[Nullable(0)]
		public static Func<JsonElement, DebugMeta> <9>__FromJson; //Field offset: 0x48

	}

	[Nullable(new IL2CPP_TYPE_U1[] {2, 1, 1})]
	private IDictionary<String, String> _modules; //Field offset: 0x10
	[CompilerGenerated]
	private readonly Exception <Exception>k__BackingField; //Field offset: 0x18
	[CompilerGenerated]
	private readonly SentryId <EventId>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	private readonly DateTimeOffset <Timestamp>k__BackingField; //Field offset: 0x30
	[CompilerGenerated]
	private SentryMessage <Message>k__BackingField; //Field offset: 0x40
	[CompilerGenerated]
	private string <Logger>k__BackingField; //Field offset: 0x48
	[CompilerGenerated]
	private string <Platform>k__BackingField; //Field offset: 0x50
	[CompilerGenerated]
	private string <ServerName>k__BackingField; //Field offset: 0x58
	[CompilerGenerated]
	private string <Release>k__BackingField; //Field offset: 0x60
	[CompilerGenerated]
	private string <Distribution>k__BackingField; //Field offset: 0x68
	[CompilerGenerated]
	[Nullable(new IL2CPP_TYPE_U1[] {2, 1})]
	private SentryValues<SentryException> <SentryExceptionValues>k__BackingField; //Field offset: 0x70
	[CompilerGenerated]
	[Nullable(new IL2CPP_TYPE_U1[] {2, 1})]
	private SentryValues<SentryThread> <SentryThreadValues>k__BackingField; //Field offset: 0x78
	private DebugMeta _debugMeta; //Field offset: 0x80
	[CompilerGenerated]
	private Nullable<SentryLevel> <Level>k__BackingField; //Field offset: 0x88
	[CompilerGenerated]
	private string <TransactionName>k__BackingField; //Field offset: 0x90
	private SentryRequest _request; //Field offset: 0x98
	[Nullable(1)]
	private readonly SentryContexts _contexts; //Field offset: 0xA0
	private SentryUser _user; //Field offset: 0xA8
	[CompilerGenerated]
	private string <Environment>k__BackingField; //Field offset: 0xB0
	[CompilerGenerated]
	[Nullable(1)]
	private SdkVersion <Sdk>k__BackingField; //Field offset: 0xB8
	[Nullable(new IL2CPP_TYPE_U1[] {2, 1})]
	private IReadOnlyList<String> _fingerprint; //Field offset: 0xC0
	[Nullable(new IL2CPP_TYPE_U1[] {2, 1})]
	private List<Breadcrumb> _breadcrumbs; //Field offset: 0xC8
	[Nullable(new IL2CPP_TYPE_U1[] {2, 1, 2})]
	private Dictionary<String, Object> _extra; //Field offset: 0xD0
	[Nullable(new IL2CPP_TYPE_U1[] {2, 1, 1})]
	private Dictionary<String, String> _tags; //Field offset: 0xD8
	[CompilerGenerated]
	private DynamicSamplingContext <DynamicSamplingContext>k__BackingField; //Field offset: 0xE0

	[Nullable(1)]
	public override IReadOnlyCollection<Breadcrumb> Breadcrumbs
	{
		[NullableContext(1)]
		 get { } //Length: 132
	}

	[Nullable(1)]
	public override SentryContexts Contexts
	{
		[NullableContext(1)]
		 get { } //Length: 8
		[NullableContext(1)]
		 set { } //Length: 24
	}

	[Nullable(new IL2CPP_TYPE_U1[] {2, 1})]
	public List<DebugImage> DebugImages
	{
		 get { } //Length: 24
		 set { } //Length: 132
	}

	public override string Distribution
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 8
	}

	internal DynamicSamplingContext DynamicSamplingContext
	{
		[CompilerGenerated]
		internal get { } //Length: 8
		[CompilerGenerated]
		internal set { } //Length: 8
	}

	public override string Environment
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 8
	}

	public SentryId EventId
	{
		[CompilerGenerated]
		 get { } //Length: 12
	}

	public Exception Exception
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	[Nullable(new IL2CPP_TYPE_U1[] {1, 1, 2})]
	public override IReadOnlyDictionary<String, Object> Extra
	{
		 get { } //Length: 132
	}

	[Nullable(1)]
	public override IReadOnlyList<String> Fingerprint
	{
		[NullableContext(1)]
		 get { } //Length: 152
		[NullableContext(1)]
		 set { } //Length: 8
	}

	public override Nullable<SentryLevel> Level
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 8
	}

	public string Logger
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 8
	}

	public SentryMessage Message
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 8
	}

	[Nullable(1)]
	public IDictionary<String, String> Modules
	{
		[NullableContext(1)]
		 get { } //Length: 132
	}

	public string Platform
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 8
	}

	public override string Release
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 8
	}

	[Nullable(1)]
	public override SentryRequest Request
	{
		[NullableContext(1)]
		 get { } //Length: 112
	}

	[Nullable(1)]
	public internal override SdkVersion Sdk
	{
		[CompilerGenerated]
		[NullableContext(1)]
		 get { } //Length: 8
		[CompilerGenerated]
		[NullableContext(1)]
		internal set { } //Length: 8
	}

	[Nullable(new IL2CPP_TYPE_U1[] {2, 1})]
	public IEnumerable<SentryException> SentryExceptions
	{
		 get { } //Length: 172
		 set { } //Length: 144
	}

	[Nullable(new IL2CPP_TYPE_U1[] {2, 1})]
	internal SentryValues<SentryException> SentryExceptionValues
	{
		[CompilerGenerated]
		internal get { } //Length: 8
		[CompilerGenerated]
		internal set { } //Length: 8
	}

	[Nullable(new IL2CPP_TYPE_U1[] {2, 1})]
	public IEnumerable<SentryThread> SentryThreads
	{
		 get { } //Length: 172
		 set { } //Length: 144
	}

	[Nullable(new IL2CPP_TYPE_U1[] {2, 1})]
	private SentryValues<SentryThread> SentryThreadValues
	{
		[CompilerGenerated]
		private get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 8
	}

	public string ServerName
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 8
	}

	[Nullable(1)]
	public override IReadOnlyDictionary<String, String> Tags
	{
		[NullableContext(1)]
		 get { } //Length: 132
	}

	public DateTimeOffset Timestamp
	{
		[CompilerGenerated]
		 get { } //Length: 12
	}

	public override string TransactionName
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 8
	}

	[Nullable(1)]
	public override SentryUser User
	{
		[NullableContext(1)]
		 get { } //Length: 112
	}

	internal SentryEvent(Exception exception = null, Nullable<DateTimeOffset> timestamp = null, SentryId eventId = null) { }

	public SentryEvent(Exception exception) { }

	public SentryEvent() { }

	[NullableContext(1)]
	public override void AddBreadcrumb(Breadcrumb breadcrumb) { }

	[NullableContext(1)]
	internal static SentryEvent FromJson(JsonElement json, Exception exception) { }

	[NullableContext(1)]
	public static SentryEvent FromJson(JsonElement json) { }

	[NullableContext(1)]
	public override IReadOnlyCollection<Breadcrumb> get_Breadcrumbs() { }

	[NullableContext(1)]
	public override SentryContexts get_Contexts() { }

	public List<DebugImage> get_DebugImages() { }

	[CompilerGenerated]
	public override string get_Distribution() { }

	[CompilerGenerated]
	internal DynamicSamplingContext get_DynamicSamplingContext() { }

	[CompilerGenerated]
	public override string get_Environment() { }

	[CompilerGenerated]
	public SentryId get_EventId() { }

	[CompilerGenerated]
	public Exception get_Exception() { }

	public override IReadOnlyDictionary<String, Object> get_Extra() { }

	[NullableContext(1)]
	public override IReadOnlyList<String> get_Fingerprint() { }

	[CompilerGenerated]
	public override Nullable<SentryLevel> get_Level() { }

	[CompilerGenerated]
	public string get_Logger() { }

	[CompilerGenerated]
	public SentryMessage get_Message() { }

	[NullableContext(1)]
	public IDictionary<String, String> get_Modules() { }

	[CompilerGenerated]
	public string get_Platform() { }

	[CompilerGenerated]
	public override string get_Release() { }

	[NullableContext(1)]
	public override SentryRequest get_Request() { }

	[CompilerGenerated]
	[NullableContext(1)]
	public override SdkVersion get_Sdk() { }

	public IEnumerable<SentryException> get_SentryExceptions() { }

	[CompilerGenerated]
	internal SentryValues<SentryException> get_SentryExceptionValues() { }

	public IEnumerable<SentryThread> get_SentryThreads() { }

	[CompilerGenerated]
	private SentryValues<SentryThread> get_SentryThreadValues() { }

	[CompilerGenerated]
	public string get_ServerName() { }

	[NullableContext(1)]
	public override IReadOnlyDictionary<String, String> get_Tags() { }

	[CompilerGenerated]
	public DateTimeOffset get_Timestamp() { }

	[CompilerGenerated]
	public override string get_TransactionName() { }

	[NullableContext(1)]
	public override SentryUser get_User() { }

	internal bool HasException() { }

	internal bool HasTerminalException() { }

	internal void Redact() { }

	[NullableContext(1)]
	public override void set_Contexts(SentryContexts value) { }

	public void set_DebugImages(List<DebugImage> value) { }

	[CompilerGenerated]
	public override void set_Distribution(string value) { }

	[CompilerGenerated]
	internal void set_DynamicSamplingContext(DynamicSamplingContext value) { }

	[CompilerGenerated]
	public override void set_Environment(string value) { }

	[NullableContext(1)]
	public override void set_Fingerprint(IReadOnlyList<String> value) { }

	[CompilerGenerated]
	public override void set_Level(Nullable<SentryLevel> value) { }

	[CompilerGenerated]
	public void set_Logger(string value) { }

	[CompilerGenerated]
	public void set_Message(SentryMessage value) { }

	[CompilerGenerated]
	public void set_Platform(string value) { }

	[CompilerGenerated]
	public override void set_Release(string value) { }

	[CompilerGenerated]
	[NullableContext(1)]
	internal void set_Sdk(SdkVersion value) { }

	public void set_SentryExceptions(IEnumerable<SentryException> value) { }

	[CompilerGenerated]
	internal void set_SentryExceptionValues(SentryValues<SentryException> value) { }

	public void set_SentryThreads(IEnumerable<SentryThread> value) { }

	[CompilerGenerated]
	private void set_SentryThreadValues(SentryValues<SentryThread> value) { }

	[CompilerGenerated]
	public void set_ServerName(string value) { }

	[CompilerGenerated]
	public override void set_TransactionName(string value) { }

	[NullableContext(1)]
	public override void SetExtra(string key, object value) { }

	[NullableContext(1)]
	public override void SetTag(string key, string value) { }

	[NullableContext(1)]
	public override void WriteTo(Utf8JsonWriter writer, IDiagnosticLogger logger) { }

}

