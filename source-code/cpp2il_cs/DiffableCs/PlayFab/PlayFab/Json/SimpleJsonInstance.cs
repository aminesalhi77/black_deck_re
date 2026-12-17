namespace PlayFab.Json;

[Nullable(0)]
[NullableContext(1)]
public class SimpleJsonInstance : ISerializerPlugin, IPlayFabPlugin
{
	[Nullable(0)]
	internal class PlayFabSimpleJsonCuztomization : PocoJsonSerializerStrategy
	{

		public PlayFabSimpleJsonCuztomization() { }

		public virtual object DeserializeObject(object value, Type type) { }

		protected virtual bool TrySerializeKnownTypes(object input, out object output) { }

	}

	public static PlayFabSimpleJsonCuztomization ApiSerializerStrategy; //Field offset: 0x0

	private static SimpleJsonInstance() { }

	public SimpleJsonInstance() { }

	public override T DeserializeObject(string json) { }

	public override T DeserializeObject(string json, object jsonSerializerStrategy) { }

	public override object DeserializeObject(string json) { }

	public override string SerializeObject(object json) { }

	public override string SerializeObject(object json, object jsonSerializerStrategy) { }

}

