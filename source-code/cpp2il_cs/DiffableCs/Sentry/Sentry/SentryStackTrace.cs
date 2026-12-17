namespace Sentry;

[Nullable(0)]
[NullableContext(1)]
public class SentryStackTrace : ISentryJsonSerializable
{
	[CompilerGenerated]
	private static class <>O
	{
		[Nullable(0)]
		public static Func<JsonElement, SentryStackFrame> <0>__FromJson; //Field offset: 0x0

	}

	[CompilerGenerated]
	[Nullable(new IL2CPP_TYPE_U1[] {2, 1})]
	private IList<SentryStackFrame> <InternalFrames>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private Nullable<InstructionAddressAdjustment> <AddressAdjustment>k__BackingField; //Field offset: 0x18

	public Nullable<InstructionAddressAdjustment> AddressAdjustment
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 8
	}

	public IList<SentryStackFrame> Frames
	{
		 get { } //Length: 132
		 set { } //Length: 8
	}

	[Nullable(new IL2CPP_TYPE_U1[] {2, 1})]
	internal IList<SentryStackFrame> InternalFrames
	{
		[CompilerGenerated]
		internal get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 8
	}

	public SentryStackTrace() { }

	public static SentryStackTrace FromJson(JsonElement json) { }

	[CompilerGenerated]
	public Nullable<InstructionAddressAdjustment> get_AddressAdjustment() { }

	public IList<SentryStackFrame> get_Frames() { }

	[CompilerGenerated]
	internal IList<SentryStackFrame> get_InternalFrames() { }

	[CompilerGenerated]
	public void set_AddressAdjustment(Nullable<InstructionAddressAdjustment> value) { }

	public void set_Frames(IList<SentryStackFrame> value) { }

	[CompilerGenerated]
	private void set_InternalFrames(IList<SentryStackFrame> value) { }

	public override void WriteTo(Utf8JsonWriter writer, IDiagnosticLogger logger) { }

}

