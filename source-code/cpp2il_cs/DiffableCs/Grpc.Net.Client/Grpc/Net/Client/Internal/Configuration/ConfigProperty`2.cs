namespace Grpc.Net.Client.Internal.Configuration;

[Nullable(0)]
[NullableContext(1)]
internal sealed class ConfigProperty
{
	[Nullable(2)]
	private TValue _value; //Field offset: 0x0
	[Nullable(new IL2CPP_TYPE_U1[] {1, 2, 2})]
	private readonly Func<TInner, TValue> _valueFactory; //Field offset: 0x0
	private readonly string _key; //Field offset: 0x0

	public ConfigProperty`2(Func<TInner, TValue> valueFactory, string key) { }

	public TValue GetValue(ConfigObject inner) { }

	public void SetValue(ConfigObject inner, TValue value) { }

}

