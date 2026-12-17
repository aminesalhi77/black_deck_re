namespace Sentry.Protocol;

[Nullable(0)]
[NullableContext(2)]
public sealed class OperatingSystem : ISentryJsonSerializable, ICloneable<OperatingSystem>, IUpdatable<OperatingSystem>, IUpdatable
{
	[CompilerGenerated]
	private string <Name>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private string <Version>k__BackingField; //Field offset: 0x18
	[CompilerGenerated]
	private string <RawDescription>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	private string <Build>k__BackingField; //Field offset: 0x28
	[CompilerGenerated]
	private string <KernelVersion>k__BackingField; //Field offset: 0x30
	[CompilerGenerated]
	private Nullable<Boolean> <Rooted>k__BackingField; //Field offset: 0x38

	public string Build
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 8
	}

	public string KernelVersion
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 8
	}

	public string Name
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 8
	}

	public string RawDescription
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 8
	}

	public Nullable<Boolean> Rooted
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 8
	}

	public string Version
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 8
	}

	public OperatingSystem() { }

	[NullableContext(1)]
	public static OperatingSystem FromJson(JsonElement json) { }

	[CompilerGenerated]
	public string get_Build() { }

	[CompilerGenerated]
	public string get_KernelVersion() { }

	[CompilerGenerated]
	public string get_Name() { }

	[CompilerGenerated]
	public string get_RawDescription() { }

	[CompilerGenerated]
	public Nullable<Boolean> get_Rooted() { }

	[CompilerGenerated]
	public string get_Version() { }

	[NullableContext(1)]
	private override OperatingSystem Sentry.Internal.ICloneable<Sentry.Protocol.OperatingSystem>.Clone() { }

	[NullableContext(1)]
	private override void Sentry.Internal.IUpdatable.UpdateFrom(object source) { }

	[NullableContext(1)]
	private override void Sentry.Internal.IUpdatable<Sentry.Protocol.OperatingSystem>.UpdateFrom(OperatingSystem source) { }

	[CompilerGenerated]
	public void set_Build(string value) { }

	[CompilerGenerated]
	public void set_KernelVersion(string value) { }

	[CompilerGenerated]
	public void set_Name(string value) { }

	[CompilerGenerated]
	public void set_RawDescription(string value) { }

	[CompilerGenerated]
	public void set_Rooted(Nullable<Boolean> value) { }

	[CompilerGenerated]
	public void set_Version(string value) { }

	[NullableContext(1)]
	public override void WriteTo(Utf8JsonWriter writer, IDiagnosticLogger _) { }

}

