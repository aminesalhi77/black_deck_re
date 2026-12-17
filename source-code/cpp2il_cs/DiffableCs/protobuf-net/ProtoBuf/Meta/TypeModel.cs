namespace ProtoBuf.Meta;

public abstract class TypeModel
{
	private class DeserializeItemsIterator : IEnumerator, IEnumerable
	{
		private bool haveObject; //Field offset: 0x10
		private object current; //Field offset: 0x18
		private readonly Stream source; //Field offset: 0x20
		private readonly Type type; //Field offset: 0x28
		private readonly PrefixStyle style; //Field offset: 0x30
		private readonly int expectedField; //Field offset: 0x34
		private readonly TypeResolver resolver; //Field offset: 0x38
		private readonly TypeModel model; //Field offset: 0x40
		private readonly SerializationContext context; //Field offset: 0x48

		public override object Current
		{
			 get { } //Length: 8
		}

		public DeserializeItemsIterator(TypeModel model, Stream source, Type type, PrefixStyle style, int expectedField, TypeResolver resolver, SerializationContext context) { }

		public override object get_Current() { }

		public override bool MoveNext() { }

		private override IEnumerator System.Collections.IEnumerable.GetEnumerator() { }

		private override void System.Collections.IEnumerator.Reset() { }

	}

	private sealed class DeserializeItemsIterator : DeserializeItemsIterator, IEnumerator<T>, IDisposable, IEnumerator, IEnumerable<T>, IEnumerable
	{

		public override T Current
		{
			 get { } //Length: 180
		}

		public DeserializeItemsIterator`1(TypeModel model, Stream source, PrefixStyle style, int expectedField, SerializationContext context) { }

		public override T get_Current() { }

		private override IEnumerator<T> System.Collections.Generic.IEnumerable<T>.GetEnumerator() { }

		private override void System.IDisposable.Dispose() { }

	}

	private static readonly Type ilist; //Field offset: 0x0

	private static TypeModel() { }

	protected TypeModel() { }

	private static bool CheckDictionaryAccessors(TypeModel model, Type pair, Type value) { }

	private static object CreateListInstance(Type listType, Type itemType) { }

	internal static Exception CreateNestedListsNotSupported() { }

	public object DeepClone(object value) { }

	protected private abstract object Deserialize(int key, object value, ProtoReader source) { }

	public object Deserialize(Stream source, object value, Type type) { }

	public object Deserialize(Stream source, object value, Type type, SerializationContext context) { }

	private object DeserializeCore(ProtoReader reader, Type type, object value, bool noAutoCreate) { }

	public IEnumerable<T> DeserializeItems(Stream source, PrefixStyle style, int expectedField, SerializationContext context) { }

	public IEnumerable<T> DeserializeItems(Stream source, PrefixStyle style, int expectedField) { }

	private object DeserializeWithLengthPrefix(Stream source, object value, Type type, PrefixStyle style, int expectedField, TypeResolver resolver, out int bytesRead, out bool haveObject, SerializationContext context) { }

	protected private int GetKey(ref Type type) { }

	protected abstract int GetKeyImpl(Type type) { }

	internal static Type GetListItemType(TypeModel model, Type listType) { }

	private WireType GetWireType(ProtoTypeCode code, DataFormat format, ref Type type, out int modelKey) { }

	public bool IsDefined(Type type) { }

	protected private Type MapType(Type type) { }

	protected private override Type MapType(Type type, bool demand) { }

	private bool PrepareDeserialize(object value, ref Type type) { }

	internal static MethodInfo ResolveListAdd(TypeModel model, Type listType, Type itemType, out bool isList) { }

	protected private static Type ResolveProxies(Type type) { }

	public void Serialize(Stream dest, object value, SerializationContext context) { }

	public void Serialize(Stream dest, object value) { }

	protected private abstract void Serialize(int key, object value, ProtoWriter dest) { }

	private void SerializeCore(ProtoWriter writer, object value) { }

	private static void TestEnumerableListPatterns(TypeModel model, BasicList candidates, Type iType) { }

	public static void ThrowCannotCreateInstance(Type type) { }

	protected private static void ThrowUnexpectedSubtype(Type expected, Type actual) { }

	protected private static void ThrowUnexpectedType(Type type) { }

	internal bool TryDeserializeAuxiliaryType(ProtoReader reader, DataFormat format, int tag, Type type, ref object value, bool skipOtherFields, bool asListItem, bool autoCreate, bool insideList) { }

	private bool TryDeserializeList(TypeModel model, ProtoReader reader, DataFormat format, int tag, Type listType, Type itemType, ref object value) { }

	internal bool TrySerializeAuxiliaryType(ProtoWriter writer, Type type, DataFormat format, int tag, object value, bool isInsideList) { }

}

