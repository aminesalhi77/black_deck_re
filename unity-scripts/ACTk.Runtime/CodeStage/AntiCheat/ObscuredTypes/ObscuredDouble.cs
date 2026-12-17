using System;
using System.Runtime.InteropServices;
using CodeStage.AntiCheat.Common;
using UnityEngine;
using UnityEngine.Serialization;

namespace CodeStage.AntiCheat.ObscuredTypes;

[Serializable]
public struct ObscuredDouble : IObscuredType, IFormattable, IEquatable<ObscuredDouble>, IComparable<ObscuredDouble>, IComparable<double>, IComparable
{
	[StructLayout((LayoutKind)2)]
	private struct DoubleLongBytesUnion
	{
		[FieldOffset(0)]
		internal double d;

		[FieldOffset(0)]
		internal long l;

		[FieldOffset(0)]
		internal ACTkByte8 b8;

		internal static long Migrate(long value, byte fromVersion, byte toVersion)
		{
			return 0L;
		}

		internal static long XorDoubleToLong(double value, long key)
		{
			return 0L;
		}

		internal static double XorLongToDouble(long value, long key)
		{
			return 0.0;
		}

		private static DoubleLongBytesUnion FromDouble(double value)
		{
			return default;
		}

		private static DoubleLongBytesUnion FromLong(long value)
		{
			return default;
		}

		private DoubleLongBytesUnion Shuffle(long key)
		{
			return default;
		}

		private DoubleLongBytesUnion UnShuffle(long key)
		{
			return default;
		}
	}

	[SerializeField]
	private long currentCryptoKey = 0L;

	[SerializeField]
	private long hiddenValue = 0L;

	[SerializeField]
	[FormerlySerializedAs("hiddenValue")]
	private ACTkByte8 hiddenValueOldByte8 = default;

	[SerializeField]
	private bool inited = false;

	[SerializeField]
	private double fakeValue = 0.0;

	[SerializeField]
	private bool fakeValueActive = false;

	private ObscuredDouble(double value)
	{
	}

	public static long Encrypt(double value, long key)
	{
		return 0L;
	}

	public static double Decrypt(long value, long key)
	{
		return 0.0;
	}

	public static long MigrateEncrypted(long encrypted, byte fromVersion = 0, byte toVersion = 2)
	{
		return 0L;
	}

	public static ObscuredDouble FromEncrypted(long encrypted, long key)
	{
		return default;
	}

	public static long GenerateKey()
	{
		return 0L;
	}

	public long GetEncrypted(out long key)
	{
		key = default;
		return 0L;
	}

	public void SetEncrypted(long encrypted, long key)
	{
	}

	public double GetDecrypted()
	{
		return 0.0;
	}

	public void RandomizeCryptoKey()
	{
	}

	private double InternalDecrypt()
	{
		return 0.0;
	}

	public static implicit operator ObscuredDouble(double value)
	{
		return default;
	}

	public static implicit operator double(ObscuredDouble value)
	{
		return 0.0;
	}

	public static explicit operator ObscuredDouble(ObscuredFloat f)
	{
		return default;
	}

	public static ObscuredDouble operator ++(ObscuredDouble input)
	{
		return default;
	}

	public static ObscuredDouble operator --(ObscuredDouble input)
	{
		return default;
	}

	private static ObscuredDouble Increment(ObscuredDouble input, double increment)
	{
		return default;
	}

	public override int GetHashCode()
	{
		return 0;
	}

	public override string ToString()
	{
		return null;
	}

	public string ToString(string format)
	{
		return null;
	}

	public string ToString(IFormatProvider provider)
	{
		return null;
	}

	public string ToString(string format, IFormatProvider provider)
	{
		return null;
	}

	public override bool Equals(object obj)
	{
		return false;
	}

	public bool Equals(ObscuredDouble obj)
	{
		return false;
	}

	public int CompareTo(ObscuredDouble other)
	{
		return 0;
	}

	public int CompareTo(double other)
	{
		return 0;
	}

	public int CompareTo(object obj)
	{
		return 0;
	}

	[Obsolete("This API is redundant and does not perform any actions. It will be removed in future updates.")]
	public static void SetNewCryptoKey(long newKey)
	{
	}

	[Obsolete("This API is redundant and does not perform any actions. It will be removed in future updates.")]
	public void ApplyNewCryptoKey()
	{
	}

	[Obsolete("Please use new Encrypt(value, key) API instead.", true)]
	public static long Encrypt(double value)
	{
		return 0L;
	}

	[Obsolete("Please use new Decrypt(value, key) API instead.", true)]
	public static double Decrypt(long value)
	{
		return 0.0;
	}

	[Obsolete("Please use new FromEncrypted(encrypted, key) API instead.", true)]
	public static ObscuredDouble FromEncrypted(long encrypted)
	{
		return default;
	}

	[Obsolete("Please use new GetEncrypted(out key) API instead.", true)]
	public long GetEncrypted()
	{
		return 0L;
	}

	[Obsolete("Please use new SetEncrypted(encrypted, key) API instead.", true)]
	public void SetEncrypted(long encrypted)
	{
	}
}
