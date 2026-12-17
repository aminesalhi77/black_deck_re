namespace Sentry.Protocol;

[Nullable(0)]
[NullableContext(2)]
public sealed class Runtime : ISentryJsonSerializable, ICloneable<Runtime>, IUpdatable<Runtime>, IUpdatable
{
	[CompilerGenerated]
	private string <Name>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private string <Version>k__BackingField; //Field offset: 0x18
	[CompilerGenerated]
	private string <RawDescription>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	private string <Identifier>k__BackingField; //Field offset: 0x28
	[CompilerGenerated]
	private string <Build>k__BackingField; //Field offset: 0x30

	public string Build
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 8
	}

	public string Identifier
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

	public string Version
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 8
	}

	public Runtime() { }

	[NullableContext(1)]
	public static Runtime FromJson(JsonElement json) { }

	[CompilerGenerated]
	public string get_Build() { }

	[CompilerGenerated]
	public string get_Identifier() { }

	[CompilerGenerated]
	public string get_Name() { }

	[CompilerGenerated]
	public string get_RawDescription() { }

	[CompilerGenerated]
	public string get_Version() { }

	[NullableContext(1)]
	private override Runtime Sentry.Internal.ICloneable<Sentry.Protocol.Runtime>.Clone() { }

	[NullableContext(1)]
	private override void Sentry.Internal.IUpdatable.UpdateFrom(object source) { }

	[NullableContext(1)]
	private override void Sentry.Internal.IUpdatable<Sentry.Protocol.Runtime>.UpdateFrom(Runtime source) { }

	[CompilerGenerated]
	public void set_Build(string value) { }

	[CompilerGenerated]
	public void set_Identifier(string value) { }

	[CompilerGenerated]
	public void set_Name(string value) { }

	[CompilerGenerated]
	public void set_RawDescription(string value) { }

	[CompilerGenerated]
	public void set_Version(string value) { }

	[NullableContext(1)]
	public override void WriteTo(Utf8JsonWriter writer, IDiagnosticLogger _) { }

}

