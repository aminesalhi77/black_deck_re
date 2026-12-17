using System;
using System.Collections.Generic;
using System.Globalization;
using System.Numerics;

namespace BlackDeck;

public readonly struct BigNumber : IComparable
{
	private readonly BigInteger _value = default;

	private static List<string> _units;

	private static readonly NumberFormatInfo NumberFormat;

	public static void Setup(IReadOnlyList<string> units)
	{
	}

	public BigNumber(int value)
	{
	}

	public BigNumber(float value)
	{
	}

	public BigNumber(double value)
	{
	}

	public BigNumber(BigInteger value)
	{
	}

	public static implicit operator BigNumber(int value)
	{
		return default;
	}

	public static implicit operator BigNumber(float value)
	{
		return default;
	}

	public static implicit operator BigNumber(double value)
	{
		return default;
	}

	public static implicit operator BigNumber(BigInteger value)
	{
		return default;
	}

	public static explicit operator double(BigNumber value)
	{
		return 0.0;
	}

	public static BigNumber operator +(BigNumber value)
	{
		return default;
	}

	public static BigNumber operator ++(BigNumber value)
	{
		return default;
	}

	public static BigNumber operator +(BigNumber left, BigNumber right)
	{
		return default;
	}

	public static BigNumber operator +(BigNumber value1, int value2)
	{
		return default;
	}

	public static BigNumber operator +(BigNumber value1, float value2)
	{
		return default;
	}

	public static BigNumber operator +(BigNumber value1, double value2)
	{
		return default;
	}

	public static BigNumber operator -(BigNumber value)
	{
		return default;
	}

	public static BigNumber operator --(BigNumber value)
	{
		return default;
	}

	public static BigNumber operator -(BigNumber left, BigNumber right)
	{
		return default;
	}

	public static BigNumber operator -(BigNumber value1, int value2)
	{
		return default;
	}

	public static BigNumber operator -(BigNumber value1, float value2)
	{
		return default;
	}

	public static BigNumber operator -(BigNumber value1, double value2)
	{
		return default;
	}

	public static BigNumber operator *(BigNumber left, BigNumber right)
	{
		return default;
	}

	public static BigNumber operator *(BigNumber left, int right)
	{
		return default;
	}

	public static BigNumber operator *(BigNumber left, float right)
	{
		return default;
	}

	public static BigNumber operator *(BigNumber left, double right)
	{
		return default;
	}

	public static BigNumber operator /(BigNumber left, BigNumber right)
	{
		return default;
	}

	public static BigNumber operator /(BigNumber left, int right)
	{
		return default;
	}

	public static BigNumber operator /(BigNumber left, float right)
	{
		return default;
	}

	public static BigNumber operator /(BigNumber left, double right)
	{
		return default;
	}

	public static BigNumber operator %(BigNumber left, int right)
	{
		return default;
	}

	public override bool Equals(object obj)
	{
		return false;
	}

	private bool Equals(BigInteger other)
	{
		return false;
	}

	private bool Equals(BigNumber other)
	{
		return false;
	}

	public override int GetHashCode()
	{
		return 0;
	}

	public int CompareTo(object obj)
	{
		return 0;
	}

	private int CompareTo(BigInteger other)
	{
		return 0;
	}

	private int CompareTo(BigNumber other)
	{
		return 0;
	}

	public static bool operator ==(BigNumber value1, BigNumber value2)
	{
		return false;
	}

	public static bool operator !=(BigNumber value1, BigNumber value2)
	{
		return false;
	}

	public static bool operator <(BigNumber left, BigNumber right)
	{
		return false;
	}

	public static bool operator >(BigNumber left, BigNumber right)
	{
		return false;
	}

	public static bool operator <=(BigNumber left, BigNumber right)
	{
		return false;
	}

	public static bool operator >=(BigNumber left, BigNumber right)
	{
		return false;
	}

	public static bool operator <(BigNumber value1, int value2)
	{
		return false;
	}

	public static bool operator >(BigNumber value1, int value2)
	{
		return false;
	}

	public static bool operator <=(BigNumber value1, int value2)
	{
		return false;
	}

	public static bool operator >=(BigNumber value1, int value2)
	{
		return false;
	}

	public static bool operator ==(BigNumber value1, int value2)
	{
		return false;
	}

	public static bool operator !=(BigNumber value1, int value2)
	{
		return false;
	}

	public static bool operator <(BigNumber value1, float value2)
	{
		return false;
	}

	public static bool operator >(BigNumber value1, float value2)
	{
		return false;
	}

	public static bool operator <=(BigNumber value1, float value2)
	{
		return false;
	}

	public static bool operator >=(BigNumber value1, float value2)
	{
		return false;
	}

	public static bool operator ==(BigNumber value1, float value2)
	{
		return false;
	}

	public static bool operator !=(BigNumber value1, float value2)
	{
		return false;
	}

	public static bool operator <(BigNumber value1, double value2)
	{
		return false;
	}

	public static bool operator >(BigNumber value1, double value2)
	{
		return false;
	}

	public static bool operator <=(BigNumber value1, double value2)
	{
		return false;
	}

	public static bool operator >=(BigNumber value1, double value2)
	{
		return false;
	}

	public static bool operator ==(BigNumber value1, double value2)
	{
		return false;
	}

	public static bool operator !=(BigNumber value1, double value2)
	{
		return false;
	}

	public static BigNumber Abs(BigNumber value)
	{
		return default;
	}

	public static BigNumber Max(BigNumber left, BigNumber right)
	{
		return default;
	}

	public static BigNumber Min(BigNumber left, BigNumber right)
	{
		return default;
	}

	public static BigNumber Clamp(BigNumber value, BigNumber min, BigNumber max)
	{
		return default;
	}

	public string ToFormatNumber()
	{
		return null;
	}

	public string ToFormatNumberShort()
	{
		return null;
	}

	public string ToFormatAnalytics()
	{
		return null;
	}

	public double ToDouble()
	{
		return 0.0;
	}

	public int ToInt32()
	{
		return 0;
	}

	public override string ToString()
	{
		return null;
	}
}
