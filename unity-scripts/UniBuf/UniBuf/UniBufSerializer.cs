using System;
using System.Collections.Generic;
using System.IO;
using System.Runtime.Serialization;
using System.Xml;
using System.Xml.Serialization;
using ProtoBuf;
using ProtoBuf.Meta;

namespace UniBuf;

public static class UniBufSerializer
{
	public static class NonGeneric
	{
		public static object DeepClone(object instance)
		{
			return null;
		}

		public static void Serialize(Stream dest, object instance)
		{
		}

		public static object Deserialize(Type type, Stream source)
		{
			return null;
		}

		public static object Merge(Stream source, object instance)
		{
			return null;
		}

		public static bool CanSerialize(Type type)
		{
			return false;
		}
	}

	public const string TYPE_MODEL_NAME = "UniBufTypeModel";

	private static TypeModel _typeModel;

	public static TypeModel TypeModel => null;

	static UniBufSerializer()
	{
	}

	public static T DeepClone<T>(T instance) where T : notnull
	{
		return default;
	}

	public static T Merge<T>(Stream source, T instance) where T : notnull
	{
		return default;
	}

	public static T Deserialize<T>(Stream source) where T : notnull
	{
		return default;
	}

	public static void Serialize<T>(Stream destination, T instance) where T : notnull
	{
	}

	public static TTo ChangeType<TFrom, TTo>(TFrom instance) where TFrom : notnull where TTo : notnull
	{
		return default;
	}

	public static void Serialize<T>(SerializationInfo info, T instance) where T : class, ISerializable
	{
	}

	public static void Serialize<T>(SerializationInfo info, StreamingContext context, T instance) where T : class, ISerializable
	{
	}

	public static void Serialize<T>(XmlWriter writer, T instance) where T : notnull, IXmlSerializable
	{
	}

	public static void Merge<T>(XmlReader reader, T instance) where T : notnull, IXmlSerializable
	{
	}

	public static void Merge<T>(SerializationInfo info, T instance) where T : class, ISerializable
	{
	}

	public static void Merge<T>(SerializationInfo info, StreamingContext context, T instance) where T : class, ISerializable
	{
	}

	public static IEnumerable<T> DeserializeItems<T>(Stream source, PrefixStyle style, int fieldNumber) where T : notnull
	{
		return null;
	}

	public static bool TryReadLengthPrefix(Stream source, PrefixStyle style, out int length)
	{
		length = default;
		return false;
	}

	public static bool TryReadLengthPrefix(byte[] buffer, int index, int count, PrefixStyle style, out int length)
	{
		length = default;
		return false;
	}
}
