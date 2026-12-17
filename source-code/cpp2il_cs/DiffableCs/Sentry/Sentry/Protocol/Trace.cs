namespace Sentry.Protocol;

[Nullable(0)]
[NullableContext(1)]
public class Trace : ITraceContext, ISentryJsonSerializable, ICloneable<Trace>, IUpdatable<Trace>, IUpdatable
{
	[CompilerGenerated]
	private static class <>O
	{
		[Nullable(0)]
		public static Func<JsonElement, SpanId> <0>__FromJson; //Field offset: 0x0
		[Nullable(0)]
		public static Func<JsonElement, SentryId> <1>__FromJson; //Field offset: 0x8

	}

	[CompilerGenerated]
	private SpanId <SpanId>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private Nullable<SpanId> <ParentSpanId>k__BackingField; //Field offset: 0x18
	[CompilerGenerated]
	private SentryId <TraceId>k__BackingField; //Field offset: 0x28
	[CompilerGenerated]
	private string <Operation>k__BackingField; //Field offset: 0x38
	[Nullable(2)]
	private string _origin; //Field offset: 0x40
	[CompilerGenerated]
	[Nullable(2)]
	private string <Description>k__BackingField; //Field offset: 0x48
	[CompilerGenerated]
	private Nullable<SpanStatus> <Status>k__BackingField; //Field offset: 0x50
	[CompilerGenerated]
	private Nullable<Boolean> <IsSampled>k__BackingField; //Field offset: 0x58
	[Nullable(new IL2CPP_TYPE_U1[] {1, 1, 2})]
	private Dictionary<String, Object> _data; //Field offset: 0x60

	[Nullable(new IL2CPP_TYPE_U1[] {1, 1, 2})]
	public IReadOnlyDictionary<String, Object> Data
	{
		 get { } //Length: 8
	}

	[Nullable(2)]
	public override string Description
	{
		[CompilerGenerated]
		[NullableContext(2)]
		 get { } //Length: 8
		[CompilerGenerated]
		[NullableContext(2)]
		 set { } //Length: 8
	}

	public internal override Nullable<Boolean> IsSampled
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		internal set { } //Length: 8
	}

	public override string Operation
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 8
	}

	[Nullable(2)]
	public internal override string Origin
	{
		[NullableContext(2)]
		 get { } //Length: 8
		[NullableContext(2)]
		internal set { } //Length: 192
	}

	public override Nullable<SpanId> ParentSpanId
	{
		[CompilerGenerated]
		 get { } //Length: 12
		[CompilerGenerated]
		 set { } //Length: 8
	}

	public override SpanId SpanId
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 8
	}

	public override Nullable<SpanStatus> Status
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 8
	}

	public override SentryId TraceId
	{
		[CompilerGenerated]
		 get { } //Length: 12
		[CompilerGenerated]
		 set { } //Length: 8
	}

	public Trace() { }

	public static Trace FromJson(JsonElement json) { }

	public IReadOnlyDictionary<String, Object> get_Data() { }

	[CompilerGenerated]
	[NullableContext(2)]
	public override string get_Description() { }

	[CompilerGenerated]
	public override Nullable<Boolean> get_IsSampled() { }

	[CompilerGenerated]
	public override string get_Operation() { }

	[NullableContext(2)]
	public override string get_Origin() { }

	[CompilerGenerated]
	public override Nullable<SpanId> get_ParentSpanId() { }

	[CompilerGenerated]
	public override SpanId get_SpanId() { }

	[CompilerGenerated]
	public override Nullable<SpanStatus> get_Status() { }

	[CompilerGenerated]
	public override SentryId get_TraceId() { }

	private override Trace Sentry.Internal.ICloneable<Sentry.Protocol.Trace>.Clone() { }

	private override void Sentry.Internal.IUpdatable.UpdateFrom(object source) { }

	private override void Sentry.Internal.IUpdatable<Sentry.Protocol.Trace>.UpdateFrom(Trace source) { }

	[CompilerGenerated]
	[NullableContext(2)]
	public void set_Description(string value) { }

	[CompilerGenerated]
	internal void set_IsSampled(Nullable<Boolean> value) { }

	[CompilerGenerated]
	public void set_Operation(string value) { }

	[NullableContext(2)]
	internal void set_Origin(string value) { }

	[CompilerGenerated]
	public void set_ParentSpanId(Nullable<SpanId> value) { }

	[CompilerGenerated]
	public void set_SpanId(SpanId value) { }

	[CompilerGenerated]
	public void set_Status(Nullable<SpanStatus> value) { }

	[CompilerGenerated]
	public void set_TraceId(SentryId value) { }

	public void SetData(string key, object value) { }

	public override void WriteTo(Utf8JsonWriter writer, IDiagnosticLogger logger) { }

}

