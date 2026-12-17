namespace Grpc.Net.Client.Configuration;

[Nullable(0)]
[NullableContext(1)]
public abstract class ConfigObject : IConfigValue
{
	[CompilerGenerated]
	private readonly IDictionary<String, Object> <Inner>k__BackingField; //Field offset: 0x10

	private override object Grpc.Net.Client.Internal.Configuration.IConfigValue.Inner
	{
		private get { } //Length: 8
	}

	public IDictionary<String, Object> Inner
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	internal ConfigObject() { }

	internal ConfigObject(IDictionary<String, Object> inner) { }

	[CompilerGenerated]
	public IDictionary<String, Object> get_Inner() { }

	[NullableContext(2)]
	internal T GetValue(string key) { }

	private override object Grpc.Net.Client.Internal.Configuration.IConfigValue.get_Inner() { }

	[NullableContext(2)]
	internal void SetValue(string key, T value) { }

}

