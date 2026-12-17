namespace System.Numerics;

[Intrinsic]
internal static class Vector
{

	public static bool IsHardwareAccelerated
	{
		[Intrinsic]
		 get { } //Length: 8
	}

	public static Vector<Byte> AsVectorByte(Vector<T> value) { }

	[CLSCompliant(False)]
	public static Vector<UInt64> AsVectorUInt64(Vector<T> value) { }

	public static Vector<T> BitwiseOr(Vector<T> left, Vector<T> right) { }

	public static Vector<T> Equals(Vector<T> left, Vector<T> right) { }

	[Intrinsic]
	public static bool get_IsHardwareAccelerated() { }

	public static Vector<T> LessThan(Vector<T> left, Vector<T> right) { }

}

