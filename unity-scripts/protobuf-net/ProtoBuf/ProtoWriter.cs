using System;
using System.IO;
using System.Text;
using ProtoBuf.Meta;

namespace ProtoBuf;

public sealed class ProtoWriter : IDisposable
{
	private Stream dest;

	private TypeModel model;

	private readonly NetObjectCache netCache;

	private int fieldNumber;

	private int flushLock;

	private WireType wireType;

	private int depth;

	private MutableList recursionStack;

	private readonly SerializationContext context;

	private byte[] ioBuffer;

	private int ioIndex;

	private int position;

	private static readonly UTF8Encoding encoding;

	private int packedFieldNumber;

	internal NetObjectCache NetCache => null;

	internal WireType WireType => WireType.Variant;

	public static void WriteFieldHeader(int fieldNumber, WireType wireType, ProtoWriter writer)
	{
	}

	internal static void WriteHeaderCore(int fieldNumber, WireType wireType, ProtoWriter writer)
	{
	}

	public static void WriteBytes(byte[] data, ProtoWriter writer)
	{
	}

	public static void WriteBytes(byte[] data, int offset, int length, ProtoWriter writer)
	{
	}

	private static void IncrementedAndReset(int length, ProtoWriter writer)
	{
	}

	public static SubItemToken StartSubItem(object instance, ProtoWriter writer)
	{
		return default;
	}

	private void CheckRecursionStackAndPush(object instance)
	{
	}

	private void PopRecursionStack()
	{
	}

	private static SubItemToken StartSubItem(object instance, ProtoWriter writer, bool allowFixed)
	{
		return default;
	}

	public static void EndSubItem(SubItemToken token, ProtoWriter writer)
	{
	}

	private static void EndSubItem(SubItemToken token, ProtoWriter writer, PrefixStyle style)
	{
	}

	public ProtoWriter(Stream dest, TypeModel model, SerializationContext context)
	{
	}

	void IDisposable.Dispose()
	{
	}

	private void Dispose()
	{
	}

	private static void DemandSpace(int required, ProtoWriter writer)
	{
	}

	public void Close()
	{
	}

	internal static void Flush(ProtoWriter writer)
	{
	}

	private static void WriteUInt32Variant(uint value, ProtoWriter writer)
	{
	}

	internal static uint Zig(int value)
	{
		return 0u;
	}

	internal static ulong Zig(long value)
	{
		return 0uL;
	}

	private static void WriteUInt64Variant(ulong value, ProtoWriter writer)
	{
	}

	public static void WriteString(string value, ProtoWriter writer)
	{
	}

	public static void WriteUInt64(ulong value, ProtoWriter writer)
	{
	}

	public static void WriteInt64(long value, ProtoWriter writer)
	{
	}

	public static void WriteUInt32(uint value, ProtoWriter writer)
	{
	}

	public static void WriteInt16(short value, ProtoWriter writer)
	{
	}

	public static void WriteUInt16(ushort value, ProtoWriter writer)
	{
	}

	public static void WriteByte(byte value, ProtoWriter writer)
	{
	}

	public static void WriteSByte(sbyte value, ProtoWriter writer)
	{
	}

	private static void WriteInt32ToBuffer(int value, byte[] buffer, int index)
	{
	}

	public static void WriteInt32(int value, ProtoWriter writer)
	{
	}

	public static void WriteDouble(double value, ProtoWriter writer)
	{
	}

	public static void WriteSingle(float value, ProtoWriter writer)
	{
	}

	internal static Exception CreateException(ProtoWriter writer)
	{
		return null;
	}

	public static void WriteBoolean(bool value, ProtoWriter writer)
	{
	}

	public void SetRootObject(object value)
	{
	}
}
