namespace Sentry;

[Nullable(0)]
[NullableContext(1)]
public sealed class SentryPackage : ISentryJsonSerializable
{
	[CompilerGenerated]
	private readonly string <Name>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private readonly string <Version>k__BackingField; //Field offset: 0x18

	public string Name
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public string Version
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public SentryPackage(string name, string version) { }

	[NullableContext(2)]
	public virtual bool Equals(object obj) { }

	public static SentryPackage FromJson(JsonElement json) { }

	[CompilerGenerated]
	public string get_Name() { }

	[CompilerGenerated]
	public string get_Version() { }

	public virtual int GetHashCode() { }

	public override void WriteTo(Utf8JsonWriter writer, IDiagnosticLogger logger) { }

}

