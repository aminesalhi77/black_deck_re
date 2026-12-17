namespace Sentry.Protocol;

[Nullable(0)]
[NullableContext(1)]
public sealed class Browser : ISentryJsonSerializable, ICloneable<Browser>, IUpdatable<Browser>, IUpdatable
{
	[CompilerGenerated]
	[Nullable(2)]
	private string <Name>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	[Nullable(2)]
	private string <Version>k__BackingField; //Field offset: 0x18

	[Nullable(2)]
	public string Name
	{
		[CompilerGenerated]
		[NullableContext(2)]
		 get { } //Length: 8
		[CompilerGenerated]
		[NullableContext(2)]
		 set { } //Length: 8
	}

	[Nullable(2)]
	public string Version
	{
		[CompilerGenerated]
		[NullableContext(2)]
		 get { } //Length: 8
		[CompilerGenerated]
		[NullableContext(2)]
		 set { } //Length: 8
	}

	public Browser() { }

	public static Browser FromJson(JsonElement json) { }

	[CompilerGenerated]
	[NullableContext(2)]
	public string get_Name() { }

	[CompilerGenerated]
	[NullableContext(2)]
	public string get_Version() { }

	private override Browser Sentry.Internal.ICloneable<Sentry.Protocol.Browser>.Clone() { }

	private override void Sentry.Internal.IUpdatable.UpdateFrom(object source) { }

	private override void Sentry.Internal.IUpdatable<Sentry.Protocol.Browser>.UpdateFrom(Browser source) { }

	[CompilerGenerated]
	[NullableContext(2)]
	public void set_Name(string value) { }

	[CompilerGenerated]
	[NullableContext(2)]
	public void set_Version(string value) { }

	public override void WriteTo(Utf8JsonWriter writer, IDiagnosticLogger _) { }

}

