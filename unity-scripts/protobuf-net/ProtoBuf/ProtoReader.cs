using System;
using System.Collections.Generic;
using System.IO;
using System.Text;
using ProtoBuf.Meta;

namespace ProtoBuf;

public sealed class ProtoReader : IDisposable
{
	private Stream source;

	private byte[] ioBuffer;

	private TypeModel model;

	private int fieldNumber;

	private int depth;

	private int dataRemaining;

	private int ioIndex;

	private int position;

	private int available;

	private int blockEnd;

	private WireType wireType;

	private bool isFixedLength;

	private bool internStrings;

	private NetObjectCache netCache;

	private uint trapCount;

	private SerializationContext context;

	private Dictionary<string, string> stringInterner;

	private static readonly UTF8Encoding encoding;

	private static readonly byte[] EmptyBlob;

	[ThreadStatic]
	private static ProtoReader lastReader;

	public int FieldNumber => 0;

	public WireType WireType => WireType.Variant;

	public SerializationContext Context => null;

	public int Position => 0;

	public ProtoReader(Stream source, TypeModel model, SerializationContext context, int length)
	{
	}

	private static void Init(ProtoReader reader, Stream source, TypeModel model, SerializationContext context, int length)
	{
	}

	public void Dispose()
	{
	}

	internal int TryReadUInt32VariantWithoutMoving(bool trimNegative, out uint value)
	{
		value = default;
		return 0;
	}

	private uint ReadUInt32Variant(bool trimNegative)
	{
		return 0u;
	}

	private bool TryReadUInt32Variant(out uint value)
	{
		value = default;
		return false;
	}

	public uint ReadUInt32()
	{
		return 0u;
	}

	internal void Ensure(int count, bool strict)
	{
	}

	public short ReadInt16()
	{
		return 0;
	}

	public ushort ReadUInt16()
	{
		return 0;
	}

	public byte ReadByte()
	{
		return 0;
	}

	public sbyte ReadSByte()
	{
		return 0;
	}

	public int ReadInt32()
	{
		return 0;
	}

	private static int Zag(uint ziggedValue)
	{
		return 0;
	}

	private static long Zag(ulong ziggedValue)
	{
		return 0L;
	}

	public long ReadInt64()
	{
		return 0L;
	}

	private int TryReadUInt64VariantWithoutMoving(out ulong value)
	{
		value = default;
		return 0;
	}

	private ulong ReadUInt64Variant()
	{
		return 0uL;
	}

	private string Intern(string value)
	{
		return null;
	}

	public string ReadString()
	{
		return null;
	}

	private Exception CreateWireTypeException()
	{
		return null;
	}

	private Exception CreateException(string message)
	{
		return null;
	}

	public double ReadDouble()
	{
		return 0.0;
	}

	public static void EndSubItem(SubItemToken token, ProtoReader reader)
	{
	}

	public static SubItemToken StartSubItem(ProtoReader reader)
	{
		return default;
	}

	public int ReadFieldHeader()
	{
		return 0;
	}

	public bool TryReadFieldHeader(int field)
	{
		return false;
	}

	public void Hint(WireType wireType)
	{
	}

	public void Assert(WireType wireType)
	{
	}

	public void SkipField()
	{
	}

	public ulong ReadUInt64()
	{
		return 0uL;
	}

	public float ReadSingle()
	{
		return 0f;
	}

	public bool ReadBoolean()
	{
		return false;
	}

	public static byte[] AppendBytes(byte[] value, ProtoReader reader)
	{
		return null;
	}

	private static int ReadByteOrThrow(Stream source)
	{
		return 0;
	}

	public static int ReadLengthPrefix(Stream source, bool expectHeader, PrefixStyle style, out int fieldNumber, out int bytesRead)
	{
		fieldNumber = default;
		bytesRead = default;
		return 0;
	}

	private static int TryReadUInt32Variant(Stream source, out uint value)
	{
		value = default;
		return 0;
	}

	internal static void Seek(Stream source, int count, byte[] buffer)
	{
	}

	internal static Exception AddErrorData(Exception exception, ProtoReader source)
	{
		return null;
	}

	private static Exception EoF(ProtoReader source)
	{
		return null;
	}

	public static bool HasSubValue(WireType wireType, ProtoReader source)
	{
		return false;
	}

	internal void SetRootObject(object value)
	{
	}

	public static void NoteObject(object value, ProtoReader reader)
	{
	}

	internal void CheckFullyConsumed()
	{
	}

	internal static ProtoReader Create(Stream source, TypeModel model, SerializationContext context, int len)
	{
		return null;
	}

	private static ProtoReader GetRecycled()
	{
		return null;
	}

	internal static void Recycle(ProtoReader reader)
	{
	}
}
