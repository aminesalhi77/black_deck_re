using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Reflection;

namespace ProtoBuf.Meta;

public abstract class TypeModel
{
	private class DeserializeItemsIterator : IEnumerator, IEnumerable
	{
		private bool haveObject;

		private object current;

		private readonly Stream source;

		private readonly Type type;

		private readonly PrefixStyle style;

		private readonly int expectedField;

		private readonly Serializer.TypeResolver resolver;

		private readonly TypeModel model;

		private readonly SerializationContext context;

		public object Current => null;

		IEnumerator IEnumerable.GetEnumerator()
		{
			return null;
		}

		public bool MoveNext()
		{
			return false;
		}

		void IEnumerator.Reset()
		{
		}

		public DeserializeItemsIterator(TypeModel model, Stream source, Type type, PrefixStyle style, int expectedField, Serializer.TypeResolver resolver, SerializationContext context)
		{
		}
	}

	private sealed class DeserializeItemsIterator<T> : DeserializeItemsIterator, IEnumerator<T>, IDisposable, IEnumerator, IEnumerable<T>, IEnumerable
	{
		public new T Current => default;

		IEnumerator<T> IEnumerable<T>.GetEnumerator()
		{
			return null;
		}

		void IDisposable.Dispose()
		{
		}

		public DeserializeItemsIterator(TypeModel model, Stream source, PrefixStyle style, int expectedField, SerializationContext context)
		{
		}
	}

	private static readonly Type ilist;

	protected internal Type MapType(Type type)
	{
		return null;
	}

	protected internal virtual Type MapType(Type type, bool demand)
	{
		return null;
	}

	private WireType GetWireType(ProtoTypeCode code, DataFormat format, ref Type type, out int modelKey)
	{
		modelKey = default;
		return WireType.Variant;
	}

	internal bool TrySerializeAuxiliaryType(ProtoWriter writer, Type type, DataFormat format, int tag, object value, bool isInsideList)
	{
		return false;
	}

	private void SerializeCore(ProtoWriter writer, object value)
	{
	}

	public void Serialize(Stream dest, object value)
	{
	}

	public void Serialize(Stream dest, object value, SerializationContext context)
	{
	}

	private object DeserializeWithLengthPrefix(Stream source, object value, Type type, PrefixStyle style, int expectedField, Serializer.TypeResolver resolver, out int bytesRead, out bool haveObject, SerializationContext context)
	{
		bytesRead = default;
		haveObject = default;
		return null;
	}

	public IEnumerable<T> DeserializeItems<T>(Stream source, PrefixStyle style, int expectedField)
	{
		return null;
	}

	public IEnumerable<T> DeserializeItems<T>(Stream source, PrefixStyle style, int expectedField, SerializationContext context)
	{
		return null;
	}

	public object Deserialize(Stream source, object value, Type type)
	{
		return null;
	}

	public object Deserialize(Stream source, object value, Type type, SerializationContext context)
	{
		return null;
	}

	private bool PrepareDeserialize(object value, ref Type type)
	{
		return false;
	}

	private object DeserializeCore(ProtoReader reader, Type type, object value, bool noAutoCreate)
	{
		return null;
	}

	internal static MethodInfo ResolveListAdd(TypeModel model, Type listType, Type itemType, out bool isList)
	{
		isList = default;
		return null;
	}

	internal static Type GetListItemType(TypeModel model, Type listType)
	{
		return null;
	}

	private static void TestEnumerableListPatterns(TypeModel model, BasicList candidates, Type iType)
	{
	}

	private static bool CheckDictionaryAccessors(TypeModel model, Type pair, Type value)
	{
		return false;
	}

	private bool TryDeserializeList(TypeModel model, ProtoReader reader, DataFormat format, int tag, Type listType, Type itemType, ref object value)
	{
		return false;
	}

	private static object CreateListInstance(Type listType, Type itemType)
	{
		return null;
	}

	internal bool TryDeserializeAuxiliaryType(ProtoReader reader, DataFormat format, int tag, Type type, ref object value, bool skipOtherFields, bool asListItem, bool autoCreate, bool insideList)
	{
		return false;
	}

	protected internal static Type ResolveProxies(Type type)
	{
		return null;
	}

	public bool IsDefined(Type type)
	{
		return false;
	}

	protected internal int GetKey(ref Type type)
	{
		return 0;
	}

	protected abstract int GetKeyImpl(Type type);

	protected internal abstract void Serialize(int key, object value, ProtoWriter dest);

	protected internal abstract object Deserialize(int key, object value, ProtoReader source);

	public object DeepClone(object value)
	{
		return null;
	}

	protected internal static void ThrowUnexpectedSubtype(Type expected, Type actual)
	{
	}

	protected internal static void ThrowUnexpectedType(Type type)
	{
	}

	internal static Exception CreateNestedListsNotSupported()
	{
		return null;
	}

	public static void ThrowCannotCreateInstance(Type type)
	{
	}
}
