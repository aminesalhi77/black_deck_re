namespace UniBuf;

[Nullable(0)]
[NullableContext(1)]
public static class UniBufSerializer
{
	[Nullable(0)]
	internal static class NonGeneric
	{

		public static bool CanSerialize(Type type) { }

		public static object DeepClone(object instance) { }

		public static object Deserialize(Type type, Stream source) { }

		public static object Merge(Stream source, object instance) { }

		public static void Serialize(Stream dest, object instance) { }

	}

	public const string TYPE_MODEL_NAME = "UniBufTypeModel"; //Field offset: 0x0
	private static TypeModel _typeModel; //Field offset: 0x0

	public static TypeModel TypeModel
	{
		 get { } //Length: 88
	}

	private static UniBufSerializer() { }

	public static TTo ChangeType(TFrom instance) { }

	public static T DeepClone(T instance) { }

	public static T Deserialize(Stream source) { }

	public static IEnumerable<T> DeserializeItems(Stream source, PrefixStyle style, int fieldNumber) { }

	public static TypeModel get_TypeModel() { }

	public static T Merge(Stream source, T instance) { }

	public static void Merge(XmlReader reader, T instance) { }

	public static void Merge(SerializationInfo info, T instance) { }

	public static void Merge(SerializationInfo info, StreamingContext context, T instance) { }

	public static void Serialize(Stream destination, T instance) { }

	public static void Serialize(SerializationInfo info, T instance) { }

	public static void Serialize(SerializationInfo info, StreamingContext context, T instance) { }

	public static void Serialize(XmlWriter writer, T instance) { }

	public static bool TryReadLengthPrefix(Stream source, PrefixStyle style, out int length) { }

	public static bool TryReadLengthPrefix(Byte[] buffer, int index, int count, PrefixStyle style, out int length) { }

}

