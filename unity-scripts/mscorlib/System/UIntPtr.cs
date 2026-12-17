using System.Runtime.InteropServices;
using System.Runtime.Serialization;

namespace System;

[Serializable]
[ComVisible(true)]
[CLSCompliant(false)]
public readonly struct UIntPtr : ISerializable, IEquatable<UIntPtr>
{
	public static readonly UIntPtr Zero;

	private unsafe readonly void* _pointer = null;

	public static int Size => 0;

	public unsafe UIntPtr(ulong value)
	{
	}

	public unsafe UIntPtr(uint value)
	{
	}

	[CLSCompliant(false)]
	public unsafe UIntPtr(void* value)
	{
	}

	public override bool Equals(object obj)
	{
		return false;
	}

	public override int GetHashCode()
	{
		return 0;
	}

	public uint ToUInt32()
	{
		return 0u;
	}

	public ulong ToUInt64()
	{
		return 0uL;
	}

	[CLSCompliant(false)]
	public unsafe void* ToPointer()
	{
		return null;
	}

	public override string ToString()
	{
		return null;
	}

	void ISerializable.GetObjectData(SerializationInfo info, StreamingContext context)
	{
	}

	public static bool operator ==(UIntPtr value1, UIntPtr value2)
	{
		return false;
	}

	public static bool operator !=(UIntPtr value1, UIntPtr value2)
	{
		return false;
	}

	public static explicit operator ulong(UIntPtr value)
	{
		return 0uL;
	}

	public static explicit operator uint(UIntPtr value)
	{
		return 0u;
	}

	public static explicit operator UIntPtr(ulong value)
	{
		return (UIntPtr)0u;
	}

	[CLSCompliant(false)]
	public unsafe static explicit operator UIntPtr(void* value)
	{
		return (UIntPtr)0u;
	}

	[CLSCompliant(false)]
	public unsafe static explicit operator void*(UIntPtr value)
	{
		return null;
	}

	public static explicit operator UIntPtr(uint value)
	{
		return (UIntPtr)0u;
	}

	public static UIntPtr operator -(UIntPtr pointer, int offset)
	{
		return (UIntPtr)0u;
	}

	bool IEquatable<UIntPtr>.Equals(UIntPtr other)
	{
		return false;
	}
}
