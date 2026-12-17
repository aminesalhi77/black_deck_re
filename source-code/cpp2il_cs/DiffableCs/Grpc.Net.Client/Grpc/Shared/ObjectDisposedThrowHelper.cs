namespace Grpc.Shared;

[Nullable(0)]
[NullableContext(1)]
internal static class ObjectDisposedThrowHelper
{

	public static void ThrowIf(bool condition, Type type) { }

	[DoesNotReturn]
	[NullableContext(2)]
	private static void ThrowObjectDisposedException(Type type) { }

}

