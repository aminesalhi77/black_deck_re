namespace Sentry.Protocol;

internal sealed class DebugMeta : ISentryJsonSerializable
{
	[CompilerGenerated]
	private static class <>O
	{
		public static Func<JsonElement, DebugImage> <0>__FromJson; //Field offset: 0x0

	}

	[CompilerGenerated]
	[Nullable(new IL2CPP_TYPE_U1[] {2, 1})]
	private List<DebugImage> <Images>k__BackingField; //Field offset: 0x10

	[Nullable(new IL2CPP_TYPE_U1[] {2, 1})]
	public List<DebugImage> Images
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 8
	}

	public DebugMeta() { }

	[NullableContext(1)]
	public static DebugMeta FromJson(JsonElement json) { }

	[CompilerGenerated]
	public List<DebugImage> get_Images() { }

	[CompilerGenerated]
	public void set_Images(List<DebugImage> value) { }

	[NullableContext(1)]
	public override void WriteTo(Utf8JsonWriter writer, IDiagnosticLogger logger) { }

}

