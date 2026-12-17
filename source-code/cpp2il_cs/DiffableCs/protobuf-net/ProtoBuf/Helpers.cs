namespace ProtoBuf;

internal sealed class Helpers
{
	public static readonly Type[] EmptyTypes; //Field offset: 0x0

	private static Helpers() { }

	public static void BlockCopy(Byte[] from, int fromIndex, Byte[] to, int toIndex, int count) { }

	internal static ConstructorInfo GetConstructor(Type type, Type[] parameterTypes, bool nonPublic) { }

	internal static MethodInfo GetInstanceMethod(Type declaringType, string name, Type[] types) { }

	public static ProtoTypeCode GetTypeCode(Type type) { }

	internal static Type GetUnderlyingType(Type type) { }

	internal static bool IsEnum(Type type) { }

	public static bool IsInfinity(float value) { }

	public static bool IsInfinity(double value) { }

}

