using System;
using System.Reflection;

namespace ProtoBuf;

internal sealed class Helpers
{
	public static readonly Type[] EmptyTypes;

	public static void BlockCopy(byte[] from, int fromIndex, byte[] to, int toIndex, int count)
	{
	}

	public static bool IsInfinity(float value)
	{
		return false;
	}

	internal static MethodInfo GetInstanceMethod(Type declaringType, string name, Type[] types)
	{
		return null;
	}

	public static bool IsInfinity(double value)
	{
		return false;
	}

	public static ProtoTypeCode GetTypeCode(Type type)
	{
		return ProtoTypeCode.Empty;
	}

	internal static Type GetUnderlyingType(Type type)
	{
		return null;
	}

	internal static bool IsEnum(Type type)
	{
		return false;
	}

	internal static ConstructorInfo GetConstructor(Type type, Type[] parameterTypes, bool nonPublic)
	{
		return null;
	}
}
